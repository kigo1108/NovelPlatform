- [x] Refactor: Chuyển đổi cơ chế gửi thông báo khi tạo truyện mới (`CreateNovel`) sang Hangfire Background Job (`SendNovelCreatedNotificationJob` + MediatR Command).
- [x] Refactor: FullAuditEntity - Đổi `CreatedBy`/`UpdatedBy` từ `string` sang `Guid?`.
- [x] Refactor: ICurrentUserContext - Đổi `UserId` từ `string?` sang `Guid?`, loại bỏ `Guid.Parse()` rải rác.
- [x] Refactor: NovelDto - Bổ sung `Type`, `IsApproved`, `UploaderId`, `UploaderName`.
- [x] Refactor: ErrorCode - Bổ sung `AuthorNameExists`, `InvalidAuthorStatus`, `CantEditAuthor`.
- [x] Refactor: Tối ưu DB Query - Bỏ qua query nếu CoverFileId/AuthorId không đổi (UpdateNovel, UpdateAuthor).
- [x] Refactor: Phân quyền Ownership - Update/Delete Author check `CreatedBy` + `HasPermission`, Update/Delete Novel check `UploaderId`.

- [x] Task T2.9 - [Auth] Triển khai RBAC (Permission-based) hoàn chỉnh: UserPermission entity, JwtProvider add Roles, Custom PermissionAuthorizationHandler.
- [x] Task T2.10 - [Auth] Quản lý Role & Permission (Admin): CRUD Role, gán/gỡ Permission cho Role, gán/gỡ Role và Permission cho User.
- [x] Bugfix (Chapter): Tối ưu hóa thuật toán Regex trong `BulkUploadEpubCommandHandler` để tự động gộp các file HTML trong EPUB và chém nhỏ lại, đồng thời tự động nhận diện và loại bỏ phần Mục lục (TOC) và Giới thiệu bằng điều kiện lọc độ dài `> 200` ký tự.
- [x] DevOps (Local): Tự động tải, cài đặt và chạy ngầm máy chủ MinIO trên Windows. Tự động dùng `mc.exe` (MinIO Client) để đổi Access Policy của bucket `novelplatform` sang Public (Download).
- [x] DevOps (Local): Tự động tải, giải nén và chạy ngầm máy chủ Redis 5.0 (port 6379) trên Windows để phục vụ tính năng Cache và đếm View.

## Trạng thái các API Endpoints

### Auth Service
- `✅` `POST /api/v1/auth/register` (T2.3)
- `✅` `POST /api/v1/auth/login` (T2.3)
- `✅` `POST /api/v1/auth/refresh-token`
- `✅` `POST /api/v1/auth/verify-email` - Xác thực kích hoạt tài khoản qua Gmail
- `✅` `POST /api/v1/auth/resend-verification` - Gửi lại email xác thực
- `✅` `POST /api/v1/auth/forgot-password` - Yêu cầu gửi mã đặt lại mật khẩu qua Gmail
- `✅` `POST /api/v1/auth/reset-password` - Đặt lại mật khẩu mới

### User Service
- `✅` `GET /api/v1/users/{id}/profile` (T2.4)
- `✅` `PUT /api/v1/users/me/profile` (T2.4) - Đã vá lỗi IDOR & DbUpdateConcurrencyException
- `✅` `GET /api/v1/users/{id}/roles` (T2.10) - Admin xem Role của User
- `✅` `POST /api/v1/users/{id}/roles` (T2.10) - Admin gán Role cho User
- `✅` `DELETE /api/v1/users/{id}/roles/{roleId}` (T2.10) - Admin gỡ Role khỏi User
- `✅` `GET /api/v1/users/{id}/permissions` (T2.10) - Admin xem Permission của User
- `✅` `POST /api/v1/users/{id}/permissions` (T2.10) - Admin gán Permission cho User
- `✅` `DELETE /api/v1/users/{id}/permissions/{permissionKey}` (T2.10) - Admin gỡ Permission khỏi User

### Roles & Permissions Service (T2.10)
- `✅` `GET /api/v1/roles` - Danh sách Role
- `✅` `POST /api/v1/roles` - Tạo Role mới
- `✅` `PUT /api/v1/roles/{id}` - Cập nhật Role
- `✅` `DELETE /api/v1/roles/{id}` - Xoá Role
- `✅` `GET /api/v1/roles/permissions` - Danh sách toàn bộ Permission hệ thống
- `✅` `GET /api/v1/roles/{id}/permissions` - Xem Permission của Role
- `✅` `POST /api/v1/roles/{id}/permissions` - Gán Permission cho Role
- `✅` `DELETE /api/v1/roles/{id}/permissions/{permissionKey}` - Gỡ Permission khỏi Role

### File Service
- `✅` `POST /api/v1/files/upload` (T2.5)
- `✅` `GET /api/v1/files/{id}` (T2.5)
- `✅` `GET /api/v1/files/{id}/download` (T2.5)
- `✅` `GET /api/v1/files/{id}/preview` (T2.5)
- `✅` `DELETE /api/v1/files/{id}` (T2.5)
- `✅` `GET /api/v1/files` (T2.5) - Danh sách file có phân trang

