using MediatR;
using NovelPlatform.Application.DTOs.Auth;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Auth.Commands.RefreshToken
{
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<AuthResponse>>
    {
        private readonly IUserRepo _userRepo;
        private readonly IJwtProvider _jwtProvider;

        public RefreshTokenCommandHandler(IUserRepo userRepo, IJwtProvider jwtProvider)
        {
            _userRepo = userRepo;
            _jwtProvider = jwtProvider;
        }

        public async Task<Result<AuthResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var principal = _jwtProvider.GetPrincipalFromExpiredToken(request.Token);
            if (principal == null) return Result<AuthResponse>.Fail(new Error(ErrorCode.InvalidRefreshToken, "Refresh Token không hợp lệ"));
            var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var userId))
            {
                return Result<AuthResponse>.Fail(new Error(ErrorCode.InvalidRefreshToken, "Refresh Token không hợp lệ"));
            }
            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null || user.RefreshToken != request.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                return Result<AuthResponse>.Fail(new Error(ErrorCode.InvalidRefreshToken, "Refresh Token không hợp lệ hoặc đã hết hạn"));
            }
            var permissions = await _userRepo.GetPermissionsAsync(user.Id, cancellationToken);
            var roles = await _userRepo.GetRolesAsync(user.Id, cancellationToken);
            var newAccessToken = _jwtProvider.Generate(user, permissions, roles);
            var newRefreshToken = _jwtProvider.GenerateRefreshToken();
            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            _userRepo.Update(user,cancellationToken);
            await _userRepo.SaveChangesAsync();
            return Result<AuthResponse>.Ok(new AuthResponse
            {
                Token = newAccessToken,
                RefreshToken = newRefreshToken
            });
        }
    }
}
