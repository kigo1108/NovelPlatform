# Lộ trình & Kế hoạch Phát triển Dự án Novel Platform
*Vai trò: Technical Project Manager (Agile/Scrum)*

---

## 1. Tổng quan lộ trình (High-level Roadmap)

Dự án phát triển hệ thống Novel Platform được chia làm 3 giai đoạn lớn, dự kiến hoàn thành trong 4 tuần (4 Sprints).

| Giai đoạn | Tên giai đoạn | Thời lượng | Trọng tâm |
| :--- | :--- | :--- | :--- |
| **Giai đoạn 1** | Khởi tạo & Cốt lõi DB | Sprint 1 | Thiết lập Clean Architecture, cài đặt EF Core, MariaDB, khởi tạo các Entity/Configurations và hoàn tất Database Migration. |
| **Giai đoạn 2** | Phát triển chức năng chính | Sprint 2, 3 | Xây dựng Use Cases (Application), Controllers (API) cho Quản lý truyện, User, Chương truyện, và luồng thanh toán qua Ví (Wallets). |
| **Giai đoạn 3** | Tối ưu, Bảo mật & Kiểm thử | Sprint 4 | Tích hợp Redis Caching, bảo mật JWT, Middleware xử lý lỗi tập trung, SignalR và kiểm thử Postman/Unit Test. |

---

## 2. Kế hoạch chi tiết từng Sprint

### 📌 Sprint 1: Nền móng & Database (Tuần 1)
**Mục tiêu của tuần (Sprint Goal):** Hoàn thiện 100% cấu trúc Clean Architecture và thiết kế xong toàn bộ sơ đồ cơ sở dữ liệu (Database Schema) lên MariaDB.

| Mã Task | Tên đầu việc (Backlog Tasks) | Trạng thái |
| :--- | :--- | :--- |
| **T1.1** | Khởi tạo 4 projects: Domain, Application, Infrastructure, API và liên kết tham chiếu (References). | Done |
| **T1.2** | Định nghĩa Base Entities (`FullAuditEntity`) và các Enums/Exceptions ở Domain. | Done |
| **T1.3** | Tạo các Entity chính: User, Novel, Chapter, ReadingHistory, UserWallet, WalletTransaction. | Done |
| **T1.4** | Thiết lập Fluent API Configurations cho từng Entity (Tách file riêng rẽ). | Done |
| **T1.5** | Cấu hình `ApplicationDbContext`, xử lý lỗi Oracle Provider lock và chạy Migration. | Done |

**Sản phẩm đầu ra (Deliverables):**
- Cấu trúc source code sạch sẽ, tuân thủ SOLID.
- Database MariaDB đã được khởi tạo toàn bộ bảng, khóa ngoại và index.

---

### 📌 Sprint 2: Nghiệp vụ cốt lõi - Auth & Quản lý truyện (Tuần 2)
**Mục tiêu của tuần (Sprint Goal):** Hoàn thành hệ thống Đăng nhập/Đăng ký, Quản lý Thông tin User và Quản lý Tiểu thuyết (Novels).

| Mã Task | Tên đầu việc (Backlog Tasks) | Phụ trách |
| :--- | :--- | :--- |
| **T2.1** | Thiết lập MediatR Pipeline & FluentValidation Behavior. | BE Dev |
| **T2.2** | Viết Repository Pattern (BaseRepo & Interfaces) cho Infrastructure. | BE Dev |
| **T2.3** | [Auth] Use Cases: Register Command, Login Command (Tạo token JWT). | BE Dev |
| **T2.4** | [User] Use Cases: Get User Profile, Update Profile. | BE Dev |
| **T2.5** | [File] Use Cases: Upload FileStorage, Download FileStorage (Lưu trữ vật lý cho hệ thống, ví dụ: Avatar). | BE Dev |
| **T2.6** | [Novel] Use Cases: Create Novel, Update Novel, Get List Novels (Phân trang). | BE Dev |
| **T2.7** | Tạo API Controllers cho Auth, Users, Files, Novels. | BE Dev |
| **T2.8** | [Auth] Triển khai RBAC (Role-Based Access Control) với Custom Policies. | BE Dev |

**Sản phẩm đầu ra (Deliverables):**
- Các API endpoints cho Đăng nhập, Đăng ký và Quản lý truyện hoạt động tốt trên Postman.

---

### 📌 Sprint 3: Quản lý Chương truyện & Hệ thống Thanh toán (Tuần 3)
**Mục tiêu của tuần (Sprint Goal):** Hoàn thành luồng Upload chương truyện và Xử lý nghiệp vụ mua/mở khóa chương bằng Ví tiền (UserWallets).

