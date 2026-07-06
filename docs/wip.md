# Roadmap & Work-in-Progress

## Đã hoàn thành (Completed)
- [x] Task T2.3 - [User] Use Cases: Auth Register/Login.
- [x] Task T2.4 - [User] Use Cases: Get User Profile, Update Profile.
- [x] Task T2.5 - [File] Use Cases: Upload, Download, Get, Delete FileStorage.

## Trạng thái các API Endpoints
### User Service
- `✅` `POST /api/v1/auth/register` (Từ T2.3)
- `✅` `POST /api/v1/auth/login` (Từ T2.3)
- `✅` `GET /api/v1/users/{id}/profile` (T2.4)
- `✅` `PUT /api/v1/users/me/profile` (T2.4) - Đã vá lỗi IDOR & DbUpdateConcurrencyException

### File Service
- `✅` `POST /api/v1/files/upload` (T2.5)
- `✅` `GET /api/v1/files/{id}` (T2.5)
- `✅` `GET /api/v1/files/{id}/download` (T2.5)
- `✅` `GET /api/v1/files/{id}/preview` (T2.5)
- `✅` `DELETE /api/v1/files/{id}` (T2.5)
- `✅` `GET /api/v1/files` (T2.5) - API lấy danh sách file có phân trang

## Đang làm (Dừng ở đây)
- Task hiện tại: Task T2.6 - [Novel] Use Cases: Create Novel, Update Novel, Get List Novels.
- Vấn đề gặp phải: Đã cập nhật Entity `Novel` (thêm Description, AuthorId, CoverFileId). Đã tạo file `.cursorrules` chứa toàn bộ rules từ `AGENTS.md`.

## Bước tiếp theo (Next Steps)
- Cần làm gì tiếp theo: 
  1. Tạo `INovelRepo` và `NovelRepository`.
  2. Tạo các DTOs cho Novel.
  3. Tạo các Commands/Queries rỗng (Create, Update, GetList).
  4. Triển khai controller cho Novel.
