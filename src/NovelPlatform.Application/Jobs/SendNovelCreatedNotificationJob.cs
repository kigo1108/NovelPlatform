using MediatR;
using NovelPlatform.Application.Features.Novels.Commands.SendNovelCreatedNotification;
using System;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Jobs
{
    public interface ISendNovelCreatedNotificationJob
    {
        Task ExecuteAsync(Guid novelId);
    }

    public class SendNovelCreatedNotificationJob(IMediator mediator) : ISendNovelCreatedNotificationJob
    {
        public async Task ExecuteAsync(Guid novelId)
        {
            // Hangfire kích hoạt Job ngầm và chuyển giao nghiệp vụ về cho MediatR CommandHandler xử lý
            await mediator.Send(new SendNovelCreatedNotificationCommand(novelId));
        }
    }
}
