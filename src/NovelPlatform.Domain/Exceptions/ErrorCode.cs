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
        
        [Description("Email đã được sử dụng")]
        EmailExists = 1001,
        
        [Description("Tên đăng nhập đã được sử dụng")]
        UsernameExists = 1002,

        [Description("Tên đăng nhập hoặc mật khẩu không đúng")]
        UsernameOrPasswordIncorrect = 1003,
    }
}
