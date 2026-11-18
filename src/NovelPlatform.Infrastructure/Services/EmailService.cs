using Google.Protobuf;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using Mysqlx.Session;
using NovelPlatform.Application.Interfaces;
using System;
using System.Net;
using System.Reactive.Subjects;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings _emailSettings;

    public EmailService(IOptions<EmailSettings> emailOptions)
    {
        _emailSettings = emailOptions.Value;
    }

    public async Task SendEmailVerificationAsync(string toEmail, string username, string token, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(toEmail);
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentException.ThrowIfNullOrWhiteSpace(token);

        var baseUrl = _emailSettings.ClientAppUrl.TrimEnd('/');
        var verifyLink = $"{baseUrl}/verify-email?email={Uri.EscapeDataString(toEmail)}&token={Uri.EscapeDataString(token)}";
        var safeUsername = WebUtility.HtmlEncode(username);
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));
        message.To.Add(new MailboxAddress(username, toEmail));
        message.Subject = "[Khởi Nguồn Truyện] Xác thực tài khoản của bạn";
        var bodyBuilder = new BodyBuilder
        {
            HtmlBody = $@"
            <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e0e0e0; border-radius: 8px;'>
                <h2 style='color: #2b6cb0;'>Khởi Nguồn Truyện - Xác thực tài khoản</h2>
                <p>Xin chào <b>{safeUsername}</b>,</p>
                <p>Cảm ơn bạn đã đăng ký tài khoản. Vui lòng bấm vào nút bên dưới để kích hoạt tài khoản của bạn:</p>
                <div style='text-align: center; margin: 30px 0;'>
                    <a href='{verifyLink}' style='background-color: #3182ce; color: white; padding: 12px 24px; text-decoration: none; border-radius: 6px; font-weight: bold; display: inline-block;'>Kích Hoạt Tài Khoản</a>
                </div>
                <p style='color: #718096; font-size: 13px;'>Link có hiệu lực trong 15 phút. Nếu bạn không thực hiện yêu cầu này, vui lòng bỏ qua email.</p>
            </div>",
            TextBody = $"Xin chào {username}, truy cập liên kết sau để kích hoạt tài khoản Khởi Nguồn Truyện (hiệu lực 15 phút): {verifyLink}"
        };
        message.Body = bodyBuilder.ToMessageBody();
        using var client = new SmtpClient();
        try
        {
            await client.ConnectAsync(_emailSettings.SmtpHost, _emailSettings.SmtpPort, SecureSocketOptions.StartTls, ct);
            await client.AuthenticateAsync(_emailSettings.SenderEmail, _emailSettings.AppPassword, ct);
            await client.SendAsync(message, ct);
        }
        finally
        {
            if (client.IsConnected)
            {
                await client.DisconnectAsync(true, ct);
            }
        }
    }



    public async Task SendPasswordResetAsync(string toEmail, string username, string token, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(toEmail);
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentException.ThrowIfNullOrWhiteSpace(token);

        var baseUrl = _emailSettings.ClientAppUrl.TrimEnd('/');
        var resetLink = $"{baseUrl}/reset-password?email={Uri.EscapeDataString(toEmail)}&token={Uri.EscapeDataString(token)}";
        var safeUsername = WebUtility.HtmlEncode(username);

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));
        message.To.Add(new MailboxAddress(username, toEmail));
        message.Subject = "[Khởi Nguồn Truyện] Đặt lại mật khẩu tài khoản";

        var bodyBuilder = new BodyBuilder
        {
            HtmlBody = $@"
            <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e0e0e0; border-radius: 8px;'>
                <h2 style='color: #2b6cb0;'>Khởi Nguồn Truyện - Đặt lại mật khẩu</h2>
                <p>Xin chào <b>{safeUsername}</b>,</p>
                <p>Chúng tôi nhận được yêu cầu đặt lại mật khẩu cho tài khoản của bạn. Vui lòng bấm vào nút bên dưới để tạo mật khẩu mới:</p>
                <div style='text-align: center; margin: 30px 0;'>
                    <a href='{resetLink}' style='background-color: #3182ce; color: white; padding: 12px 24px; text-decoration: none; border-radius: 6px; font-weight: bold; display: inline-block;'>Đặt Lại Mật Khẩu</a>
                </div>
                <p style='color: #718096; font-size: 13px;'>Liên kết có hiệu lực trong vòng 15 phút. Nếu bạn không yêu cầu thay đổi mật khẩu, vui lòng bỏ qua email này.</p>
            </div>",
            TextBody = $"Xin chào {username}, truy cập liên kết sau để đặt lại mật khẩu Khởi Nguồn Truyện (hiệu lực 15 phút): {resetLink}"
        };
        message.Body = bodyBuilder.ToMessageBody();

        using var client = new SmtpClient();
        try
        {
            await client.ConnectAsync(_emailSettings.SmtpHost, _emailSettings.SmtpPort, SecureSocketOptions.StartTls, ct);
            await client.AuthenticateAsync(_emailSettings.SenderEmail, _emailSettings.AppPassword, ct);
            await client.SendAsync(message, ct);
        }
        finally
        {
            if (client.IsConnected)
            {
                await client.DisconnectAsync(quit: true, CancellationToken.None);
            }
        }
    }
}
