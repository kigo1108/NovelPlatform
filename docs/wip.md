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

### Novel Service
- `✅` `POST /api/v1/novels` (T2.6) - Tạo truyện mới
- `✅` `PUT /api/v1/novels/{id}` (T2.6) - Cập nhật thông tin truyện
- `✅` `GET /api/v1/novels` (T2.6) - Lấy danh sách truyện (có phân trang)
- `✅` `GET /api/v1/novels/{id}` (T2.6) - Lấy chi tiết truyện
- `✅` `DELETE /api/v1/novels/{id}` (T2.6) - Xoá truyện

## Đang làm (Dừng ở đây)
- Task hiện tại: Lên kế hoạch cho Task T2.7 (Quản lý chương truyện - Chapter).
- Vấn đề gặp phải: Đã hoàn thành hệ thống Novel cơ bản. Sắp tới sẽ triển khai luồng Chapter + Redis Cache-Aside.

## Bước tiếp theo (Next Steps)
- Cần làm gì tiếp theo: 
  1. Tạo `Chapter` DTOs, Repository.
  2. Triển khai API đăng chương mới lên MinIO + cập nhật DB.
  3. Triển khai API đọc chương có tích hợp Redis Cache-Aside.
