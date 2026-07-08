# Lộ trình & Kế hoạch Phát triển Dự án Novel Platform
*Vai trò: Technical Project Manager (Agile/Scrum)*

---

## 1. Tổng quan lộ trình (High-level Roadmap)

Dự án phát triển hệ thống Novel Platform được chia làm 3 giai đoạn lớn, dự kiến hoàn thành trong 4 tuần (4 Sprints).

| Giai đoạn | Tên giai đoạn | Thời lượng | Trọng tâm |
| :--- | :--- | :--- | :--- |
| **Giai đoạn 1** | Khởi tạo & Cốt lõi DB | Sprint 1 | Thiết lập Clean Architecture, cài đặt EF Core, MariaDB, khởi tạo các Entity/Configurations và hoàn tất Database Migration. |
| **Giai đoạn 2** | Phát triển chức năng chính | Sprint 2, 3 | Xây dựng Use Cases (Application), Controllers (API) cho Quản lý truyện, Tác giả, User, Chương truyện, và luồng thanh toán qua Ví (Wallets). |
| **Giai đoạn 3** | Tối ưu, Bảo mật & Kiểm thử | Sprint 4 | Tích hợp Redis Caching, bảo mật JWT, Middleware xử lý lỗi tập trung, SignalR và kiểm thử Postman/Unit Test. |

---

## 2. Kế hoạch chi tiết từng Sprint

### 📌 Sprint 1: Nền móng & Database (Tuần 1)
**Mục tiêu của tuần (Sprint Goal):** Hoàn thiện 100% cấu trúc Clean Architecture và thiết kế xong toàn bộ sơ đồ cơ sở dữ liệu (Database Schema) lên MariaDB.

| Mã Task | Tên đầu việc (Backlog Tasks) | Trạng thái |
| :--- | :--- | :--- |
| **T1.1** | Khởi tạo 4 projects: Domain, Application, Infrastructure, API và liên kết tham chiếu (References). | ✅ Done |
| **T1.2** | Định nghĩa Base Entities (`FullAuditEntity`) và các Enums/Exceptions ở Domain. | ✅ Done |
| **T1.3** | Tạo các Entity chính: User, Novel, Chapter, ReadingHistory, UserWallet, WalletTransaction, Author, Permission, Role, UserRole, RolePermission. | ✅ Done |
| **T1.4** | Thiết lập Fluent API Configurations cho từng Entity (Tách file riêng rẽ). | ✅ Done |
| **T1.5** | Cấu hình `ApplicationDbContext`, Global Query Filter (Soft Delete), và chạy Migration. | ✅ Done |

**Sản phẩm đầu ra (Deliverables):**
- Cấu trúc source code sạch sẽ, tuân thủ SOLID.
- Database MariaDB đã được khởi tạo toàn bộ bảng, khóa ngoại và index.

---

### 📌 Sprint 2: Nghiệp vụ cốt lõi - Auth, User, File, Novel & Author (Tuần 2)
**Mục tiêu của tuần (Sprint Goal):** Hoàn thành hệ thống Đăng nhập/Đăng ký, Quản lý Thông tin User, Quản lý File, Quản lý Tiểu thuyết (Novels) và Tác giả (Authors).

| Mã Task | Tên đầu việc (Backlog Tasks) | Trạng thái |
| :--- | :--- | :--- |
| **T2.1** | Thiết lập MediatR Pipeline & FluentValidation Behavior. | ✅ Done |
| **T2.2** | Viết Repository Pattern (BaseRepo & Interfaces) cho Infrastructure. | ✅ Done |
| **T2.3** | [Auth] Use Cases: Register Command, Login Command (Tạo token JWT). | ✅ Done |
| **T2.4** | [User] Use Cases: Get User Profile, Update Profile. | ✅ Done |
| **T2.5** | [File] Use Cases: Upload, Download, Get, Delete FileStorage. | ✅ Done |
| **T2.6** | [Novel] Use Cases: Create Novel, Update Novel, Get List Novels (Phân trang), Get Novel By Id, Delete Novel. | ✅ Done |
| **T2.6.1** | [Novel] Approve/Reject Novel (Admin duyệt truyện). | ⚠️ Handler chưa có logic |
| **T2.6.2** | [Novel] FluentValidation Validators cho tất cả Commands. | ✅ Done |
| **T2.7** | [Author] Use Cases: Create, Update, Delete, Approve/Reject Author. | ✅ Done (Commands) |
| **T2.7.1** | [Author] Use Cases: Get List Authors (Phân trang), Get Author By Id. | ⚠️ Handler chưa có logic |
| **T2.7.2** | [Author] FluentValidation Validators cho tất cả Commands (bao gồm chặn Status = Pending trong Approve). | ✅ Done |
| **T2.8** | Tạo API Controllers cho Auth, Users, Files, Novels, Authors. | ✅ Done |
| **T2.9** | [Auth] Triển khai RBAC (Role-Based Access Control) với Custom Policies. | ❌ Chưa làm |

**Refactoring đã thực hiện trong Sprint 2:**

