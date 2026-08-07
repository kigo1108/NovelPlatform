using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.Application.Features.ReadingHistories.Commands.SaveReadingHistory
{
    public class SaveReadingHistoryCommandHandler : IRequestHandler<SaveReadingHistoryCommand, Result<bool>>
    {
        // TODO: Inject IReadingHistoryRepo, ICurrentUserContext, IUnitOfWork
        private readonly IReadingHistoryRepo _readingHistoryRepo;

        public SaveReadingHistoryCommandHandler(IReadingHistoryRepo readingHistoryRepo)
        {
            _readingHistoryRepo = readingHistoryRepo;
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
                readingHistory.LastChapterId = request.ChapterId;
                readingHistory.NovelId  = request.NovelId;
                readingHistory.UpdatedDate = DateTime.UtcNow;
                _readingHistoryRepo.Update(readingHistory);
            }
            await _readingHistoryRepo.SaveChangesAsync(cancellationToken);
            return Result<bool>.Ok(true);
        }
    }
}
