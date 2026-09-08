using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

namespace NovelPlatform.Application.Helpers
{
    public static class SlugHelper
    {
        public static string GenerateSlug(string input)
        {
            // TODO: Hoàn thiện logic tạo Slug (Chuyển tiếng Việt có dấu thành không dấu, thay khoảng trắng thành gạch ngang, xoá ký tự đặc biệt)
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            // 1. Chuyển chữ hoa thành chữ thường và cắt khoảng trắng đầu/cuối
            input = input.ToLowerInvariant().Trim();

            // 2. Xử lý riêng ký tự đ/Đ (Unicode FormD không tách được chữ này)
            input = input.Replace("đ", "d");

            // 3. Tách các ký tự có dấu thành: ký tự gốc + dấu riêng biệt (FormD)
            var normalizedString = input.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                // Bỏ qua các ký tự dấu (NonSpacingMark)
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            // Đưa chuỗi trở về dạng FormC bình thường
            var result = stringBuilder.ToString().Normalize(NormalizationForm.FormC);

            // 4. Xóa tất cả các ký tự đặc biệt, chỉ giữ lại chữ cái (a-z), số (0-9) và khoảng trắng
            result = Regex.Replace(result, @"[^a-z0-9\s-]", "");

            // 5. Thay thế khoảng trắng hoặc nhiều dấu gạch ngang liên tiếp bằng đúng 1 dấu '-'
            result = Regex.Replace(result, @"[\s-]+", "-").Trim('-');

            return result;
        }
    }
}