### Novel Service
- `✅` `POST /api/v1/novels` (T2.6) - Tạo truyện mới (kiểm tra Author đã duyệt)
- `✅` `PUT /api/v1/novels/{id}` (T2.6) - Cập nhật truyện (kiểm tra Ownership + tối ưu DB query)
- `✅` `GET /api/v1/novels` (T2.6) - Danh sách truyện (phân trang)
- `✅` `GET /api/v1/novels/{id}` (T2.6) - Chi tiết truyện
- `✅` `GET /api/v1/novels/slug/{slug}` - Chi tiết truyện theo Slug (SEO)
- `✅` `DELETE /api/v1/novels/{id}` (T2.6) - Xoá mềm truyện (kiểm tra Ownership)
- `✅` `PATCH /api/v1/novels/{id}/approve` (T2.6.1) - Admin duyệt truyện (RBAC: CanApproveNovel)

### Author Service
- `✅` `POST /api/v1/authors/me/register` (T2.7.3) - Tự đăng ký làm tác giả (Lấy thông tin từ Profile)
- `✅` `POST /api/v1/authors` (T2.7) - Tạo tác giả (kiểm tra Avatar file)
- `✅` `PUT /api/v1/authors/{id}` (T2.7) - Cập nhật tác giả (Ownership + tối ưu DB query)
- `DELETE /api/v1/authors/{id}` (T2.7) - Xoá mềm tác giả (Ownership)
- `PATCH /api/v1/authors/{id}/approve` (T2.7) - Duyệt/Từ chối tác giả (RBAC: CanApproveAuthor)
- `✅` `GET /api/v1/authors` (T2.7.1) - Danh sách tác giả (phân trang + tìm kiếm)
- `✅` `GET /api/v1/authors/{id}` (T2.7.1) - Chi tiết tác giả

### Chapter Service (Sprint 3)
- `✅` `POST /api/v1/novels/{id}/chapters` (T2.8) - Tạo chương mới (Nhập chữ)
# Work-in-Progress (WIP)

## Đã hoàn thành (Completed)
- [x] Task T2.3 - [Auth] Use Cases: Register/Login.
- [x] Task T2.4 - [User] Use Cases: Get User Profile, Update Profile.
- [x] Task T2.5 - [File] Use Cases: Upload, Download, Get, Delete FileStorage.
- [x] Task T2.6 - [Novel] Use Cases: CRUD Novel (Create, Update, Delete, Get List, Get By Id).
- [x] Task T2.6.2 - [Novel] FluentValidation: CreateNovelCommandValidator, UpdateNovelCommandValidator, ApproveNovelCommandValidator.
- [x] Task T2.7 - [Author] Use Cases: Create, Update, Delete, Approve Author (Commands hoàn chỉnh).
- [x] Task T2.7.2 - [Author] FluentValidation: CreateAuthor, UpdateAuthor, DeleteAuthor, ApproveAuthor (chặn Status = Pending).
- [x] Task T2.8 - [Controller] Tạo AuthorsController đầy đủ CRUD + Approve.
- [x] Refactor: Soft Delete - Bỏ Interceptor, chuyển sang explicit `IsDeleted = true` trong Handler.
- [x] Refactor: Chuyển đổi cơ chế gửi thông báo khi tạo truyện mới (`CreateNovel`) sang Hangfire Background Job (`SendNovelCreatedNotificationJob` + MediatR Command).
- [x] Refactor: FullAuditEntity - Đổi `CreatedBy`/`UpdatedBy` từ `string` sang `Guid?`.
- [x] Refactor: ICurrentUserContext - Đổi `UserId` từ `string?` sang `Guid?`, loại bỏ `Guid.Parse()` rải rác.
- [x] Refactor: NovelDto - Bổ sung `Type`, `IsApproved`, `UploaderId`, `UploaderName`.
- [x] Refactor: ErrorCode - Bổ sung `AuthorNameExists`, `InvalidAuthorStatus`, `CantEditAuthor`.
- [x] Refactor: Tối ưu DB Query - Bỏ qua query nếu CoverFileId/AuthorId không đổi (UpdateNovel, UpdateAuthor).
- [x] Refactor: Phân quyền Ownership - Update/Delete Author check `CreatedBy` + `HasPermission`, Update/Delete Novel check `UploaderId`.

- [x] Task T2.9 - [Auth] Triển khai RBAC (Permission-based) hoàn chỉnh: UserPermission entity, JwtProvider add Roles, Custom PermissionAuthorizationHandler.
- [x] Task T2.10 - [Auth] Quản lý Role & Permission (Admin): CRUD Role, gán/gỡ Permission cho Role, gán/gỡ Role và Permission cho User.
- [x] Bugfix (Chapter): Tối ưu hóa thuật toán Regex trong `BulkUploadEpubCommandHandler` để tự động gộp các file HTML trong EPUB và chém nhỏ lại, đồng thời tự động nhận diện và loại bỏ phần Mục lục (TOC) và Giới thiệu bằng điều kiện lọc độ dài `> 200` ký tự.
- [x] DevOps (Local): Tự động tải, cài đặt và chạy ngầm máy chủ MinIO trên Windows. Tự động dùng `mc.exe` (MinIO Client) để đổi Access Policy của bucket `novelplatform` sang Public (Download).
- [x] DevOps (Local): Tự động tải, giải nén và chạy ngầm máy chủ Redis 5.0 (port 6379) trên Windows để phục vụ tính năng Cache và đếm View.
- [x] DevOps: Xử lý sự cố Git quá tải do commit nhầm file `minio.exe` > 100MB (Dùng `git filter-branch` xoá sạch lịch sử cũ và cập nhật `.gitignore`).
- [x] Task T2.11 - [Payment] Tích hợp thanh toán VNPay: Tạo link thanh toán nạp tiền (TopUpWallet) và xử lý IPN Webhook, áp dụng Idempotency Key để chống lặp giao dịch.
- [x] Refactor: UserWallet - Chuyển đổi `RowVersion` sang kiểu `DateTime` (Timestamp) để xử lý DbUpdateConcurrencyException an toàn trên MariaDB Pomelo Provider.
- [x] Task T2.12 - [Chapter] Mua/Mở khoá chương truyện: Kiểm tra số dư ví, trừ tiền, ghi log giao dịch (WalletTransaction) và cấp quyền truy cập chương (ChapterPurchase) trong 1 Transaction.
- [x] Hoàn tất test luồng thanh toán VNPay bằng Ngrok qua Swagger.


