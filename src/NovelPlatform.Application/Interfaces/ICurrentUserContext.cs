namespace NovelPlatform.Application.Interfaces
{
    public interface ICurrentUserContext
    {
        Guid? UserId { get; }
        IEnumerable<string> Permissions { get; }
        bool HasPermission(string permissionKey);
    }
}
