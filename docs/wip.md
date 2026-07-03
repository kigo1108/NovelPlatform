# Roadmap & Work-in-Progress

## Đã hoàn thành (Completed)
- [x] Task T2.3 - [User] Use Cases: Auth Register/Login.
- [x] Task T2.4 - [User] Use Cases: Get User Profile, Update Profile.

## Trạng thái các API Endpoints
### User Service
- `✅` `POST /api/v1/auth/register` (Từ T2.3)
- `✅` `POST /api/v1/auth/login` (Từ T2.3)
- `✅` `GET /api/v1/users/{id}/profile` (T2.4 - Lấy hồ sơ người dùng)
- `✅` `PUT /api/v1/users/{id}/profile` (T2.4 - Cập nhật hồ sơ người dùng)

## Đang làm (Dừng ở đây)
- File đang sửa: Không. Đang ở bước Lên kế hoạch.
- Task hiện tại: Task T2.5 - [File] Use Cases: Upload FileStorage, Download FileStorage
- Vấn đề gặp phải: Mới bắt đầu thiết kế Entity.

## Bước tiếp theo (Next Steps)
- Cần làm gì tiếp theo: 
  1. Tạo Entity `FileStorage` ở tầng Domain.
  2. Tạo cấu hình EF Core cho `FileStorage`.
  3. Gợi ý migration cho Developer.
  4. Tạo DTOs, Handlers (Upload/Download) và Controller rỗng theo chuẩn Mentor/Mentee.
