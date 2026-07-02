using System.Collections.Generic;

namespace NovelPlatform.Application.Interfaces
{
    public interface ICurrentUserContext
    {
        string? UserId { get; }
        IEnumerable<string> Permissions { get; }
        bool HasPermission(string permissionKey);
    }
}
