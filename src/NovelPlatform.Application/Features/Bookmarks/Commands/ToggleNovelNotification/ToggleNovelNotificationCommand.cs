using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Bookmarks.Commands.ToggleNovelNotification
{
    public record ToogleNovelNotificationCommand(Guid NovelId) : IRequest<Result>;
}
