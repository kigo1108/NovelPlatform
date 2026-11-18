using MediatR;
using NovelPlatform.Domain.Common;

namespace NovelPlatform.Application.Features.Auth.Commands.VerifyEmail;

public record VerifyEmailCommand(string Email, string Token) : IRequest<Result<bool>>;
