using MediatR;
using NovelPlatform.Application.DTOs.Authors;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Authors.Queries.GetAuthorById
{
    public class GetAuthorByIdQueryHandler : IRequestHandler<GetAuthorByIdQuery, Result<AuthorDto>>
    {
        private readonly IAuthorRepo _authorRepo;

        public GetAuthorByIdQueryHandler(IAuthorRepo authorRepo)
        {
            _authorRepo = authorRepo;
        }

        public async Task<Result<AuthorDto>> Handle(GetAuthorByIdQuery request, CancellationToken ct)
        {
            // TODO: Bạn viết logic ở đây
            // Gợi ý:
            // 1. GetByIdAsync
            // 2. Nếu null -> return NotFound
            // 3. Return Result<AuthorDto>.Ok(AuthorDto.MapToDto(author))
            throw new NotImplementedException();
        }
    }
}