## Trạng thái các API Endpoints

### Auth Service
- `✅` `POST /api/v1/auth/register` (T2.3)
- `✅` `POST /api/v1/auth/login` (T2.3)
- `✅` `POST /api/v1/auth/refresh-token`
- `✅` `POST /api/v1/auth/verify-email` - Xác thực kích hoạt tài khoản qua Gmail
- `✅` `POST /api/v1/auth/resend-verification` - Gửi lại email xác thực
- `✅` `POST /api/v1/auth/forgot-password` - Yêu cầu gửi mã đặt lại mật khẩu qua Gmail
- `✅` `POST /api/v1/auth/reset-password` - Đặt lại mật khẩu mới

### User Service
- `✅` `GET /api/v1/users/{id}/profile` (T2.4)
- `✅` `PUT /api/v1/users/me/profile` (T2.4) - Đã vá lỗi IDOR & DbUpdateConcurrencyException
- `✅` `GET /api/v1/users/{id}/roles` (T2.10) - Admin xem Role của User
- `✅` `POST /api/v1/users/{id}/roles` (T2.10) - Admin gán Role cho User
- `✅` `DELETE /api/v1/users/{id}/roles/{roleId}` (T2.10) - Admin gỡ Role khỏi User
- `✅` `GET /api/v1/users/{id}/permissions` (T2.10) - Admin xem Permission của User
- `✅` `POST /api/v1/users/{id}/permissions` (T2.10) - Admin gán Permission cho User
- `✅` `DELETE /api/v1/users/{id}/permissions/{permissionKey}` (T2.10) - Admin gỡ Permission khỏi User

### Roles & Permissions Service (T2.10)
- `✅` `GET /api/v1/roles` - Danh sách Role
- `✅` `POST /api/v1/roles` - Tạo Role mới
- `✅` `PUT /api/v1/roles/{id}` - Cập nhật Role
- `✅` `DELETE /api/v1/roles/{id}` - Xoá Role
- `✅` `GET /api/v1/roles/permissions` - Danh sách toàn bộ Permission hệ thống
- `✅` `GET /api/v1/roles/{id}/permissions` - Xem Permission của Role
- `✅` `POST /api/v1/roles/{id}/permissions` - Gán Permission cho Role
- `✅` `DELETE /api/v1/roles/{id}/permissions/{permissionKey}` - Gỡ Permission khỏi Role

### File Service
- `✅` `POST /api/v1/files/upload` (T2.5)
- `✅` `GET /api/v1/files/{id}` (T2.5)
- `✅` `GET /api/v1/files/{id}/download` (T2.5)
- `✅` `GET /api/v1/files/{id}/preview` (T2.5)
- `✅` `DELETE /api/v1/files/{id}` (T2.5)
- `✅` `GET /api/v1/files` (T2.5) - Danh sách file có phân trang

### Novel Service
- `✅` `POST /api/v1/novels` (T2.6) - Tạo truyện mới (kiểm tra Author đã duyệt)
- `✅` `PUT /api/v1/novels/{id}` (T2.6) - Cập nhật truyện (kiểm tra Ownership + tối ưu DB query)
- `✅` `GET /api/v1/novels` (T2.6) - Danh sách truyện (phân trang)
- `✅` `GET /api/v1/novels/{id}` (T2.6) - Chi tiết truyện
- `✅` `DELETE /api/v1/novels/{id}` (T2.6) - Xoá mềm truyện (kiểm tra Ownership)
- `✅` `PATCH /api/v1/novels/{id}/approve` (T2.6.1) - Admin duyệt truyện (RBAC: CanApproveNovel)

### Author Service
- `✅` `POST /api/v1/authors/me/register` (T2.7.3) - Tự đăng ký làm tác giả (Lấy thông tin từ Profile)
- `✅` `POST /api/v1/authors` (T2.7) - Tạo tác giả (kiểm tra Avatar file)
- `✅` `PUT /api/v1/authors/{id}` (T2.7) - Cập nhật tác giả (Ownership + tối ưu DB query)
- `DELETE /api/v1/authors/{id}` (T2.7) - Xoá mềm tác giả (Ownership)
- `PATCH /api/v1/authors/{id}/approve` (T2.7) - Duyệt/Từ chối tác giả (RBAC: CanApproveAuthor)
- `✅` `GET /api/v1/authors` (T2.7.1) - Danh sách tác giả (phân trang + tìm kiếm)
- `✅` `GET /api/v1/authors/{id}` (T2.7.1) - Chi tiết tác giả

### Wallet & Payment Service
- `✅` `POST /api/v1/wallets/topup` - Tạo URL thanh toán nạp tiền qua VNPay
- `✅` `GET /api/v1/wallets/vnpay-ipn` - Webhook nhận kết quả thanh toán từ VNPay
- `✅` `GET /api/v1/wallets/me` - Lấy thông tin số dư ví
- `✅` `GET /api/v1/wallets/transactions` - Xem lịch sử giao dịch ví (Phân trang)

