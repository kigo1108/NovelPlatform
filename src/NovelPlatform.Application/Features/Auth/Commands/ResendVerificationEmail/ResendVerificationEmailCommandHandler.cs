using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Auth.Commands.ResendVerificationEmail;

public class ResendVerificationEmailCommandHandler : IRequestHandler<ResendVerificationEmailCommand, Result<bool>>
{
    private readonly IUserRepo _userRepo;
    private readonly IEmailService _emailService;
    private readonly ICacheService _cacheService;

    public ResendVerificationEmailCommandHandler(IUserRepo userRepo, IEmailService emailService, ICacheService cacheService)
    {
        _userRepo = userRepo;
        _emailService = emailService;
        _cacheService = cacheService;
    }

    public async Task<Result<bool>> Handle(ResendVerificationEmailCommand cmd, CancellationToken ct)
    {
        var cooldown = await _cacheService.GetAsync($"rate_limit:email:{cmd.Email}", ct);
        if (!string.IsNullOrWhiteSpace(cooldown))
        {
            return Result<bool>.Fail(new Error(ErrorCode.InvalidInput, "Vui lòng đợi 60 giây trước khi yêu cầu gửi lại email."));
        }
        var user = await _userRepo.GetByEmailAsync(cmd.Email, ct);
        if (user == null) return Result<bool>.Ok(true);
        if (user.IsEmailVerified) return Result<bool>.Fail(new Error(ErrorCode.EmailAlreadyVerified, "Email của bạn đã được xác thực trước đó"));
        var verifyToken = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
        user.EmailVerificationToken = verifyToken;
        user.EmailVerificationTokenExpiryTime = DateTime.UtcNow.AddMinutes(15);
        _userRepo.Update(user, ct);
        await _userRepo.SaveChangesAsync(ct);
        await _cacheService.SetAsync($"rate_limit:email:{user.Email}", "sent", TimeSpan.FromSeconds(60), ct);
        await _emailService.SendEmailVerificationAsync(user.Email, user.Username, verifyToken, ct);
        return Result<bool>.Ok(true);
    }
}
