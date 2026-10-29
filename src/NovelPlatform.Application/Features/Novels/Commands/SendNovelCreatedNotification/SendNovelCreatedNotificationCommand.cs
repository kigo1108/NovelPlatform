using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Novels.Commands.SendNovelCreatedNotification
{
    public record SendNovelCreatedNotificationCommand(Guid NovelId) : IRequest<Result>;
}
