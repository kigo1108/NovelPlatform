using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Interfaces;

public interface IEmailService
{
    Task SendEmailVerificationAsync(string toEmail, string username, string token, CancellationToken ct = default);
    Task SendPasswordResetAsync(string toEmail, string username, string token, CancellationToken ct = default);
}
