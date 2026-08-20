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
    public RegisterCommandHandler(IUserRepo userRepo, IPasswordHasher passwordHasher)
    {
        _userRepo = userRepo;
        _passwordHasher = passwordHasher;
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

        var user = new User
        {
            Username = cmd.Username,
            PasswordHash = hashedPassword,
            Email = cmd.Email,
        };
        await _userRepo.AddAsync(user);
        await _userRepo.SaveChangesAsync(ct);
        return Result<Guid>.Ok(user.Id);
    }
}
