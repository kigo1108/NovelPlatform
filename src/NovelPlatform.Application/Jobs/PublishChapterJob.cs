using MediatR;
using System;
using System.Threading.Tasks;
using NovelPlatform.Application.Features.Chapters.Commands.PublishChapter;

namespace NovelPlatform.Application.Jobs
{
    public interface IPublishChapterJob
    {
        Task ExecuteAsync(Guid chapterId);
    }

    public class PublishChapterJob : IPublishChapterJob
    {
        private readonly IMediator _mediator;

        public PublishChapterJob(IMediator mediator)
        {
            _mediator = mediator;
        }
        
        public async Task ExecuteAsync(Guid chapterId)
        {
            // Tới giờ G, Hangfire tự động ném việc này lại cho Hàm thực thi (PublishChapterCommand) để nó làm
            await _mediator.Send(new PublishChapterCommand(chapterId, IsSystemCall: true));
        }
    }
}
