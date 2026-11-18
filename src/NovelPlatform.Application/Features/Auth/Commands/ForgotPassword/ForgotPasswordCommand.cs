using MediatR;
using NovelPlatform.Domain.Common;

namespace NovelPlatform.Application.Features.Auth.Commands.ForgotPassword;

public record ForgotPasswordCommand(string Email) : IRequest<Result<bool>>;
