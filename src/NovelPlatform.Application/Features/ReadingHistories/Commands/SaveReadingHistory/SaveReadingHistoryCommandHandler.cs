using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;
using System.Data;
using System.Threading.Channels;

namespace NovelPlatform.Application.Features.ReadingHistories.Commands.SaveReadingHistory
{
    public class SaveReadingHistoryCommandHandler : IRequestHandler<SaveReadingHistoryCommand, Result<bool>>
    {
        // TODO: Inject IReadingHistoryRepo, ICurrentUserContext, IUnitOfWork
        private readonly IReadingHistoryRepo _readingHistoryRepo;
        private readonly IChapterRepo _chapterRepo;

        public SaveReadingHistoryCommandHandler(IReadingHistoryRepo readingHistoryRepo, IChapterRepo chapterRepo)
        {
            _readingHistoryRepo = readingHistoryRepo;
            _chapterRepo = chapterRepo;
        }
        public async Task<Result<bool>> Handle(SaveReadingHistoryCommand request, CancellationToken cancellationToken)
        {
            // TODO: Viết logic lưu lịch sử đọc tại đây
            var readingHistory = await _readingHistoryRepo.GetByUserAndNovelAsync(request.UserId, request.NovelId, cancellationToken);
            if (readingHistory == null)
            {
                readingHistory = new ReadingHistory
                {
                    UserId = request.UserId,
                    NovelId = request.NovelId,
                    LastChapterId = request.ChapterId,
                };
                await _readingHistoryRepo.AddAsync(readingHistory, cancellationToken);
            }
            else
            {
                var currentChapterNumber = readingHistory.LastChapter?.ChapterNumber;
                if (request.chapterNumber > currentChapterNumber)
                {
                    readingHistory.LastChapterId = request.ChapterId;
                }
                readingHistory.UpdatedDate = DateTime.UtcNow;
                _readingHistoryRepo.Update(readingHistory);
            }
            await _readingHistoryRepo.SaveChangesAsync(cancellationToken);
            return Result<bool>.Ok(true);
        }
    }
}
