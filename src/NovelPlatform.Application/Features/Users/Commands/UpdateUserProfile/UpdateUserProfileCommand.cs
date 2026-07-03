using System;
using MediatR;
using NovelPlatform.Domain.Common;

using NovelPlatform.Application.Features.Users.DTOs;

namespace NovelPlatform.Application.Features.Users.Commands.UpdateUserProfile
{
    public record UpdateUserProfileCommand(Guid UserId, string? DisplayName, string? AvatarUrl, string? Bio) : IRequest<Result<UserProfileDto>>;
}
