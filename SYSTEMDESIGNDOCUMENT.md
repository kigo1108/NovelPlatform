# TÀI LIỆU PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG (SYSTEM DESIGN DOCUMENT)

## 1. TỔNG QUAN DỰ ÁN (PROJECT OVERVIEW)
- **Tên dự án:** Nền Tảng Đọc Truyện Chữ Trực Tuyến (Enterprise Standard)
- **Mục tiêu hệ thống:** Xây dựng hệ thống backend API mạnh mẽ, có khả năng chịu tải cao, phục vụ hàng chục ngàn lượt truy cập đồng thời (CCU). Đảm bảo tính toàn vẹn dữ liệu tài chính (ACID) cho hệ thống tiền ảo (Coin/Token).
- **Đối tượng sử dụng (Actors):** Độc giả (Guest/Member), Tác giả (Author), Quản trị viên (Admin).
- **Công nghệ cốt lõi (Tech Stack):** - **Backend:** C# với .NET Core (Clean Architecture + CQRS với MediatR).
  - **Database:** MariaDB (Primary Data) + Entity Framework Core (Code-First).
  - **Caching & Pub/Sub:** Redis (Cache, View Counter, SignalR Backplane).
  - **Background Jobs:** Hangfire (Xử lý tác vụ nền, đồng bộ dữ liệu).
  - **Storage:** MinIO hoặc AWS S3 (Lưu trữ nội dung chương truyện & hình ảnh).
  - **Payment:** Tích hợp VNPay với cơ chế Idempotency.

## 2. PHÂN TÍCH LUỒNG NGHIỆP VỤ CHỨC NĂNG (BUSINESS WORKFLOWS)

### 2.1. Chức năng: Đọc Truyện & Ghi Nhận Lượt Xem (High Read/Write Throughput)
- **Mô tả:** Tối ưu hóa API lấy nội dung chương truyện và xử lý cộng dồn lượt xem phân tán (Distributed Counter).
- **Điều kiện tiên quyết:** Truyện đang ở trạng thái xuất bản (Active), chương truyện không bị khóa VIP hoặc user đã thanh toán (Check qua Redis Cache).
- **Luồng xử lý chính (Happy Path):**
  1. Client gọi API `GET /chapters/{id}`.
  2. API kiểm tra Cache trên Redis (Key: `chapter:{id}:content`).
  3. **Cache Hit:** Trả về URL nội dung hoặc text ngay lập tức.
  4. **Cache Miss:** Truy vấn DB để lấy Meta-data, lấy file nội dung từ Object Storage (S3). Lưu vào Redis với TTL (Thời gian sống) = 7 ngày. Trả về Client.
  5. **Ghi nhận lượt xem:** Gọi lệnh `INCR novel:{id}:views` trên Redis (Chạy fire-and-forget).
- **Quy tắc nghiệp vụ & Tối ưu (Business Rules):** - **Không lưu Content trực tiếp trong RDBMS** để tránh DB bị phình to, giảm hiệu năng Backup/Restore.
  - Sử dụng Hangfire chạy Job mỗi 15 phút: Dùng **Redis Lua Script** để đọc và reset số view về 0 một cách nguyên tử (atomic), sau đó Bulk Update vào bảng `Novels` trong MariaDB.

## 3. THIẾT KẾ CƠ SỞ DỮ LIỆU (DATABASE DESIGN)

*Lưu ý: Khóa chính (PK) mặc định sử dụng `UUID v7` để chống phân mảnh Index. Tất cả bảng phải kế thừa `FullAuditEntity` (bao gồm: `CreatedDate`, `CreatedBy`, `UpdatedDate`, `UpdatedBy`, `IsDeleted`).*

### 3.1. Sơ đồ các bảng cốt lõi (Core Schema)

| Tên Bảng | Trường dữ liệu (Fields) | Kiểu dữ liệu | Khóa / Ràng buộc | Mô tả & Tối ưu |
| :--- | :--- | :--- | :--- | :--- |
| `Novels` | `Id`, `Title`, `AuthorId`, `TotalViews`, `Status` | UUID v7, VARCHAR, INT | PK, FK | Quản lý đầu truyện. Index trên `Status` + `TotalViews`. |
| `Chapters` | `Id`, `NovelId`, `ChapterNumber`, `StorageUrl`, `Price` | UUID v7, INT, VARCHAR | PK, FK | Bỏ LONGTEXT. `StorageUrl` trỏ tới MinIO/S3 chứa file text/json. |
| `Users` | `Id`, `Username`, `PasswordHash`, `Role` | UUID v7, VARCHAR | PK | Quản lý thông tin xác thực. |
| `UserWallets` | `Id`, `UserId`, `Balance`, `RowVersion` | UUID v7, DECIMAL, TIMESTAMP | PK, FK (Unique) | Quản lý số dư. Dùng `RowVersion` cho EF Core Concurrency Check. |
| `WalletTransactions`| `Id`, `WalletId`, `Amount`, `Type`, `RefId` | UUID v7, DECIMAL, VARCHAR | PK, FK | **(Sổ cái)** Lưu mọi biến động số dư (Nạp, Trừ). `RefId` để tracking ID của VNPay. |
| `ReadingHistories`| `UserId`, `NovelId`, `LastChapterId` | UUID v7 | PK (Composite) | Lưu vết đọc. Cần Index trên `UserId` để lấy danh sách nhanh. |