### Genre Service (Sprint 10)
- `✅` `GET /api/v1/genres` - Lấy danh sách thể loại
- `✅` `POST /api/v1/genres` - Tạo thể loại (Admin)
- `✅` `PUT /api/v1/genres/{id}` - Cập nhật thể loại (Admin)
- `✅` `DELETE /api/v1/genres/{id}` - Xoá thể loại (Admin)

### Chapter Service (Sprint 3)
- `✅` `POST /api/v1/novels/{id}/chapters` (T2.8) - Tạo chương mới (Nhập chữ)
- `✅` `POST /api/v1/novels/{id}/chapters/upload` (T2.8) - Tạo chương mới (Upload file txt)
- `✅` `POST /api/v1/novels/{id}/chapters/upload-epub-bulk` (T2.8.1) - Đăng chương hàng loạt bằng EPUB
- `✅` `POST /api/v1/novels/{id}/chapters/upload-txt-bulk` - Đăng chương hàng loạt từ 1 file TXT lớn
- `✅` `GET /api/v1/novels/{id}/chapters` - Lấy danh sách chương (Phân trang)
- `✅` `GET /api/v1/novels/{id}/chapters/{chapterId}` - Lấy thông tin chi tiết chương
- `✅` `GET /api/v1/chapters/{chapterId}/content` - Đọc nội dung chương (Redis Cache + Đếm View)
- `✅` `POST /api/v1/chapters/{chapterId}/unlock` - Mở khoá (mua) chương truyện bằng xu trong ví
- `✅` `PATCH /api/v1/chapters/{chapterId}/publish` - Xuất bản chương (Hỗ trợ Hangfire hẹn giờ)
- `✅` `PATCH /api/v1/novels/{novelId}/chapters/bulk-publish` - Xuất bản chương hàng loạt (Hỗ trợ hẹn giờ)
- `✅` `DELETE /api/v1/novels/{novelId}/chapters/bulk-delete` - Xoá chương hàng loạt (Cập nhật TotalChapters & LatestChapter)
- `⚠️` `PATCH /api/v1/novels/{novelId}/chapters/bulk-unpublish` - Thu hồi xuất bản chương hàng loạt (Đang hoàn thiện handler)

### Bookmark Service
- `✅` `POST /api/v1/bookmarks` - Bật/tắt Bookmark (Theo dõi truyện)
- `✅` `GET /api/v1/bookmarks` - Lấy danh sách truyện trong tủ sách

### ReadingHistory Service (Sprint 6)
- `✅` `GET /api/v1/ReadingHistories/me` - Lấy danh sách lịch sử đọc truyện của bản thân (Phân trang)

### Notification Service (Sprint 7)
- `✅` `GET /api/v1/Notifications/me` - Lấy danh sách thông báo (Phân trang)
- `✅` `GET /api/v1/Notifications/me/unread-count` - Đếm số lượng thông báo chưa đọc
- `✅` `PATCH /api/v1/Notifications/{id}/read` - Đánh dấu 1 thông báo là đã đọc
- `✅` `PATCH /api/v1/Notifications/me/read-all` - Đánh dấu tất cả thông báo là đã đọc

- [x] Task T2.13 - [Sprint 5] Tích hợp Hangfire Background Job để đồng bộ lượt xem (Views) từ Redis xuống MariaDB định kỳ mỗi 15 phút.

- [x] Task T2.14 - [Sprint 6] Triển khai tính năng Lịch sử đọc truyện (Lưu tự động khi xem chương và lấy danh sách lịch sử).
- [x] Task T2.15 - [Sprint 7] Triển khai hệ thống Thông báo (Notification) Real-time qua SignalR (Lưu Database + Gửi WebSocket).
- [x] Task T2.16 - [Sprint 8] Bookmark truyện: Thêm Entity `NovelBookmark`, API Toggle và Get Bookmarks.
- [x] Task T2.17 - [Sprint 8] Nâng cấp Quy trình Xuất bản Chương: Thêm `PublishDate`, hỗ trợ hẹn giờ xuất bản bằng Hangfire. Tối ưu hiệu năng gửi thông báo (Batch Chunking 500) qua Job ngầm để chống sập DB.

### Review & Comment Service (Sprint 9)
- `✅` `POST /api/v1/novels/{novelId}/reviews` - Đăng đánh giá truyện
- `✅` `GET /api/v1/novels/{novelId}/reviews` - Lấy danh sách đánh giá (phân trang)
- `✅` `PUT /api/v1/novels/{novelId}/reviews/{reviewId}` - Cập nhật đánh giá
- `✅` `DELETE /api/v1/novels/{novelId}/reviews/{reviewId}` - Xoá đánh giá
- `✅` `POST /api/v1/novels/{novelId}/comments` - Đăng bình luận mới (hỗ trợ reply chuẩn hóa 2 cấp)
- `✅` `GET /api/v1/novels/{novelId}/comments` - Lấy danh sách bình luận (phân trang + replies)
- `✅` `PUT /api/v1/novels/{novelId}/comments/{commentId}` - Cập nhật bình luận
- `✅` `DELETE /api/v1/novels/{novelId}/comments/{commentId}` - Xoá bình luận

