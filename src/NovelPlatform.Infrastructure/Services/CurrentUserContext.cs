using Microsoft.AspNetCore.Http;
using NovelPlatform.Application.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace NovelPlatform.Infrastructure.Services
{
    public class CurrentUserContext : ICurrentUserContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserContext(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid? UserId
        {
            get
            {
                var value = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
                return Guid.TryParse(value, out var parsed) ? parsed : null;
            }
        }

        public IEnumerable<string> Permissions => _httpContextAccessor.HttpContext?.User?.Claims
            .Where(c => c.Type == "permission" || c.Type == "permissions")
            .Select(c => c.Value) ?? Enumerable.Empty<string>();

        public bool HasPermission(string permissionKey)
        {
            return Permissions.Contains(permissionKey);
        }
    }
}
