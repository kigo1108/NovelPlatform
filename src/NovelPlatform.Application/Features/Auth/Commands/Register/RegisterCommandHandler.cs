using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<Guid>>
{
    private readonly IUserRepo _userRepo;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IEmailService _emailService;
    private readonly ICacheService _cacheService;

    public RegisterCommandHandler(IUserRepo userRepo, IPasswordHasher passwordHasher, IEmailService emailService, ICacheService cacheService)
    {
        _userRepo = userRepo;
        _passwordHasher = passwordHasher;
        _emailService = emailService;
        _cacheService = cacheService;
    }
    public async Task<Result<Guid>> Handle(RegisterCommand cmd, CancellationToken ct)
    {
        
        if( await _userRepo.IsUserNameExistsAsync(cmd.Username, ct))
        {
            return Result<Guid>.Fail(new Error(ErrorCode.UsernameExists, " tên đăng nhập đã được sử dụng"));
        }
        if (await _userRepo.IsEmailExistsAsync(cmd.Email, ct))
        {
            return Result<Guid>.Fail(new Error(ErrorCode.EmailExists, " email đã được sử dụng"));
        }
        var hashedPassword = _passwordHasher.HashPassword(cmd.Password);
        var verifyToken = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
        var user = new User
        {
            Username = cmd.Username,
            PasswordHash = hashedPassword,
            Email = cmd.Email,
            IsEmailVerified = false,
            EmailVerificationToken = verifyToken,
            EmailVerificationTokenExpiryTime = DateTime.UtcNow.AddMinutes(15)
        };
        user.Profile = new UserProfile
        {
            UserId = user.Id,
            DisplayName = cmd.Username
        };

        await _userRepo.AddAsync(user);
        await _userRepo.SaveChangesAsync(ct);
        await _cacheService.SetAsync($"rate_limit:email:{user.Email}", "sent", TimeSpan.FromSeconds(60), ct);
        await _emailService.SendEmailVerificationAsync(cmd.Email, cmd.Username, verifyToken, ct);
        return Result<Guid>.Ok(user.Id);
    }
}
