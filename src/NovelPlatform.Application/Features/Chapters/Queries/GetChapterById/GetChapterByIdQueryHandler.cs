using MediatR;
using NovelPlatform.Application.DTOs.Chapters;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Chapters.Queries.GetChapterById
{
    public class GetChapterByIdQueryHandler : IRequestHandler<GetChapterByIdQuery, Result<ChapterDto>>
    {
        private readonly IChapterRepo _chapterRepo;

        public GetChapterByIdQueryHandler(IChapterRepo chapterRepo)
        {
            _chapterRepo = chapterRepo;
        }

        public async Task<Result<ChapterDto>> Handle(GetChapterByIdQuery request, CancellationToken cancellationToken)
        {
            var chapter = await _chapterRepo.GetByIdAsync(request.ChapterId, cancellationToken);
            if (chapter == null) return Result<ChapterDto>.Fail(new Error(ErrorCode.chapterNotFound, "Không tìm thấy chapter"));
            return Result<ChapterDto>.Ok(ChapterDto.MapToDto(chapter));
        }
    }
}
