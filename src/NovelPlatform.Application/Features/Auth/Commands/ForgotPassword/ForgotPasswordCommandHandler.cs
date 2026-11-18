using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Auth.Commands.ForgotPassword;

public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, Result<bool>>
{
    private readonly IUserRepo _userRepo;
    private readonly IEmailService _emailService;
    private readonly ICacheService _cacheService;

    public ForgotPasswordCommandHandler(IUserRepo userRepo, IEmailService emailService, ICacheService cacheService)
    {
        _userRepo = userRepo;
        _emailService = emailService;
        _cacheService = cacheService;
    }

    public async Task<Result<bool>> Handle(ForgotPasswordCommand cmd, CancellationToken ct)
    {
        var cooldown = await _cacheService.GetAsync($"rate_limit:email:{cmd.Email}", ct);
        if (!string.IsNullOrEmpty(cooldown))
        {
            return Result<bool>.Fail(new Error(ErrorCode.InvalidInput, "Vui lòng đợi 60 giây trước khi yêu cầu tiếp theo."));
        }
        var user = await _userRepo.GetByEmailAsync(cmd.Email,ct);
        if (user is null || !user.IsEmailVerified)
        {
            await _cacheService.SetAsync($"rate_limit:email:{cmd.Email}", "forgot", TimeSpan.FromSeconds(60), ct);
            return Result<bool>.Ok(true);
        }
        var resetToken = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
        user.PasswordResetToken = resetToken;
        user.PasswordResetTokenExpiryTime = DateTime.UtcNow.AddMinutes(15);
        _userRepo.Update(user, ct);
        await _userRepo.SaveChangesAsync(ct);
        await _cacheService.SetAsync($"rate_limit:email:{cmd.Email}", "forgot", TimeSpan.FromSeconds(60), ct);
        await _emailService.SendPasswordResetAsync(user.Email, user.Username, resetToken, ct);
        
        return Result<bool>.Ok(true);
    }
}
