## Đang làm (Dừng ở đây)
- File đang sửa: `src/NovelPlatform.Infrastructure/Persistence/Repositories/UserRepository.cs`, `IUserRepo.cs`, `CurrentUserContext.cs`
- Task hiện tại: Triển khai hệ thống phân quyền RBAC cho tầng Domain và Infrastructure (Đã fix lỗi compile, lấy Permissions từ Role và chuẩn bị logic parse từ JWT Claims).
- Vấn đề gặp phải: (Đã xử lý xong) Lỗi compile do sai syntax và namespace ở UserRepository. Hiện tại build success (chỉ còn warning CS8714 ở `ValidationBehavior.cs`).

## Bước tiếp theo (Next Steps)
- Cần làm gì tiếp theo: Chuyển sang Task T2.3 - Implement Use Cases (Commands/Queries) cho luồng Auth (Register, Login). Phần Login Command cần tích hợp logic sinh JWT có chứa các quyền (Permissions) vừa lấy được từ hệ thống RBAC.
