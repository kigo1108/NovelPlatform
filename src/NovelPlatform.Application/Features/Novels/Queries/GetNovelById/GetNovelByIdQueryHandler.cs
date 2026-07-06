using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Novels.Queries.GetNovelById
{
    public class GetNovelByIdQueryHandler : IRequestHandler<GetNovelByIdQuery, Result<NovelDto>>
    {
        private readonly INovelRepo _novelRepo;

        public GetNovelByIdQueryHandler(INovelRepo novelRepo)
        {
            _novelRepo = novelRepo;
        }

        public async Task<Result<NovelDto>> Handle(GetNovelByIdQuery request, CancellationToken ct)
        {
            var novel = await _novelRepo.GetNovelWithDetailsAsync(request.Id, ct);
            if (novel == null)
            {
                return Result<NovelDto>.Fail(new Error(ErrorCode.NotFound, "Không tìm thấy tiểu thuyết."));
            }

            return Result<NovelDto>.Ok(NovelDto.MapToDto(novel));
        }
    }
}
