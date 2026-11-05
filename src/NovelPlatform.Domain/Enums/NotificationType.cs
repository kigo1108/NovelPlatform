namespace NovelPlatform.Domain.Enums
{
    public enum NotificationType
    {
        Unknown = 0,
        System = 1,       // Hệ thống chung (Bảo trì, cập nhật...)
        Account = 2,      // Liên quan đến quản lý của admin
        Novel = 3,        // Xét duyệt truyện dành cho admin (Truyện được duyệt/từ chối)
        Chapter = 4,      // Dành cho độc giả (Có chương mới ra lò)
        Finance = 5,      // Liên quan đến ví tiền (Nạp tiền, trừ tiền mua chương)
        Social = 6,        // Tương tác (Có comment mới, có người follow)
        Author = 7,        // Liên quan đến duyệt tác giả của người dùng
        Novels = 8,        // Truyện được duyệt hoặc từ chối
    }
}