## Đang làm (Dừng ở đây)
- **Task hiện tại**: Đã hoàn thành đợt 1, 2, 3 và đang thực hiện Đợt 4 (Nâng cao).
  - [x] Tạo Entity `Genre` và `NovelGenre` (Many-to-Many).
  - [x] Triển khai API CRUD cho Thể loại (Admin).
  - [x] Cập nhật luồng Create/Update Novel để gán Thể loại (`GenreIds`).
  - [x] Hoàn thành API Xem số dư ví và Lịch sử giao dịch.
  - [x] Hoàn thành API Cập nhật Chương (Update Chapter) & Xoá mềm (Delete).
  - [x] Hoàn thành Module Comment (Bình luận): DTO, CRUD, Phân trang đệ quy.
  - [x] Triển khai Refresh Token cho Auth Service.
- [x] DevOps (Local): Tự động tải, giải nén và chạy ngầm máy chủ Redis 5.0 (port 6379) trên Windows để phục vụ tính năng Cache và đếm View.

## Trạng thái các API Endpoints

### Auth Service
- `✅` `POST /api/v1/auth/register` (T2.3)
- `✅` `POST /api/v1/auth/login` (T2.3)
- `✅` `POST /api/v1/auth/refresh-token`
- `✅` `POST /api/v1/auth/verify-email` - Xác thực kích hoạt tài khoản qua Gmail
- `✅` `POST /api/v1/auth/resend-verification` - Gửi lại email xác thực
- `✅` `POST /api/v1/auth/forgot-password` - Yêu cầu gửi mã đặt lại mật khẩu qua Gmail
- `✅` `POST /api/v1/auth/reset-password` - Đặt lại mật khẩu mới

### User Service
- `✅` `GET /api/v1/users/{id}/profile` (T2.4)
- `✅` `PUT /api/v1/users/me/profile` (T2.4) - Đã vá lỗi IDOR & DbUpdateConcurrencyException
- `✅` `GET /api/v1/users/{id}/roles` (T2.10) - Admin xem Role của User
- `✅` `POST /api/v1/users/{id}/roles` (T2.10) - Admin gán Role cho User
- `✅` `DELETE /api/v1/users/{id}/roles/{roleId}` (T2.10) - Admin gỡ Role khỏi User
- `✅` `GET /api/v1/users/{id}/permissions` (T2.10) - Admin xem Permission của User
- `✅` `POST /api/v1/users/{id}/permissions` (T2.10) - Admin gán Permission cho User
- `✅` `DELETE /api/v1/users/{id}/permissions/{permissionKey}` (T2.10) - Admin gỡ Permission khỏi User

### Roles & Permissions Service (T2.10)
- `✅` `GET /api/v1/roles` - Danh sách Role
- `✅` `POST /api/v1/roles` - Tạo Role mới
- `✅` `PUT /api/v1/roles/{id}` - Cập nhật Role
- `✅` `DELETE /api/v1/roles/{id}` - Xoá Role
- `✅` `GET /api/v1/roles/permissions` - Danh sách toàn bộ Permission hệ thống
- `✅` `GET /api/v1/roles/{id}/permissions` - Xem Permission của Role
- `✅` `POST /api/v1/roles/{id}/permissions` - Gán Permission cho Role
- `✅` `DELETE /api/v1/roles/{id}/permissions/{permissionKey}` - Gỡ Permission khỏi Role

### File Service
- `✅` `POST /api/v1/files/upload` (T2.5)
- `✅` `GET /api/v1/files/{id}` (T2.5)
- `✅` `GET /api/v1/files/{id}/download` (T2.5)
- `✅` `GET /api/v1/files/{id}/preview` (T2.5)
- `✅` `DELETE /api/v1/files/{id}` (T2.5)
- `✅` `GET /api/v1/files` (T2.5) - Danh sách file có phân trang

### Novel Service
- `✅` `POST /api/v1/novels` (T2.6) - Tạo truyện mới (kiểm tra Author đã duyệt)
- `✅` `PUT /api/v1/novels/{id}` (T2.6) - Cập nhật truyện (kiểm tra Ownership + tối ưu DB query)
- `✅` `GET /api/v1/novels` (T2.6) - Danh sách truyện (phân trang)
- `✅` `GET /api/v1/novels/{id}` (T2.6) - Chi tiết truyện
- `✅` `GET /api/v1/novels/slug/{slug}` - Chi tiết truyện theo Slug (SEO)
- `✅` `DELETE /api/v1/novels/{id}` (T2.6) - Xoá mềm truyện (kiểm tra Ownership)
- `✅` `PATCH /api/v1/novels/{id}/approve` (T2.6.1) - Admin duyệt truyện (RBAC: CanApproveNovel)

### Author Service
- `✅` `POST /api/v1/authors/me/register` (T2.7.3) - Tự đăng ký làm tác giả (Lấy thông tin từ Profile)
- `✅` `POST /api/v1/authors` (T2.7) - Tạo tác giả (kiểm tra Avatar file)
- `✅` `PUT /api/v1/authors/{id}` (T2.7) - Cập nhật tác giả (Ownership + tối ưu DB query)
- `DELETE /api/v1/authors/{id}` (T2.7) - Xoá mềm tác giả (Ownership)
- `PATCH /api/v1/authors/{id}/approve` (T2.7) - Duyệt/Từ chối tác giả (RBAC: CanApproveAuthor)
- `✅` `GET /api/v1/authors` (T2.7.1) - Danh sách tác giả (phân trang + tìm kiếm)
- `✅` `GET /api/v1/authors/{id}` (T2.7.1) - Chi tiết tác giả

### Chapter Service (Sprint 3)
- `✅` `POST /api/v1/novels/{id}/chapters` (T2.8) - Tạo chương mới (Nhập chữ)
# Work-in-Progress (WIP)

