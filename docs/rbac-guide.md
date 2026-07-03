# Hướng dẫn Hệ thống Phân quyền (RBAC) - Novel Platform

## 1. Tổng quan Kiến trúc RBAC
Hệ thống sử dụng mô hình **Role-Based Access Control (RBAC)** linh hoạt, tách biệt rõ ràng giữa "Quyền" (Permission) cố định và "Vai trò" (Role) động.

- **Permission (Quyền):** Là các hành vi/tính năng cụ thể (VD: xóa truyện, khóa user). Quyền được **hardcode** trong code bằng các hằng số.
- **Role (Vai trò):** Là tập hợp các quyền. Admin có thể tự do tạo ra các Vai trò mới trong lúc runtime (Ví dụ: "Biên tập viên", "Cộng tác viên") và gán/gỡ Quyền cho Vai trò đó tùy ý.
- **User (Người dùng):** Mỗi user được gán một hoặc nhiều Vai trò. Hệ thống sẽ tự động tổng hợp tất cả Quyền từ các Vai trò của User.

## 2. Cấu trúc Database (Các Entities)
RBAC được định nghĩa qua 4 Entity chính nằm ở tầng `Domain/Entities`:
1. `Role`: Bảng chứa danh sách các Vai trò (Name, Description).
2. `Permission`: Bảng danh mục Quyền (dùng để đồng bộ và hiển thị trên giao diện quản trị).
3. `RolePermission`: Bảng nối định nghĩa Vai trò nào có những Quyền nào. Điểm đặc biệt: Bảng này chỉ lưu trực tiếp `PermissionKey` (dạng chuỗi) để dễ truy vấn nhanh.
4. `UserRole`: Bảng nối định nghĩa User nào đang giữ Vai trò nào.

## 3. "Nguồn sự thật" (Source of Truth) của Quyền
Toàn bộ danh sách quyền được tập trung tại một file duy nhất:
👉 `src/NovelPlatform.Domain/Constants/Permissions.cs`

**Quy ước đặt tên:** `[Tài_nguyên].[Hành_động]`
Ví dụ:
- `novel.create` (Tạo truyện mới)
- `chapter.publish` (Xuất bản chương)
- `wallet.topup` (Nạp tiền)
- `user.ban` (Khóa tài khoản)

*Khi code logic kiểm tra quyền, developer bắt buộc phải gọi từ class Constants này để đảm bảo Type-Safety (tránh gõ sai lỗi chính tả).*

## 4. Luồng xử lý với JWT Token (Authentication)
Để tối ưu hóa hiệu năng, hệ thống không gọi xuống Database mỗi khi cần kiểm tra quyền.

1. **Lúc Đăng nhập:** Hệ thống dùng hàm `IUserRepo.GetPermissionsAsync(userId)` để quét và lấy toàn bộ tập Quyền mà user sở hữu.
2. **Sinh JWT:** Đưa danh sách quyền này vào JWT Payload dưới dạng các Claim có key là `"permission"`.
3. **Kết quả Token (Payload):**
   ```json
   {
     "sub": "id-cua-user",
     "permission": ["novel.create", "novel.edit", "chapter.publish"]
   }
   ```

## 5. Cách kiểm tra quyền trong Application (Authorization)
Để kiểm tra quyền, bạn chỉ cần Inject interface `ICurrentUserContext` vào các Use-Case (Handlers). Hệ thống đã tự động bóc tách (parse) quyền từ HTTP Token vào trong Context này thông qua `CurrentUserContext.cs`.

**Ví dụ thực tế trong Handler:**
```csharp
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Constants;

public class CreateNovelCommandHandler : IRequestHandler<CreateNovelCommand, Result<Guid>>
{
    private readonly ICurrentUserContext _currentUser;

    public CreateNovelCommandHandler(ICurrentUserContext currentUser)
    {
        _currentUser = currentUser;
    }

    public async Task<Result<Guid>> Handle(CreateNovelCommand request, CancellationToken cancellationToken)
    {
        // 1. Kiểm tra xem user có quyền "novel.create" hay không?
        if (!_currentUser.HasPermission(Permissions.Novel.Create))
        {
            return Result.Failure<Guid>(new Error("Forbidden", "Bạn không có quyền tạo truyện mới."));
        }

        // 2. Nếu vượt qua, thực hiện nghiệp vụ...
        // ...
    }
}
```

## 6. Lợi ích thiết kế
- **Zero DB Hit khi Auth:** Mọi API request gọi vào hệ thống không cần Query CSDL để lấy quyền, vì JWT Token đã bao hàm tất cả. Phù hợp cho yêu cầu hiệu năng cao.
- **Admin toàn quyền kiểm soát Role:** Việc thêm bớt chức năng cho một nhóm người dùng (VD: tước quyền đăng truyện của toàn bộ "Cộng tác viên") có thể thực hiện tức thì trên DB mà không cần sửa code.
- **Dễ Maintain:** Mọi Const, logic lấy quyền và check quyền đều được quy hoạch rõ vào các layer Domain, Infastructure và Application tuân thủ Clean Architecture.