| Hạng mục | Mô tả | Trạng thái |
| :--- | :--- | :--- |
| Soft Delete | Bỏ xử lý ngầm trong Interceptor, chuyển sang explicit `IsDeleted = true` trong Handler. Global Query Filter vẫn giữ ở DbContext. | ✅ Done |
| FullAuditEntity | Đổi `CreatedBy` và `UpdatedBy` từ `string` sang `Guid?` để type-safe. | ✅ Done |
| ICurrentUserContext | Đổi `UserId` từ `string?` sang `Guid?`. Parse 1 lần duy nhất tại `CurrentUserContext`. Loại bỏ toàn bộ `Guid.Parse()` rải rác trong Handlers. | ✅ Done |
| AuditSaveChangesInterceptor | Cập nhật theo kiểu `Guid?` mới, đơn giản hoá logic. | ✅ Done |
| NovelDto | Bổ sung các trường: `Type`, `IsApproved`, `UploaderId`, `UploaderName`. | ✅ Done |
| ErrorCode | Bổ sung: `AuthorNameExists`, `InvalidAuthorStatus`, `CantEditAuthor`. | ✅ Done |
| Phân quyền Ownership | Update/Delete Author kiểm tra `CreatedBy == currentUserId` hoặc `HasPermission(...)`. Update/Delete Novel kiểm tra `UploaderId == currentUserId`. | ✅ Done |
| Tối ưu DB Query | Bỏ qua query kiểm tra File/Author nếu giá trị không thay đổi so với entity hiện tại (trong UpdateNovel, UpdateAuthor). | ✅ Done |

**Sản phẩm đầu ra (Deliverables):**
- Các API endpoints cho Auth, User, File, Novel, Author hoạt động tốt trên Postman.
- Hệ thống phân quyền cơ bản theo Ownership (người tạo/người upload).

---

### 📌 Sprint 3: Quản lý Chương truyện & Hệ thống Thanh toán (Tuần 3)
**Mục tiêu của tuần (Sprint Goal):** Hoàn thành luồng Upload chương truyện và Xử lý nghiệp vụ mua/mở khóa chương bằng Ví tiền (UserWallets).

| Mã Task | Tên đầu việc (Backlog Tasks) | Trạng thái |
| :--- | :--- | :--- |
| **T3.1** | [Chapter] Use Case: Add Chapter, Get Chapter Content. | ❌ Chưa làm |
| **T3.2** | Cấu hình S3 MinIO để lưu trữ nội dung file truyện/hình ảnh. | ❌ Chưa làm |
| **T3.3** | [Chapter] Tích hợp Redis Cache-Aside Pattern cho API đọc chương. | ❌ Chưa làm |
| **T3.4** | [Payment] Use Case: Nạp tiền vào ví (Add Balance) có Concurrency check. | ❌ Chưa làm |
| **T3.5** | [Payment] Use Case: Mua chương truyện (Trừ tiền ví + Lưu lịch sử). | ❌ Chưa làm |
| **T3.6** | Đảm bảo Database Transaction cho 2 bảng `UserWallets` và `WalletTransactions`. | ❌ Chưa làm |
| **T3.7** | Viết API Controllers cho Chapter và Wallets. | ❌ Chưa làm |

**Sản phẩm đầu ra (Deliverables):**
- Luồng nạp tiền và mở khóa chương (mua truyện) không xảy ra lỗi Race Condition.

---

### 📌 Sprint 4: Tối ưu hoá, Caching & Bảo mật (Tuần 4)
**Mục tiêu của tuần (Sprint Goal):** Nâng cao hiệu năng, giảm tải Database và hoàn thiện các cơ chế Middleware, Realtime.

| Mã Task | Tên đầu việc (Backlog Tasks) | Trạng thái |
| :--- | :--- | :--- |
| **T4.1** | Cài đặt `GlobalExceptionMiddleware` hứng lỗi tập trung. | ❌ Chưa làm |
| **T4.2** | Tích hợp Redis: Caching API lấy danh sách truyện & nội dung chương. | ❌ Chưa làm |
| **T4.3** | Tích hợp Redis: Đếm lượt xem (Views) dùng `StringIncrementAsync`. | ❌ Chưa làm |
| **T4.4** | Thiết lập Idempotency Key cho Webhook nạp tiền (Chống double-spending). | ❌ Chưa làm |
| **T4.5** | Kiểm thử hiệu năng (JMeter/K6) và verify toàn bộ API qua Postman. | ❌ Chưa làm |
| **T4.6** | Triển khai RBAC đầy đủ: Cấu hình Policy-based Authorization trong Program.cs. | ❌ Chưa làm |

**Sản phẩm đầu ra (Deliverables):**
- Dự án sẵn sàng cho môi trường UAT/Production.
- Chịu tải tốt hơn nhờ Cache-Aside pattern.

---

### 📌 Sprint 5 (Dự kiến): Tương tác Người dùng & Cộng đồng
**Mục tiêu của tuần (Sprint Goal):** Xây dựng các tính năng tương tác để giữ chân độc giả và phát triển cộng đồng.

| Mã Task | Tên đầu việc (Backlog Tasks) | Trạng thái |
| :--- | :--- | :--- |
| **T5.1** | [Comment] Thiết kế Entity `Comment`, `CommentLike`, `CommentReply`. | ❌ Chưa làm |
| **T5.2** | [Comment] Use Case: Đăng bình luận (áp dụng cho cả Truyện và từng Chương). | ❌ Chưa làm |
| **T5.3** | [Comment] Use Case: Like/Unlike bình luận, Trả lời bình luận (Nested Comments). | ❌ Chưa làm |
| **T5.4** | [Rating] Đánh giá truyện (1-5 sao) và review chi tiết. | ❌ Chưa làm |
| **T5.5** | [Bookmark] Đánh dấu trang (Lưu chương đang đọc dở). | ❌ Chưa làm |

**Sản phẩm đầu ra (Deliverables):**
- Hệ thống có tính tương tác cao. Độc giả có thể thảo luận ngay dưới mỗi chương truyện.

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
7. **Validators:** Mọi Command phải có FluentValidation Validator tương ứng.
