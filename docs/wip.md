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
- `✅` `PUT /api/v1/users/{id}/profile` (T2.4)

### File Service
- `✅` `POST /api/v1/files/upload` (T2.5)
- `✅` `GET /api/v1/files/{id}` (T2.5)
- `✅` `GET /api/v1/files/{id}/download` (T2.5)
- `✅` `GET /api/v1/files/{id}/preview` (T2.5)
- `✅` `DELETE /api/v1/files/{id}` (T2.5)

## Đang làm (Dừng ở đây)
- File đang sửa: Không có.
- Task hiện tại: Đã xong T2.5. Đợi giao Task T2.6 (Quản lý Novel).
- Vấn đề gặp phải: Không.

## Bước tiếp theo (Next Steps)
- Cần làm gì tiếp theo: 
  1. Triển khai các Use Cases của Novel (Task T2.6).
