using System.Threading.Tasks;
using MediatR;
using NovelPlatform.Application.Features.Novels.Commands.SyncNovelViews;
using NovelPlatform.Infrastructure.Services;

namespace NovelPlatform.Infrastructure.BackgroundJobs;

public class ViewSyncJob
{
    private readonly IRedisViewSyncService _redisViewSyncService;
    private readonly IMediator _mediator;
    public ViewSyncJob(IRedisViewSyncService redisViewSyncService, IMediator mediator)
    {
        _redisViewSyncService = redisViewSyncService;
        _mediator = mediator;
    }
    public async Task ExecuteAsync()
    {

        var views = await _redisViewSyncService.GetAndResetViewsAsync();
        if (views.Any())
        {
            var command = new SyncNovelViewsCommand(views);
            await _mediator.Send(command);
        }

    }
}
