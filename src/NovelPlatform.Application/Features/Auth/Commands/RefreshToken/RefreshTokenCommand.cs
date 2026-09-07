using MediatR;
using NovelPlatform.Application.DTOs.Auth;
using NovelPlatform.Domain.Common;

namespace NovelPlatform.Application.Features.Auth.Commands.RefreshToken
{
    public record RefreshTokenCommand(string Token, string RefreshToken) : IRequest<Result<AuthResponse>>;
}
