using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Application.Interfaces;

public interface IJwtProvider
{
    string Generate(User user, IEnumerable<string> permissions, IEnumerable<string> roles);
    string GenerateRefreshToken();
    System.Security.Claims.ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}