## Đã hoàn thành (Completed)
- [x] Task T2.3 - [Auth] Use Cases: Register/Login.
- [x] Task T2.4 - [User] Use Cases: Get User Profile, Update Profile.
- [x] Task T2.5 - [File] Use Cases: Upload, Download, Get, Delete FileStorage.
- [x] Task T2.6 - [Novel] Use Cases: CRUD Novel (Create, Update, Delete, Get List, Get By Id).
- [x] Task T2.6.2 - [Novel] FluentValidation: CreateNovelCommandValidator, UpdateNovelCommandValidator, ApproveNovelCommandValidator.
- [x] Task T2.7 - [Author] Use Cases: Create, Update, Delete, Approve Author (Commands hoàn chỉnh).
- [x] Task T2.7.2 - [Author] FluentValidation: CreateAuthor, UpdateAuthor, DeleteAuthor, ApproveAuthor (chặn Status = Pending).
- [x] Task T2.8 - [Controller] Tạo AuthorsController đầy đủ CRUD + Approve.
- [x] Refactor: Soft Delete - Bỏ Interceptor, chuyển sang explicit `IsDeleted = true` trong Handler.
- [x] Refactor: Chuyển đổi cơ chế gửi thông báo khi tạo truyện mới (`CreateNovel`) sang Hangfire Background Job (`SendNovelCreatedNotificationJob` + MediatR Command).
- [x] Refactor: FullAuditEntity - Đổi `CreatedBy`/`UpdatedBy` từ `string` sang `Guid?`.
- [x] Refactor: ICurrentUserContext - Đổi `UserId` từ `string?` sang `Guid?`, loại bỏ `Guid.Parse()` rải rác.
- [x] Refactor: NovelDto - Bổ sung `Type`, `IsApproved`, `UploaderId`, `UploaderName`.
- [x] Refactor: ErrorCode - Bổ sung `AuthorNameExists`, `InvalidAuthorStatus`, `CantEditAuthor`.
- [x] Refactor: Tối ưu DB Query - Bỏ qua query nếu CoverFileId/AuthorId không đổi (UpdateNovel, UpdateAuthor).
- [x] Refactor: Phân quyền Ownership - Update/Delete Author check `CreatedBy` + `HasPermission`, Update/Delete Novel check `UploaderId`.

- [x] Task T2.9 - [Auth] Triển khai RBAC (Permission-based) hoàn chỉnh: UserPermission entity, JwtProvider add Roles, Custom PermissionAuthorizationHandler.
- [x] Task T2.10 - [Auth] Quản lý Role & Permission (Admin): CRUD Role, gán/gỡ Permission cho Role, gán/gỡ Role và Permission cho User.
- [x] Bugfix (Chapter): Tối ưu hóa thuật toán Regex trong `BulkUploadEpubCommandHandler` để tự động gộp các file HTML trong EPUB và chém nhỏ lại, đồng thời tự động nhận diện và loại bỏ phần Mục lục (TOC) và Giới thiệu bằng điều kiện lọc độ dài `> 200` ký tự.
- [x] DevOps (Local): Tự động tải, cài đặt và chạy ngầm máy chủ MinIO trên Windows. Tự động dùng `mc.exe` (MinIO Client) để đổi Access Policy của bucket `novelplatform` sang Public (Download).
- [x] DevOps (Local): Tự động tải, giải nén và chạy ngầm máy chủ Redis 5.0 (port 6379) trên Windows để phục vụ tính năng Cache và đếm View.
- [x] DevOps: Xử lý sự cố Git quá tải do commit nhầm file `minio.exe` > 100MB (Dùng `git filter-branch` xoá sạch lịch sử cũ và cập nhật `.gitignore`).
- [x] Task T2.11 - [Payment] Tích hợp thanh toán VNPay: Tạo link thanh toán nạp tiền (TopUpWallet) và xử lý IPN Webhook, áp dụng Idempotency Key để chống lặp giao dịch.
- [x] Refactor: UserWallet - Chuyển đổi `RowVersion` sang kiểu `DateTime` (Timestamp) để xử lý DbUpdateConcurrencyException an toàn trên MariaDB Pomelo Provider.
- [x] Task T2.12 - [Chapter] Mua/Mở khoá chương truyện: Kiểm tra số dư ví, trừ tiền, ghi log giao dịch (WalletTransaction) và cấp quyền truy cập chương (ChapterPurchase) trong 1 Transaction.
- [x] Hoàn tất test luồng thanh toán VNPay bằng Ngrok qua Swagger.


## Trạng thái các API Endpoints

### Auth Service
- `✅` `POST /api/v1/auth/register` (T2.3)
- `✅` `POST /api/v1/auth/login` (T2.3)
- `✅` `POST /api/v1/auth/refresh-token`
- `✅` `POST /api/v1/auth/verify-email` - Xác thực kích hoạt tài khoản qua Gmail
- `✅` `POST /api/v1/auth/resend-verification` - Gửi lại email xác thực
- `✅` `POST /api/v1/auth/forgot-password` - Yêu cầu gửi mã đặt lại mật khẩu qua Gmail
- `✅` `POST /api/v1/auth/reset-password` - Đặt lại mật khẩu mới

