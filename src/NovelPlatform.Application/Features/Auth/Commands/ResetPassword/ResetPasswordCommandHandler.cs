using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Auth.Commands.ResetPassword;

public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, Result<bool>>
{
    private readonly IUserRepo _userRepo;
    private readonly IPasswordHasher _passwordHasher;

    public ResetPasswordCommandHandler(IUserRepo userRepo, IPasswordHasher passwordHasher)
    {
        _userRepo = userRepo;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<bool>> Handle(ResetPasswordCommand cmd, CancellationToken ct)
    {
        var user = await _userRepo.GetByPasswordResetTokenAsync(cmd.Email,cmd.Token, ct);
        if (user == null || user.PasswordResetTokenExpiryTime == null || user.PasswordResetTokenExpiryTime < DateTime.UtcNow)
        {
            return Result<bool>.Fail(new Error(ErrorCode.InvalidOrExpiredToken, "Mã đặt lại mật khẩu không hợp lệ hoặc đã hết hạn."));
        }
        var newHashedPassword = _passwordHasher.HashPassword(cmd.NewPassword);
        user.PasswordHash = newHashedPassword;
        user.PasswordResetToken = null;
        user.PasswordResetTokenExpiryTime = null;
        user.RefreshToken = null;
        _userRepo.Update(user, ct);
        await _userRepo.SaveChangesAsync(ct);
        return Result<bool>.Ok(true);
    }
}
