using MediatR;
using NovelPlatform.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace NovelPlatform.Application.Features.Bookmarks.Commands.ToggleNovelNotification
{
    public record ToogleNovelNotificationCommand(Guid NovelId) : IRequest<Result>;
}
