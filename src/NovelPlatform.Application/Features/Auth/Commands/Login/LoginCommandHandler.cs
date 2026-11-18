using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

using NovelPlatform.Application.DTOs.Auth;

namespace NovelPlatform.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResponse>>
{
    private readonly IUserRepo _userRepo;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtProvider _jwtProvider;
    public LoginCommandHandler(IUserRepo userRepo, IPasswordHasher passwordHasher, IJwtProvider jwtProvider)
    {
        _userRepo = userRepo;
        _passwordHasher = passwordHasher;
        _jwtProvider = jwtProvider;
    }
    public async Task<Result<AuthResponse>> Handle(LoginCommand cmd, CancellationToken ct)  
    {
        var user =await _userRepo.GetByUserNameAsync(cmd.Username,ct);
        if (user == null) return Result<AuthResponse>.Fail(new Error(ErrorCode.UsernameOrPasswordIncorrect, "Tên đăng nhập hoặc mật khẩu không đúng"));
        if ( !_passwordHasher.VerifyPassword(cmd.Password, user.PasswordHash))
        {
            return Result<AuthResponse>.Fail(new Error(ErrorCode.UsernameOrPasswordIncorrect, "Tên đăng nhập hoặc mật khẩu không đúng"));
        }
        if (!user.IsEmailVerified) return Result<AuthResponse>.Fail(new Error(ErrorCode.EmailNotVerified, "Tài khoản chưa được xác thực email. Vui lòng kiểm tra hòm thư của bạn"));
        var permissions = await _userRepo.GetPermissionsAsync(user.Id, ct);
        var roles = await _userRepo.GetRolesAsync(user.Id, ct);
        var jwt = _jwtProvider.Generate(user, permissions, roles);

        var refreshToken = _jwtProvider.GenerateRefreshToken();
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = System.DateTime.UtcNow.AddDays(7); // Hạn 7 ngày
        _userRepo.Update(user, ct); 
        await _userRepo.SaveChangesAsync(ct);

        return Result<AuthResponse>.Ok(new AuthResponse { Token = jwt, RefreshToken = refreshToken });
    }
}
