using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Auth.Commands.Login;

// TODO: Kế thừa IRequestHandler<LoginCommand, Result<string>>
public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<string>>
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
    public async Task<Result<string>> Handle(LoginCommand cmd, CancellationToken ct)  
    {
        var user =await _userRepo.GetByUserNameAsync(cmd.Username,ct);
        if (user == null) return Result<string>.Fail(new Error(ErrorCode.UsernameOrPasswordIncorrect, "Tên đăng nhập hoặc mật khẩu không đúng"));
        if ( !_passwordHasher.VerifyPassword(cmd.Password, user.PasswordHash))
        {
            return Result<string>.Fail(new Error(ErrorCode.UsernameOrPasswordIncorrect, "Tên đăng nhập hoặc mật khẩu không đúng"));
        }
        var permissions = await _userRepo.GetPermissionsAsync(user.Id, ct);
        var roles = await _userRepo.GetRolesAsync(user.Id, ct);
        var jwt = _jwtProvider.Generate(user, permissions, roles);
        return Result<string>.Ok(jwt);
    }
}
