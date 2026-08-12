namespace NovelPlatform.Domain.Enums
{
    public enum NotificationType
    {
        Unknown = 0,
        System = 1,       // Hệ thống chung (Bảo trì, cập nhật...)
        Account = 2,      // Liên quan đến tài khoản (Duyệt tác giả, khoá acc...)
        Novel = 3,        // Chuyện bếp núc của tác giả (Truyện được duyệt/từ chối)
        Chapter = 4,      // Dành cho độc giả (Có chương mới ra lò)
        Finance = 5,      // Liên quan đến ví tiền (Nạp tiền, trừ tiền mua chương)
        Social = 6        // Tương tác (Có comment mới, có người follow)
    }
}
