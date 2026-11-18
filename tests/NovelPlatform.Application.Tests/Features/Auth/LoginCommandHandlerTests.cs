using FluentAssertions;
using Moq;
using NovelPlatform.Application.Features.Auth.Commands.Login;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Repositories;
using Xunit;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;

namespace NovelPlatform.Application.Tests.Features.Auth;

public class LoginCommandHandlerTests
{
    private readonly Mock<IUserRepo> _userRepoMock;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly Mock<IJwtProvider> _jwtProviderMock;
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        _userRepoMock = new Mock<IUserRepo>();
        _passwordHasherMock = new Mock<IPasswordHasher>();
        _jwtProviderMock = new Mock<IJwtProvider>();

        _handler = new LoginCommandHandler(_userRepoMock.Object, _passwordHasherMock.Object, _jwtProviderMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnError_WhenUserDoesNotExist()
    {
        var command = new LoginCommand("user_khong_ton_tai", "pass123");
        _userRepoMock.Setup(x => x.GetByUserNameAsync(command.Username, It.IsAny<CancellationToken>()))
                     .ReturnsAsync((User?)null);
        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be(ErrorCode.UsernameOrPasswordIncorrect);
    }

    [Fact]
    public async Task Handle_ShouldReturnError_WhenPasswordIsIncorrect()
    {
        var command = new LoginCommand("valid_user", "wrong_password");
        var mockUser = new User
        {
            Id = Guid.NewGuid(),
            Username = "valid_user",
            PasswordHash = "hashed_password",
            IsEmailVerified = false
        };
        _userRepoMock.Setup(x => x.GetByUserNameAsync(mockUser.Username, It.IsAny<CancellationToken>()))
                     .ReturnsAsync(mockUser);

        _passwordHasherMock.Setup(x => x.VerifyPassword(command.Password,mockUser.PasswordHash))
                           .Returns(false);
        var result = await _handler.Handle(command, CancellationToken.None);
        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be(ErrorCode.UsernameOrPasswordIncorrect);
    }

    [Fact]
    public async Task Handle_ShouldReturnToken_WhenCredentialsAreValid()
    {
        var command = new LoginCommand("valid_user", "correct_password");
        var mockUser = new User
        {
            Id = Guid.NewGuid(),
            Username = "valid_user",
            PasswordHash = "hashed_password",
            IsEmailVerified = true
        };
        _userRepoMock.Setup(x => x.GetByUserNameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                     .ReturnsAsync(mockUser);
        _passwordHasherMock.Setup(x => x.VerifyPassword(It.IsAny<string>(), It.IsAny<string>()))
                           .Returns(true);
        _userRepoMock.Setup(x => x.GetPermissionsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                     .ReturnsAsync(new List<string> { "perm1", "perm2" });
        _userRepoMock.Setup(x => x.GetRolesAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                     .ReturnsAsync(new List<string> { "role1", "role2" });
        _jwtProviderMock.Setup(x => x.Generate(mockUser, It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<string>>()))
                        .Returns("fake_jwt_token");
        _jwtProviderMock.Setup(x => x.GenerateRefreshToken())
                        .Returns("fake_refresh_token");
        var result = await _handler.Handle(command, CancellationToken.None);
        result.IsSuccess.Should().BeTrue();
        result.Data.Token.Should().Be("fake_jwt_token");
        result.Data.RefreshToken.Should().Be("fake_refresh_token");
    }
}
