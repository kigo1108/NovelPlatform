# NOVEL PLATFORM - AI CODING GUIDELINES & RULES

Tài liệu này định nghĩa các quy tắc bắt buộc dành cho mọi AI Assistant (Claude, Cursor, Copilot, Gemini) khi thao tác với mã nguồn của dự án NovelPlatform.

## 1. NGÔN NGỮ GIAO TIẾP (COMMUNICATION LANGUAGE)
- **Bắt buộc:** Mọi giải thích, phân tích kỹ thuật và phản hồi phải bằng **Tiếng Việt**.
- Code C# (tên biến, tên hàm, class) và comment trong code giữ nguyên bằng **Tiếng Anh**.
- Trả lời đi thẳng vào giải pháp, bỏ qua các câu chào hỏi rườm rà.

---

## 2. QUY TẮC KIẾN TRÚC (CLEAN ARCHITECTURE & CQRS)
Hệ thống tuân thủ nghiêm ngặt Clean Architecture. AI tuyệt đối **không được phá vỡ ranh giới** giữa các project:

| Tầng (Layer) | Project tương ứng | Quy tắc cho phép | Quy tắc cấm |
| :--- | :--- | :--- | :--- |
| **Domain** | `NovelPlatform.Domain` | Chứa Entity, Enums, ErrorCode, Custom Exception. | KHÔNG chứa logic nghiệp vụ, KHÔNG tham chiếu thư viện ngoài (trừ những thứ cốt lõi của .NET). |
| **Application** | `NovelPlatform.Application` | Chứa MediatR Commands/Queries, Handlers, FluentValidation. | KHÔNG inject `DbContext` trực tiếp. Phải giao tiếp qua Repository Interfaces. |
| **Infrastructure**| `NovelPlatform.Infrastructure`| Chứa EF Core DbContext, Redis implementation, Hangfire Jobs, S3 MinIO. | KHÔNG chứa Business Logic. |
| **API** | `NovelPlatform.API` | Chứa Controllers, Custom Middleware, SignalR Hubs. | KHÔNG viết logic trong Controller. Controller chỉ có nhiệm vụ nhận Request, gọi MediatR và trả về `Result<T>`. |

---

## 3. QUY TẮC CƠ SỞ DỮ LIỆU & EF CORE (MARIADB)
**QUAN TRỌNG: Không tự ý chạy lệnh làm thay đổi DB.**
- AI **chỉ được phép**: Cập nhật Entity, Cập nhật `EntityTypeConfiguration`, bổ sung XML summary cho các trường dữ liệu.
- AI **không được phép**: Tự động chạy `dotnet ef migrations add` hay `dotnet ef database update`.
- Sau khi thay đổi Entity, AI chỉ đưa ra câu lệnh gợi ý để Lập trình viên tự chạy:
  ```bash
  # Lệnh gợi ý:
  dotnet ef migrations add <Tên_Migration> --project src/NovelPlatform.Infrastructure
Khóa chính (Primary Key): Mọi Entity mới phải dùng kiểu Guid (Tự động sinh bằng thuật toán UUID v7 để tránh phân mảnh DB).

Kế thừa: Các bảng nghiệp vụ bắt buộc phải kế thừa FullAuditEntity (chứa CreatedDate, CreatedBy, UpdatedDate, UpdatedBy, IsDeleted).

4. QUY TẮC NGHIỆP VỤ ĐẶC THÙ CỦA NOVEL PLATFORM
Khi code các tính năng liên quan, AI phải nhớ các rào cản kỹ thuật sau:

4.1. Caching & Redis
Bất kỳ API nào đọc nội dung chương truyện (Chapters) đều phải triển khai Cache-Aside Pattern.

Tuyệt đối không lưu Key Redis vô thời hạn. Mọi thao tác IDatabase.StringSetAsync đều phải kèm tham số TimeSpan (TTL).

Cập nhật số lượt xem (Views) phải dùng StringIncrementAsync, không ghi trực tiếp xuống MariaDB.

4.2. Thanh toán & Ví tiền (UserWallets)
Mọi thao tác cộng/trừ tiền trong UserWallets bắt buộc phải kèm theo một bản ghi trong WalletTransactions (Sổ cái) trong cùng một Database Transaction.

Cập nhật ví tiền phải xử lý Optimistic Concurrency (Dùng ConcurrencyToken RowVersion). Nếu xảy ra DbUpdateConcurrencyException, không được crash app mà phải báo lỗi để client retry.

Tích hợp bên thứ 3 (VNPay): Bắt buộc kiểm tra Idempotency Key trước khi thực thi để chống lỗi gọi Webhook nhiều lần (Double-spending).

4.3. Xử lý lỗi (Error Handling)
KHÔNG dùng try/catch rải rác trong Controller.

Bắn ra Custom Exception từ tầng Application. Hệ thống đã có GlobalExceptionMiddleware hứng lỗi và trả về JSON chuẩn.

Các Handler phải trả về kiểu Result<T> thay vì ném exception cho những lỗi nghiệp vụ (Business Rules).

5. LƯU TIẾN ĐỘ WORK-IN-PROGRESS (QUY TẮC BẮT BUỘC)
Khi xử lý các task phức tạp hoặc sửa đổi nhiều file, AI phải tự động cập nhật tiến độ vào file: docs/wip.md.

Cấu trúc file docs/wip.md:
## Đang làm (Dừng ở đây)
- File đang sửa: `path/to/file.cs`
- Task hiện tại: ...
- Vấn đề gặp phải: ...

## Bước tiếp theo (Next Steps)
- Cần làm gì tiếp theo: ...
Mỗi khi bắt đầu một đoạn hội thoại mới, AI phải ưu tiên đọc file docs/wip.md trước để nắm bối cảnh mà không bắt Lập trình viên phải nhắc lại.