### User Service
- `✅` `GET /api/v1/users/{id}/profile` (T2.4)
- `✅` `PUT /api/v1/users/me/profile` (T2.4) - Đã vá lỗi IDOR & DbUpdateConcurrencyException
- `✅` `GET /api/v1/users/{id}/roles` (T2.10) - Admin xem Role của User
- `✅` `POST /api/v1/users/{id}/roles` (T2.10) - Admin gán Role cho User
- `✅` `DELETE /api/v1/users/{id}/roles/{roleId}` (T2.10) - Admin gỡ Role khỏi User
- `✅` `GET /api/v1/users/{id}/permissions` (T2.10) - Admin xem Permission của User
- `✅` `POST /api/v1/users/{id}/permissions` (T2.10) - Admin gán Permission của User
- `✅` `DELETE /api/v1/users/{id}/permissions/{permissionKey}` (T2.10) - Admin gỡ Permission khỏi User

### Roles & Permissions Service (T2.10)
- `✅` `GET /api/v1/roles` - Danh sách Role
- `✅` `POST /api/v1/roles` - Tạo Role mới
- `✅` `PUT /api/v1/roles/{id}` - Cập nhật Role
- `✅` `DELETE /api/v1/roles/{id}` - Xoá Role
- `✅` `GET /api/v1/roles/permissions` - Danh sách toàn bộ Permission hệ thống
- `✅` `GET /api/v1/roles/{id}/permissions` - Xem Permission của Role
- `✅` `POST /api/v1/roles/{id}/permissions` - Gán Permission cho Role
- `✅` `DELETE /api/v1/roles/{id}/permissions/{permissionKey}` - Gỡ Permission khỏi Role

### File Service
- `✅` `POST /api/v1/files/upload` (T2.5)
- `✅` `GET /api/v1/files/{id}` (T2.5)
- `✅` `GET /api/v1/files/{id}/download` (T2.5)
- `✅` `GET /api/v1/files/{id}/preview` (T2.5)
- `✅` `DELETE /api/v1/files/{id}` (T2.5)
- `✅` `GET /api/v1/files` (T2.5) - Danh sách file có phân trang

### Novel Service
- `✅` `POST /api/v1/novels` (T2.6) - Tạo truyện mới (kiểm tra Author đã duyệt)
- `✅` `PUT /api/v1/novels/{id}` (T2.6) - Cập nhật truyện (kiểm tra Ownership + tối ưu DB query)
- `✅` `GET /api/v1/novels` (T2.6) - Danh sách truyện (phân trang)
- `✅` `GET /api/v1/novels/{id}` (T2.6) - Chi tiết truyện
- `✅` `DELETE /api/v1/novels/{id}` (T2.6) - Xoá mềm truyện (kiểm tra Ownership)
- `✅` `PATCH /api/v1/novels/{id}/approve` (T2.6.1) - Admin duyệt truyện (RBAC: CanApproveNovel)

### Author Service
- `✅` `POST /api/v1/authors/me/register` (T2.7.3) - Tự đăng ký làm tác giả (Lấy thông tin từ Profile)
- `✅` `POST /api/v1/authors` (T2.7) - Tạo tác giả (kiểm tra Avatar file)
- `✅` `PUT /api/v1/authors/{id}` (T2.7) - Cập nhật tác giả (Ownership + tối ưu DB query)
- `✅` `DELETE /api/v1/authors/{id}` (T2.7) - Xoá mềm tác giả (Ownership)
- `✅` `PATCH /api/v1/authors/{id}/approve` (T2.7) - Duyệt/Từ chối tác giả (RBAC: CanApproveAuthor)
- `✅` `GET /api/v1/authors` (T2.7.1) - Danh sách tác giả (phân trang + tìm kiếm)
- `✅` `GET /api/v1/authors/{id}` (T2.7.1) - Chi tiết tác giả

### Wallet & Payment Service
- `✅` `POST /api/v1/wallets/topup` - Tạo URL thanh toán nạp tiền qua VNPay
- `✅` `GET /api/v1/wallets/vnpay-ipn` - Webhook nhận kết quả thanh toán từ VNPay
- `✅` `GET /api/v1/wallets/me` - Lấy thông tin số dư ví
- `✅` `GET /api/v1/wallets/transactions` - Xem lịch sử giao dịch ví (Phân trang)

### Genre Service (Sprint 10)
- `✅` `GET /api/v1/genres` - Lấy danh sách thể loại
- `✅` `POST /api/v1/genres` - Tạo thể loại (Admin)
- `✅` `PUT /api/v1/genres/{id}` - Cập nhật thể loại (Admin)
- `✅` `DELETE /api/v1/genres/{id}` - Xoá thể loại (Admin)

### Chapter Service (Sprint 3)
- `✅` `POST /api/v1/novels/{id}/chapters` (T2.8) - Tạo chương mới (Nhập chữ)
- `✅` `POST /api/v1/novels/{id}/chapters/upload` (T2.8) - Tạo chương mới (Upload file txt)
- `✅` `POST /api/v1/novels/{id}/chapters/upload-epub-bulk` (T2.8.1) - Đăng chương hàng loạt bằng EPUB
- `✅` `POST /api/v1/novels/{id}/chapters/upload-txt-bulk` - Đăng chương hàng loạt từ 1 file TXT lớn
- `✅` `GET /api/v1/novels/{id}/chapters` - Lấy danh sách chương (Phân trang)
- `✅` `GET /api/v1/novels/{id}/chapters/{chapterId}` - Lấy thông tin chi tiết chương
- `✅` `GET /api/v1/chapters/{chapterId}/content` - Đọc nội dung chương (Redis Cache + Đếm View)
- `✅` `POST /api/v1/chapters/{chapterId}/unlock` - Mở khoá (mua) chương truyện bằng xu trong ví
- `✅` `PATCH /api/v1/chapters/{chapterId}/publish` - Xuất bản chương (Hỗ trợ Hangfire hẹn giờ)
- `✅` `PATCH /api/v1/novels/{novelId}/chapters/bulk-publish` - Xuất bản chương hàng loạt (Hỗ trợ hẹn giờ)
- `✅` `DELETE /api/v1/novels/{novelId}/chapters/bulk-delete` - Xoá chương hàng loạt (Cập nhật TotalChapters & LatestChapter)
- `⚠️` `PATCH /api/v1/novels/{novelId}/chapters/bulk-unpublish` - Thu hồi xuất bản chương hàng loạt (Đang hoàn thiện handler)

