using MediatR;
using NovelPlatform.Application.DTOs.Chapters;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.Application.Features.Chapters.Queries.GetChapterById
{
    public class GetChapterByIdQueryHandler : IRequestHandler<GetChapterByIdQuery, Result<ChapterDto>>
    {
        private readonly IChapterRepo _chapterRepo;
        private readonly ICurrentUserContext _currentUserContext;

        public GetChapterByIdQueryHandler(IChapterRepo chapterRepo, ICurrentUserContext currentUserContext)
        {
            _chapterRepo = chapterRepo;
            _currentUserContext = currentUserContext;
        }

        public async Task<Result<ChapterDto>> Handle(GetChapterByIdQuery request, CancellationToken cancellationToken)
        {
            //lấy thông tin chương
            var userId = _currentUserContext.UserId;
            var chapter = await _chapterRepo.GetChapterForReadAsync(request.ChapterId, userId, cancellationToken);
            if (chapter == null) return Result<ChapterDto>.Fail(new Error(ErrorCode.ChapterNotFound, "Không tìm thấy chapter"));
            var dto = ChapterDto.MapToDto(chapter);
            bool isAuthor = userId.HasValue && chapter.CreatedBy == userId.Value;
            dto.IsPurchased = isAuthor || chapter.Price == 0;
            //lấy thông tin chương trước và chương sau
            var nav = await _chapterRepo.GetChapterNavigationAsync(chapter.NovelId, chapter.ChapterNumber, cancellationToken);
            dto.PreviousChapterId = nav.PreviousId;
            dto.NextChapterId = nav.NextId;
            return Result<ChapterDto>.Ok(dto);
        }
    }
}
