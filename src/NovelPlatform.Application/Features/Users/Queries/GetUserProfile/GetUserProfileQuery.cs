using System;
using MediatR;
using NovelPlatform.Application.Features.Users.DTOs;
using NovelPlatform.Domain.Common;
namespace NovelPlatform.Application.Features.Users.Queries.GetUserProfile
{
    public record GetUserProfileQuery(Guid UserId) : IRequest<Result<UserProfileDto>>;
}