### Bookmark Service
- `✅` `POST /api/v1/bookmarks` - Bật/tắt Bookmark (Theo dõi truyện)
- `✅` `GET /api/v1/bookmarks` - Lấy danh sách truyện trong tủ sách

### ReadingHistory Service (Sprint 6)
- `✅` `GET /api/v1/ReadingHistories/me` - Lấy danh sách lịch sử đọc truyện của bản thân (Phân trang)

### Notification Service (Sprint 7)
- `✅` `GET /api/v1/Notifications/me` - Lấy danh sách thông báo (Phân trang)
- `✅` `GET /api/v1/Notifications/me/unread-count` - Đếm số lượng thông báo chưa đọc
- `✅` `PATCH /api/v1/Notifications/{id}/read` - Đánh dấu 1 thông báo là đã đọc
- `✅` `PATCH /api/v1/Notifications/me/read-all` - Đánh dấu tất cả thông báo là đã đọc

- [x] Task T2.13 - [Sprint 5] Tích hợp Hangfire Background Job để đồng bộ lượt xem (Views) từ Redis xuống MariaDB định kỳ mỗi 15 phút.

- [x] Task T2.14 - [Sprint 6] Triển khai tính năng Lịch sử đọc truyện (Lưu tự động khi xem chương và lấy danh sách lịch sử).
- [x] Task T2.15 - [Sprint 7] Triển khai hệ thống Thông báo (Notification) Real-time qua SignalR (Lưu Database + Gửi WebSocket).
- [x] Task T2.16 - [Sprint 8] Bookmark truyện: Thêm Entity `NovelBookmark`, API Toggle và Get Bookmarks.
- [x] Task T2.17 - [Sprint 8] Nâng cấp Quy trình Xuất bản Chương: Thêm `PublishDate`, hỗ trợ hẹn giờ xuất bản bằng Hangfire. Tối ưu hiệu năng gửi thông báo (Batch Chunking 500) qua Job ngầm để chống sập DB.

### Review & Comment Service (Sprint 9)
- `✅` `POST /api/v1/novels/{novelId}/reviews` - Đăng đánh giá truyện
- `✅` `GET /api/v1/novels/{novelId}/reviews` - Lấy danh sách đánh giá (phân trang)
- `✅` `PUT /api/v1/novels/{novelId}/reviews/{reviewId}` - Cập nhật đánh giá
- `✅` `DELETE /api/v1/novels/{novelId}/reviews/{reviewId}` - Xoá đánh giá
- `✅` `POST /api/v1/novels/{novelId}/comments` - Đăng bình luận mới (hỗ trợ reply chuẩn hóa 2 cấp)
- `✅` `GET /api/v1/novels/{novelId}/comments` - Lấy danh sách bình luận (phân trang + replies)
- `✅` `PUT /api/v1/novels/{novelId}/comments/{commentId}` - Cập nhật bình luận
- `✅` `DELETE /api/v1/novels/{novelId}/comments/{commentId}` - Xoá bình luận

## Đang làm (Dừng ở đây)
- **Task hiện tại**: Triển khai tính năng Xác thực tài khoản qua Gmail và Quên/Đặt lại mật khẩu (Auth Email Verification & Forgot Password).
  - [x] Bước 1: Thiết kế kiến trúc Clean Architecture & dựng khung trống (Domain User Entity, ErrorCode, IUserRepo, IEmailService, EmailSettings, Commands, Handlers, Validators, API Endpoints).
  - [x] Bước 2: Hoàn thiện logic nghiệp vụ (Business Logic):
    - [x] EmailService (MailKit + MimeKit + Options Pattern + HTML Button link).
    - [x] RegisterCommandHandler (Sinh token 32-byte, gán token vào User, gửi mail, set Redis rate limit 60s).
    - [x] LoginCommandHandler (Kiểm tra IsEmailVerified, chặn đăng nhập khi chưa xác thực).
    - [x] VerifyEmailCommandHandler (Xác thực token theo Email, cập nhật trạng thái IsEmailVerified, xóa token).
    - [x] ResendVerificationEmailCommandHandler (Chống spam 60s bằng Redis, sinh token mới và gửi lại).
    - [x] ForgotPasswordCommandHandler (Chống spam 60s bằng Redis, sinh token 15 phút, gửi mail đặt lại mật khẩu).
    - [x] ResetPasswordCommandHandler (Xác thực token, hash mật khẩu mới, thu hồi Refresh Token cũ).
  - [ ] Bước 3: Sửa các lỗi nhỏ sau Code Review và chạy Migration cập nhật Database.

## Bước tiếp theo (Next Steps)
- Lập trình viên xử lý 3 điểm review nhỏ trong code.
- Chạy lệnh Migration để cập nhật bảng Users trong MariaDB.
- Test luồng thực tế trên Swagger.