### 3.2. Kiểm soát đồng thời (Concurrency Control) & Toàn vẹn tài chính
- **Cơ chế Optimistic Concurrency:** Áp dụng cho `UserWallets`. Nếu 2 request trừ tiền cùng lúc, EF Core sẽ văng `DbUpdateConcurrencyException`. Catch lỗi này và yêu cầu client retry.
- **Double-Entry Ledger:** Bất kỳ thay đổi nào ở `UserWallets.Balance` đều bắt buộc phải insert 1 dòng vào `WalletTransactions` trong cùng một Database Transaction.

## 4. KIẾN TRÚC PHẦN MỀM & API SPECIFICATION

### 4.1. Cấu trúc thư mục (Clean Architecture + CQRS)
Hệ thống phân chia theo chuẩn Modular Monolith, sử dụng MediatR:
- `src/NovelPlatform.Domain`: Entities, Interfaces, Enums, Exceptions (VD: `ErrorCode.cs`).
- `src/NovelPlatform.Application`: Commands, Queries, Handlers (CQRS), FluentValidation.
- `src/NovelPlatform.Infrastructure`: EF Core DbContext, Redis Cache, S3 Storage Provider, VNPay Service.
- `src/NovelPlatform.API`: Controllers, Custom Exception Middlewares, SignalR Hubs (tích hợp Redis Backplane).

### 4.2. Danh sách Endpoints API chính

- **Mô tả endpoint:** `GET /api/v1/novels/{id}/chapters/{chapterNumber}`
  - **Chức năng:** Lấy thông tin chương (triển khai Cache-Aside Pattern).
  - **Phản hồi thành công (200 OK):** ```json
    {
      "isSuccess": true,
      "data": {
        "novelId": "018f3a5b-7b3e-7c4a-9d2a-1f8a7b6c5d4e",
        "chapterNumber": 150,
        "title": "Tiêu đề chương",
        "storageUrl": "[https://s3.domain.com/novels/123/chap150.json](https://s3.domain.com/novels/123/chap150.json)",
        "isUnlocked": true
      }
    }
    ```

## 5. CÁC TRƯỜNG HỢP NGOẠI LỆ VÀ XỬ LÝ LỖI (EDGE CASES & ERROR HANDLING)

Mọi lỗi ném ra từ tầng Application/Domain sẽ được Middleware định dạng lại thành chuẩn JSON: `{ "isSuccess": false, "error": { "code": "...", "message": "..." } }`.

**Các rủi ro cấp thiết đã được xử lý (Edge Cases):**

1. **Lỗi Double-Spending từ Webhook Thanh Toán (Idempotency):**
   - *Vấn đề:* VNPay IPN có thể gọi về server 2-3 lần cho 1 mã thanh toán thành công.
   - *Giải pháp:* Sinh ra một `Idempotency-Key` (dựa trên `vnp_TxnRef`). Trước khi cộng tiền, API dùng lệnh `SETNX` của Redis hoặc check Unique trong bảng `WalletTransactions` để đảm bảo giao dịch chỉ được xử lý đúng 1 lần.
2. **Cache Stampede (Hiệu ứng bầy đàn):**
   - *Vấn đề:* Khi truyện Top 1 ra chương mới, Cache hết hạn, vạn người gọi API sẽ xuyên thủng DB.
   - *Giải pháp:* Áp dụng **Distributed Lock (Redlock)**. Chỉ request đầu tiên lấy được Lock mới được phép chọc xuống DB và update Cache. Các request sau phải đợi 50ms rồi thử đọc lại Cache.
3. **Mất View khi Background Job thất bại:**
   - *Vấn đề:* Hangfire đang kéo view từ Redis xuống DB thì server sập, view bị mất.
   - *Giải pháp:* Dùng Lua Script: Copy View sang một key tạm (Backup Key), xóa Key chính. Hangfire update DB từ Backup Key. Nếu thành công mới xóa Backup Key. Nếu lỗi, lần chạy sau sẽ cộng dồn cả Backup Key.
4. **Mất đồng bộ Real-time (SignalR) khi Scale-out:**
   - *Vấn đề:* Hệ thống chạy trên 3 server (Pod). User A nối Server 1, Admin push thông báo từ Server 2, User A sẽ không nhận được.
   - *Giải pháp:* Cấu hình `AddSignalR().AddStackExchangeRedis()` để dùng Redis làm Backplane phân phối Message giữa các Server.

## 6. CHIẾN LƯỢC KIỂM THỬ (TESTING STRATEGY)
- **Unit Test:** Sử dụng `xUnit` và `Moq`. Tập trung 100% coverage cho tầng Application (đặc biệt là các Handler tính toán ví tiền, mở khóa chương).
- **Integration Test:** Sử dụng `Testcontainers` để spin-up MariaDB, Redis và MinIO ảo bằng Docker. Kiểm thử toàn bộ luồng (API -> DB -> S3) để đảm bảo không gãy đổ khi deploy môi trường thực tế.