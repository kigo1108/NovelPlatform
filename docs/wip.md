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

- [x] Task T2.9 - [Auth] Triển khai RBAC (Permission-based) hoàn chỉnh: UserPermission entity, JwtProvider add Roles, Custom PermissionAuthorizationHandler.
- [x] Task T2.10 - [Auth] Quản lý Role & Permission (Admin): CRUD Role, gán/gỡ Permission cho Role, gán/gỡ Role và Permission cho User.

## Trạng thái các API Endpoints

### Auth Service
- `✅` `POST /api/v1/auth/register` (T2.3)
- `✅` `POST /api/v1/auth/login` (T2.3)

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
- `✅` `POST /api/v1/authors` (T2.7) - Tạo tác giả (kiểm tra Avatar file)
- `✅` `PUT /api/v1/authors/{id}` (T2.7) - Cập nhật tác giả (Ownership + tối ưu DB query)
- `✅` `DELETE /api/v1/authors/{id}` (T2.7) - Xoá mềm tác giả (Ownership)
- `✅` `PATCH /api/v1/authors/{id}/approve` (T2.7) - Duyệt/Từ chối tác giả (RBAC: CanApproveAuthor)
- `✅` `GET /api/v1/authors` (T2.7.1) - Danh sách tác giả (phân trang + tìm kiếm)
- `✅` `GET /api/v1/authors/{id}` (T2.7.1) - Chi tiết tác giả

### Chapter Service (Sprint 3)
- `✅` `POST /api/v1/novels/{novelId}/chapters` (T3.1) - Tạo chương mới (Lưu MinIO)
- `✅` `GET /api/v1/chapters/{chapterId}/content` (T3.2) - Đọc nội dung chương (Cache-Aside Redis + MinIO)

## Đang làm (Dừng ở đây)
- Task hiện tại: Đã hoàn tất bộ API cơ bản cho Module Chapter (Sprint 3). Lập trình viên tự viết/ôn tập code.
- Vấn đề gặp phải: Chờ Lập trình viên kiểm tra lại qua Postman.

## Bước tiếp theo (Next Steps)
1. **Lập trình viên:** Test thử API Create Chapter (Upload text lên MinIO) và Get Chapter (Lưu Cache Redis).
2. **Hệ thống:** Nếu test thành công, sẽ chuyển sang làm API Đếm View (StringIncrementAsync) hoặc Chức năng Thanh toán chương.
