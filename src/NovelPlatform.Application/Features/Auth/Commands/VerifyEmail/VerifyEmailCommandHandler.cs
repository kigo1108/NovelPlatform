using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Auth.Commands.VerifyEmail;

public class VerifyEmailCommandHandler : IRequestHandler<VerifyEmailCommand, Result<bool>>
{
    private readonly IUserRepo _userRepo;

    public VerifyEmailCommandHandler(IUserRepo userRepo)
    {
        _userRepo = userRepo;
    }

    public async Task<Result<bool>> Handle(VerifyEmailCommand cmd, CancellationToken ct)
    {
        var user = await _userRepo.GetByEmailVerificationTokenAsync(cmd.Email, cmd.Token, ct);
        if (user == null) return Result<bool>.Fail(new Error(ErrorCode.InvalidOrExpiredToken, "Mã xác thực không hợp lệ hoặc đã hết hạn"));
        if (user.IsEmailVerified) return Result<bool>.Fail(new Error(ErrorCode.EmailAlreadyVerified, "Email của bạn đã được xác thực trước đó"));
        if (user.EmailVerificationTokenExpiryTime == null || user.EmailVerificationTokenExpiryTime < DateTime.UtcNow)
        {
            return Result<bool>.Fail(new Error(ErrorCode.InvalidOrExpiredToken, "Mã xác thực không hợp lệ hoặc đã hết hạn"));
        }
        user.IsEmailVerified = true;
        user.EmailVerificationToken = null;
        user.EmailVerificationTokenExpiryTime = null;
        _userRepo.Update(user, ct);
        await _userRepo.SaveChangesAsync(ct);
        return Result<bool>.Ok(true);
    }
}
