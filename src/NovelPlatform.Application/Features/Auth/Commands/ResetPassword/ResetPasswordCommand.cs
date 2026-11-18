using MediatR;
using NovelPlatform.Domain.Common;

namespace NovelPlatform.Application.Features.Auth.Commands.ResetPassword;

public record ResetPasswordCommand(string Email, string Token, string NewPassword, string ConfirmNewPassword) : IRequest<Result<bool>>;
