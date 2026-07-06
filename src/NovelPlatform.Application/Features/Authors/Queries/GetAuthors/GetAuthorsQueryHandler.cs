using MediatR;
using NovelPlatform.Application.DTOs.Authors;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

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
            // TODO: Bạn viết logic ở đây
            // Gợi ý:
            // 1. Xây dựng IQueryable với filter theo Status, SearchKeyword (tìm theo Name)
            // 2. Phân trang với PageNumber, PageSize
            // 3. Map sang AuthorDto
            // 4. Return Result<ResultPaging<AuthorDto>>.Ok(...)
            throw new NotImplementedException();
        }
    }
}
