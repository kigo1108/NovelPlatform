using MediatR;
using Microsoft.Extensions.Logging;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Application.Features.Novels.Commands.SyncNovelViews;

public class SyncNovelViewsCommandHandler : IRequestHandler<SyncNovelViewsCommand, Result<bool>>
{
    // TODO: Khai báo và Inject các interface cần thiết (VD: INovelRepository, IUnitOfWork...)
    private readonly IChapterRepo _chapterRepo;
    private readonly INovelRepo _novelRepo;
    private readonly ILogger<SyncNovelViewsCommandHandler> _logger;

    public SyncNovelViewsCommandHandler(IChapterRepo chapterRepo, INovelRepo novelRepo, ILogger<SyncNovelViewsCommandHandler> logger)
    {
        _chapterRepo = chapterRepo;
        _novelRepo = novelRepo;
        _logger = logger;
    }

    public async Task<Result<bool>> Handle(SyncNovelViewsCommand request, CancellationToken cancellationToken)
    {
        var chapterIds = request.ChapterViews.Keys.ToList();
        if (!chapterIds.Any())
        {
            return Result<bool>.Fail(new Error(ErrorCode.ChapterNotFound, "Không có chapter nào để update"));
        }

        // Tự động build cây Expression (c.Id == id1 OR c.Id == id2 ...) để tránh N+1 và tránh bug Contains của Pomelo
        var chapterPredicate = BuildContainsExpression<Chapter, Guid>(c => c.Id, chapterIds);
        var chaptersEnum = await _chapterRepo.FindAsync(chapterPredicate, cancellationToken);
        var chapters = chaptersEnum.ToList();

        if (!chapters.Any())
        {
            return Result<bool>.Fail(new Error(ErrorCode.ChapterNotFound, "Không tìm thấy chapter hợp lệ nào"));
        }

        var foundIds = chapters.Select(c => c.Id).ToHashSet();
        var invalidIds = chapterIds.Except(foundIds).ToList();
        if (invalidIds.Any())
        {
            _logger.LogWarning($"SyncNovelViews: Không tìm thấy các chapterId: {string.Join(", ", invalidIds)}");
        }
        Dictionary<Guid, int> novelViewIncrements = new Dictionary<Guid, int>();
        foreach (var chapter in chapters)
        {
            if (request.ChapterViews.TryGetValue(chapter.Id, out var viewIncrement) && viewIncrement > 0)
            {
                chapter.Views += viewIncrement;
                var currentNovelViews = novelViewIncrements.GetValueOrDefault(chapter.NovelId, 0);
                novelViewIncrements[chapter.NovelId] = currentNovelViews + viewIncrement;
            }
        }
        var novelIds = novelViewIncrements.Keys.ToList();
        if (!novelIds.Any())
        {
            return Result<bool>.Fail(new Error(ErrorCode.NovelNotFound, "Không có novel nào để update"));
        }

        var novelPredicate = BuildContainsExpression<Novel, Guid>(n => n.Id, novelIds);
        var novelsEnum = await _novelRepo.FindAsync(novelPredicate, cancellationToken);
        var novels = novelsEnum.ToList();
        
        if (!novels.Any())
        {
            return Result<bool>.Fail(new Error(ErrorCode.NovelNotFound, "Không tìm thấy novel hợp lệ nào"));
        }
        var foundNovel = novels.Select(c => c.Id).ToHashSet();
        var invalidNovels = novelIds.Except(foundNovel).ToList();
        if (invalidNovels.Any())
        {
            _logger.LogWarning($"SyncNovelViews: Không tìm thấy các novelId: {string.Join(", ", invalidNovels)}");
        }

        foreach (var novel in novels)
        {
            if (novelViewIncrements.TryGetValue(novel.Id, out var viewIncrement) && viewIncrement > 0)
            {
                novel.TotalViews += viewIncrement;
            }
        }
        await _novelRepo.SaveChangesAsync(cancellationToken);
        return Result<bool>.Ok(true);
    }

    private System.Linq.Expressions.Expression<Func<T, bool>> BuildContainsExpression<T, TProperty>(
        System.Linq.Expressions.Expression<Func<T, TProperty>> propertySelector,
        IEnumerable<TProperty> values)
    {
        var parameter = propertySelector.Parameters.Single();
        var equals = values.Select(value => (System.Linq.Expressions.Expression)System.Linq.Expressions.Expression.Equal(
            propertySelector.Body,
            System.Linq.Expressions.Expression.Constant(value, typeof(TProperty))));
        var body = equals.Aggregate((accumulate, equal) => System.Linq.Expressions.Expression.OrElse(accumulate, equal));
        return System.Linq.Expressions.Expression.Lambda<Func<T, bool>>(body, parameter);
    }
}
