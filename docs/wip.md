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
- [x] Refactor: FullAuditEntity - Đổi `CreatedBy`/`UpdatedBy` từ `string` sang `Guid?`.
- [x] Refactor: ICurrentUserContext - Đổi `UserId` từ `string?` sang `Guid?`, loại bỏ `Guid.Parse()` rải rác.
- [x] Refactor: NovelDto - Bổ sung `Type`, `IsApproved`, `UploaderId`, `UploaderName`.
- [x] Refactor: ErrorCode - Bổ sung `AuthorNameExists`, `InvalidAuthorStatus`, `CantEditAuthor`.
- [x] Refactor: Tối ưu DB Query - Bỏ qua query nếu CoverFileId/AuthorId không đổi (UpdateNovel, UpdateAuthor).
- [x] Refactor: Phân quyền Ownership - Update/Delete Author check `CreatedBy` + `HasPermission`, Update/Delete Novel check `UploaderId`.

## Trạng thái các API Endpoints

### Auth Service
- `✅` `POST /api/v1/auth/register` (T2.3)
- `✅` `POST /api/v1/auth/login` (T2.3)

### User Service
- `✅` `GET /api/v1/users/{id}/profile` (T2.4)
- `✅` `PUT /api/v1/users/me/profile` (T2.4) - Đã vá lỗi IDOR & DbUpdateConcurrencyException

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
- `✅` `PATCH /api/v1/novels/{id}/approve` (T2.6.1) - Admin duyệt truyện

### Author Service
- `✅` `POST /api/v1/authors` (T2.7) - Tạo tác giả (kiểm tra Avatar file)
- `✅` `PUT /api/v1/authors/{id}` (T2.7) - Cập nhật tác giả (Ownership + tối ưu DB query)
- `✅` `DELETE /api/v1/authors/{id}` (T2.7) - Xoá mềm tác giả (Ownership)
- `✅` `PATCH /api/v1/authors/{id}/approve` (T2.7) - Duyệt/Từ chối tác giả
- `✅` `GET /api/v1/authors` (T2.7.1) - Danh sách tác giả (phân trang + tìm kiếm)
- `✅` `GET /api/v1/authors/{id}` (T2.7.1) - Chi tiết tác giả

## Đang làm (Dừng ở đây)
- Task hiện tại: Triển khai RBAC (Role-Based Access Control) và Policy-based Authorization trong Program.cs. Cần đảm bảo phân quyền Admin rõ ràng cho các API duyệt truyện, tác giả.

## Bước tiếp theo (Next Steps)
1. **Ngay bây giờ:** Thêm Role vào Auth/Token, cấu hình Policy (`RequireAdminRole`) trong `Program.cs`.
2. **Tiếp theo:** Gắn Policy `[Authorize(Policy = "...")]` vào các Controller (ApproveNovel, ApproveAuthor...).
3. **Sau đó:** Bắt đầu module Chapter (DTOs, Repository, MinIO, Redis Cache-Aside).