| Mã Task | Tên đầu việc (Backlog Tasks) | Phụ trách |
| :--- | :--- | :--- |
| **T3.1** | [Chapter] Use Case: Add Chapter, Get Chapter Content. | BE Dev |
| **T3.2** | Cấu hình S3 MinIO để lưu trữ nội dung file truyện/hình ảnh (Tuỳ chọn). | DevOps |
| **T3.3** | [Payment] Use Case: Nạp tiền vào ví (Add Balance) có Concurrency check. | BE Dev |
| **T3.4** | [Payment] Use Case: Mua chương truyện (Trừ tiền ví + Lưu lịch sử). | BE Dev |
| **T3.5** | Đảm bảo Database Transaction cho 2 bảng `UserWallets` và `WalletTransactions`. | BE Dev |
| **T3.6** | Viết API Controllers cho Chapter và Wallets. | BE Dev |

**Sản phẩm đầu ra (Deliverables):**
- Luồng nạp tiền và mở khóa chương (mua truyện) không xảy ra lỗi Race Condition.

---

### 📌 Sprint 4: Tối ưu hoá, Caching & Bảo mật (Tuần 4)
**Mục tiêu của tuần (Sprint Goal):** Nâng cao hiệu năng, giảm tải Database và hoàn thiện các cơ chế Middleware, Realtime.

| Mã Task | Tên đầu việc (Backlog Tasks) | Phụ trách |
| :--- | :--- | :--- |
| **T4.1** | Cài đặt `GlobalExceptionMiddleware` hứng lỗi tập trung. | BE Dev |
| **T4.2** | Tích hợp Redis: Caching API lấy danh sách truyện & nội dung chương. | BE Dev |
| **T4.3** | Tích hợp Redis: Đếm lượt xem (Views) dùng `StringIncrementAsync`. | BE Dev |
| **T4.4** | Thiết lập Idempotency Key cho Webhook nạp tiền (Chống double-spending). | BE Dev |
| **T4.5** | Kiểm thử hiệu năng (JMeter/K6) và verify toàn bộ API qua Postman. | QA / BE |

**Sản phẩm đầu ra (Deliverables):**
- Dự án sẵn sàng cho môi trường UAT/Production.
- Chịu tải tốt hơn nhờ Cache-Aside pattern.

---

## 3. Quản lý rủi ro kỹ thuật (Technical Risks)

| Rủi ro (Risk) | Mức độ | Khả năng xảy ra | Giải pháp dự phòng (Mitigation Plan) |
| :--- | :--- | :--- | :--- |
| **Lỗi Race Condition khi trừ tiền** | Nghiêm trọng | Cao | Áp dụng Optimistic Concurrency (Dùng `RowVersion` ở `UserWallet`). Bắt lỗi `DbUpdateConcurrencyException` và tự động Retry. |
| **Double-spending Webhook thanh toán** | Nghiêm trọng | Trung bình | Yêu cầu bắt buộc kiểm tra `Idempotency Key` trong Redis hoặc DB trước khi cập nhật ví. |
| **Hiệu năng khi đọc truyện tăng đột biến** | Vừa | Cao | Buộc áp dụng Cache-Aside qua Redis cho API lấy Chapter Content. Cập nhật lượt xem xuống DB thông qua Hangfire thay vì cập nhật trực tiếp. |
| **Phiên bản thư viện bất đồng bộ** | Vừa | Thấp | Khóa chặt version tại file `Directory.Packages.props` (Do dùng .NET 10, cần cẩn trọng với các bản update của thư viện EF Core Oracle). |

---

## 4. Định nghĩa Hoàn thành (Definition of Done - DoD)

Một Task chỉ được kéo sang cột **DONE** trên Jira/Trello khi thỏa mãn TẤT CẢ các tiêu chí sau:

1. **Code Conventions:** Code gọn gàng, chia theo đúng ranh giới Clean Architecture, không có cảnh báo (Warnings) nghiêm trọng từ Compiler.
2. **Result Pattern:** Các Service/Handler bắt buộc trả về `Result<T>` thay vì throw exception.
3. **API Contracts:** API phải trả về JSON đúng chuẩn (có chuẩn format chung cho Success/Error) và được tài liệu hóa qua Swagger.
4. **Tested:** Tính năng đã được kiểm thử ít nhất 1 Happy Case và 1 Edge Case trên Postman (VD: Thử mua truyện khi ví không đủ tiền).
5. **No DB Side-effects:** Các thao tác sửa đổi nhiều bảng (Ví + Lịch sử) PHẢI nằm trong 1 Transaction (`IDbContextTransaction`).
6. **Code Reviewed:** Code đã được xem xét bởi Peer Reviewer (hoặc AI rà soát kỹ) trước khi merge vào nhánh `main`.
