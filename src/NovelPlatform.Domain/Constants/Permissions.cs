/// <summary>
/// Danh sách tất cả Permission Keys được hardcode trong hệ thống.
/// Đây là "nguồn sự thật" duy nhất — Admin chỉ được gán các key có trong class này.
/// Format: [resource].[action]
/// </summary>
namespace NovelPlatform.Domain.Constants
{
    public static class Permissions
    {
        // ── NOVEL ──────────────────────────────────────────────
        public static class Novel
        {
            public const string View   = "novel.view";    // Xem danh sách truyện
            public const string Create = "novel.create";  // Tạo truyện mới
            public const string Edit   = "novel.edit";    // Sửa thông tin truyện
            public const string Delete = "novel.delete";  // Xoá truyện
            public const string Publish = "novel.publish"; // Xuất bản / gỡ xuất bản
            public const string Approve = "novel.approve"; // duyệt truyện
        }

        // ── CHAPTER ───────────────────────────────────────────
        public static class Chapter
        {
            public const string View    = "chapter.view";    // Xem chương
            public const string Create  = "chapter.create";  // Tạo chương mới
            public const string Edit    = "chapter.edit";    // Sửa nội dung chương
            public const string Delete  = "chapter.delete";  // Xoá chương
            public const string Publish = "chapter.publish"; // Xuất bản chương (draft → active)
        }

        // ── USER ──────────────────────────────────────────────
        public static class User
        {
            public const string View   = "user.view";   // Xem thông tin user khác
            public const string Edit   = "user.edit";   // Sửa thông tin user khác
            public const string Ban    = "user.ban";    // Cấm tài khoản
            public const string Delete = "user.delete"; // Xoá tài khoản
        }

        // ── WALLET ────────────────────────────────────────────
        public static class Wallet
        {
            public const string View    = "wallet.view";    // Xem số dư ví
            public const string TopUp   = "wallet.topup";   // Nạp tiền
            public const string Refund  = "wallet.refund";  // Hoàn tiền (Admin)
        }

        // ── ROLE / PERMISSION MANAGEMENT ──────────────────────
        public static class RoleManagement
        {
            public const string View   = "role.view";   // Xem danh sách role
            public const string Create = "role.create"; // Tạo role mới
            public const string Edit   = "role.edit";   // Sửa role
            public const string Delete = "role.delete"; // Xoá role
            public const string Assign = "role.assign"; // Gán role cho user
        }

        // ── Author ────────────────────────────────────────────
        public static class Author
        {
            public const string Edit = "author.edit"; // Sửa tác giả
            public const string Approve = "author.approve"; // duyệt tác giả
        }
    }
}
