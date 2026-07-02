using NovelPlatform.Domain.Exceptions;

namespace NovelPlatform.Domain.Common;

public sealed record Error(
    ErrorCode Code,
    string Message
);
