using MediatR;
using NovelPlatform.Application.DTOs.Authors;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.Application.Features.Authors.Queries.GetAuthors
{
    public class GetAuthorsQueryHandler : IRequestHandler<GetAuthorsQuery, Result<ResultPaging<AuthorDto>>>
    {
        private readonly IAuthorRepo _authorRepo;

        public GetAuthorsQueryHandler(IAuthorRepo authorRepo)
        {
            _authorRepo = authorRepo;
        }

        public async Task<Result<ResultPaging<AuthorDto>>> Handle(GetAuthorsQuery request, CancellationToken ct)
        {
            var (items, totalCount) = await _authorRepo.GetAuthorsPagingAsync(
                request.PageNumber,
                request.PageSize,
                request.SearchKeyword,
                request.Status,
                ct);
            var dtoList = items.Select(a => AuthorDto.MapToDto(a)).ToList();
            var pagingResult = new ResultPaging<AuthorDto>().SetResponsePaging(dtoList, totalCount,request.PageSize);
            return Result<ResultPaging<AuthorDto>>.Ok(pagingResult);
        }
    }
}
