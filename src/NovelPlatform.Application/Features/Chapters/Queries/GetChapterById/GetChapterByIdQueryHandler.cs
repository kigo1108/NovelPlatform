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
            var userId = _currentUserContext.UserId;
            var chapter = await _chapterRepo.GetChapterForReadAsync(request.ChapterId,userId!.Value, cancellationToken);
            if (chapter == null) return Result<ChapterDto>.Fail(new Error(ErrorCode.chapterNotFound, "Không tìm thấy chapter"));
            return Result<ChapterDto>.Ok(ChapterDto.MapToDto(chapter));
        }
    }
}
