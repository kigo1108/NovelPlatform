using System.ComponentModel;

namespace NovelPlatform.Domain.Exceptions
{
    public enum ErrorCode
    {
        [Description("Không tìm thấy dữ liệu")]
        NotFound = 404,

        [Description("Dữ liệu đầu vào không hợp lệ")]
        InvalidInput = 400,

        [Description("Không có quyền truy cập")]
        UnAuthorized = 401,

        [Description("Không đủ số dư trong ví")]
        BalanceNotEnough = 4000,

        [Description("Lỗi đồng thời (Concurrency)")]
        ConcurrencyError = 4009,

        [Description("Trùng lặp giao dịch (Idempotency)")]
        IdempotencyConflict = 4002,

        [Description("Lỗi hệ thống")]
        SystemError = -999,

        [Description("Lỗi hệ thống, vui lòng thử lại sau")]
        InternalServerError = 500,
        
        

        // User
        [Description("Email đã được sử dụng")]
        EmailExists = 1001,
        
        [Description("Tên đăng nhập đã được sử dụng")]
        UsernameExists = 1002,

        [Description("Tên đăng nhập hoặc mật khẩu không đúng")]
        UsernameOrPasswordIncorrect = 1003,

        [Description("Người dùng không tồn tại")]
        UserNotFound = 1004,

        [Description("Người dùng chưa đăng nhập")]
        UserNotLoggedIn = 1005,

        [Description("Tài khoản chưa được xác thực email")]
        EmailNotVerified = 1006,

        [Description("Mã xác thực không hợp lệ hoặc đã hết hạn")]
        InvalidOrExpiredToken = 1007,

        [Description("Email này đã được xác thực trước đó")]
        EmailAlreadyVerified = 1008,

        // Profile
        [Description("Hồ sơ người dùng không tồn tại")]
        ProfileNotFound = 2001,


        // novel
        [Description("Tác giả không được để trống")]
        AuthorRequired = 3001,
        [Description("Bạn Chưa được duyệt làm tác giả")]
        UserNotApprovedAsAuthor = 3003,
        [Description("Bạn không có quyền chỉnh sửa tiểu thuyết này")]
        CantEditNovel = 3004,
        [Description("Tiểu thuyết không tồn tại")]
        NovelNotFound = 3005,
        [Description("Bạn không thể xem thông tin tiểu thuyết của người khác")]
        CantReadInfoNovel = 3006,
        [Description("Comment không thuộc tiểu thuyết này")]
        CommentNotBelongToNovel = 3007,

        // Author
        [Description("Trạng thái duyệt không hợp lệ")]
        InvalidAuthorStatus = 3102,
        [Description("Tác giả không tồn tại hoặc chưa được duyệt")]
        AuthorNotFound = 3103,
        [Description("Bạn không có quyền sửa tác giả này")]
        CantEditAuthor = 3104,
        [Description("Tên tác giả hoặc hồ sơ tác giả đã tồn tại")]
        AuthorNameExists = 3105,

        // File
        [Description("File không tồn tại")]
        FileNotFound = 4001,

        // Role & Permission Management
        [Description("Tên Role đã tồn tại")]
        RoleNameExists = 5001,
        [Description("Role không tồn tại")]
        RoleNotFound = 5002,
        [Description("Permission không tồn tại")]
        PermissionNotFound = 5003,
        [Description("Role đã có Permission này")]
        RoleAlreadyHasPermission = 5004,
        [Description("User đã có Role này")]
        UserAlreadyHasRole = 5005,
        [Description("User đã có Permission này")]
        UserAlreadyHasPermission = 5006,

        // Chapter
        [Description("Chapter đã tồn tại trong truyện")]
        ChapterNumberExists = 6001,
        [Description("Bạn không có quyền thêm chương vào truyện này")]
        CanAddChapter = 6002,
        [Description("Chapter không tồn tại")]
        ChapterNotFound = 6003,
        [Description("Bạn đã mua chương này rồi")]
        ChapterAlreadyPurchased = 6004,
        [Description("Chương này yêu cầu thanh toán để đọc")]
        ChapterRequiresPurchase = 6005,
        [Description("Chữ ký thanh toán không hợp lệ")]
        InvalidPaymentSignature = 6006,
        [Description("Chương này miễn phí")]
        ChapterFree = 6007,
        [Description("Giá tiền không được âm")]
        ChapterNotBeNegative =6008,
        [Description("Bạn chưa mua chương này")]
        ChapterNotPurchased = 6009,
        [Description("Chương này chỉ tác giả mới được xem")]
        CantReadChapter = 6010,
        [Description("Bạn không có quyền công bố chương này")]
        CantPublishChapter = 6011,
        [Description("Bạn không có quyền xóa chương này")]
        CantDeleteChapter = 6012,
        [Description("Bạn không có quyền cập nhật chương này")]
        CantUpdateChapter = 6013,

        // Wallet
        [Description("Ví không tồn tại")]
        WalletNotFound = 7001,
        [Description("Số dư trong ví không đủ")]
        InsufficientWalletBalance = 7002,

        // Notification
        [Description("Không tìm thấy thông báo")]
        NotificationNotFound = 8001,
        [Description("không thể đọc thông báo của người khác")]
        CantReadNotificationOtherUser = 8002,

        // Bookmark
        [Description("Không tìm thấy bookmark")]
        BookMarkNotFound = 9001,

        // Review & Comment
        [Description("Bạn đã đánh giá truyện này rồi")]
        AlreadyReviewed = 10001,
        [Description("Không tìm thấy đánh giá")]
        ReviewNotFound = 10002,
        [Description("Không tìm thấy bình luận")]
        CommentNotFound = 10003,
        [Description("Điểm đánh giá không hợp lệ (Phải từ 1 đến 5)")]
        InvalidRating = 10004,
        [Description("Không thể cập nhật đánh giá của người khác")]
        CantUpdateReviewOtherUser = 10005,

        // Genre
        [Description("không tìm thấy thể loại")]
        GenreNotFound = 11001,

        // Security
        [Description("Token không hợp lệ")]
        InvalidToken = 12001,
        [Description("Refresh Token không hợp lệ hoặc đã hết hạn")]
        InvalidRefreshToken = 12002

    }
}
