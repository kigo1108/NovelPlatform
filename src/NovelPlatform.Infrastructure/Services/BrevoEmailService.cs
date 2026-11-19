using Microsoft.Extensions.Options;
using NovelPlatform.Application.Interfaces;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Infrastructure.Services;

public class BrevoEmailService : IEmailService
{
    private readonly HttpClient _httpClient;
    private readonly BrevoSettings _settings;

    public BrevoEmailService(HttpClient httpClient, IOptions<BrevoSettings> options)
    {
        _httpClient = httpClient;
        _settings = options.Value;

        // Cấu hình BaseAddress và Headers cho Brevo REST API v3
        _httpClient.BaseAddress = new Uri("https://api.brevo.com/v3/");
        _httpClient.DefaultRequestHeaders.Add("api-key", _settings.ApiKey);
        _httpClient.DefaultRequestHeaders.Add("accept", "application/json");
    }

    public async Task SendEmailVerificationAsync(string toEmail, string username, string token, CancellationToken ct = default)
    {
        var baseUrl = _settings.ClientAppUrl.TrimEnd('/');
        // Dùng &amp; thay vì & trong URL nằm bên trong HTML attribute (href)
        // để tránh HTML parser của email client (Gmail, Outlook) cắt đứt URL tại dấu &
        var verifyLink = $"{baseUrl}/verify-email?email={Uri.EscapeDataString(toEmail)}&amp;token={Uri.EscapeDataString(token)}";
        var subject = "[Khởi Nguồn Truyện] Xác thực tài khoản của bạn";
        var htmlContent = $@"
            <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e0e0e0; border-radius: 8px;'>
                <h2 style='color: #2b6cb0;'>Khởi Nguồn Truyện - Xác thực tài khoản</h2>
                <p>Xin chào <b>{username}</b>,</p>
                <p>Cảm ơn bạn đã đăng ký tài khoản. Vui lòng bấm vào nút bên dưới để kích hoạt tài khoản của bạn:</p>
                <div style='text-align: center; margin: 30px 0;'>
                    <a href='{verifyLink}' style='background-color: #3182ce; color: white; padding: 12px 24px; text-decoration: none; border-radius: 6px; font-weight: bold; display: inline-block;'>Kích Hoạt Tài Khoản</a>
                </div>
                <p style='color: #718096; font-size: 13px;'>Link có hiệu lực trong 15 phút. Nếu bạn không thực hiện yêu cầu này, vui lòng bỏ qua email.</p>
            </div>";

        await SendBrevoEmailAsync(toEmail, username, subject, htmlContent, ct);
    }

    public async Task SendPasswordResetAsync(string toEmail, string username, string token, CancellationToken ct = default)
    {
        var baseUrl = _settings.ClientAppUrl.TrimEnd('/');
        // Dùng &amp; thay vì & trong URL nằm bên trong HTML attribute (href)
        // để tránh HTML parser của email client (Gmail, Outlook) cắt đứt URL tại dấu &
        var resetLink = $"{baseUrl}/reset-password?email={Uri.EscapeDataString(toEmail)}&amp;token={Uri.EscapeDataString(token)}";
        var subject = "[Khởi Nguồn Truyện] Đặt lại mật khẩu tài khoản";
        var htmlContent = $@"
            <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e0e0e0; border-radius: 8px;'>
                <h2 style='color: #2b6cb0;'>Khởi Nguồn Truyện - Đặt lại mật khẩu</h2>
                <p>Xin chào <b>{username}</b>,</p>
                <p>Chúng tôi nhận được yêu cầu đặt lại mật khẩu cho tài khoản của bạn. Vui lòng bấm vào nút bên dưới để tạo mật khẩu mới:</p>
                <div style='text-align: center; margin: 30px 0;'>
                    <a href='{resetLink}' style='background-color: #3182ce; color: white; padding: 12px 24px; text-decoration: none; border-radius: 6px; font-weight: bold; display: inline-block;'>Đặt Lại Mật Khẩu</a>
                </div>
                <p style='color: #718096; font-size: 13px;'>Liên kết có hiệu lực trong vòng 15 phút. Nếu bạn không yêu cầu thay đổi mật khẩu, vui lòng bỏ qua email này.</p>
            </div>";

        await SendBrevoEmailAsync(toEmail, username, subject, htmlContent, ct);
    }

    private async Task SendBrevoEmailAsync(string toEmail, string toName, string subject, string htmlContent, CancellationToken ct)
    {
        var payload = new
        {
            sender = new
            {
                name = _settings.SenderName,
                email = _settings.SenderEmail
            },
            to = new[]
            {
                new
                {
                    email = toEmail,
                    name = string.IsNullOrWhiteSpace(toName) ? toEmail : toName
                }
            },
            subject,
            htmlContent,
        };

        var response = await _httpClient.PostAsJsonAsync("smtp/email", payload, ct);

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(ct);
            throw new HttpRequestException($"Lỗi gửi email qua Brevo API: {response.StatusCode} - {errorBody}");
        }
    }
}
