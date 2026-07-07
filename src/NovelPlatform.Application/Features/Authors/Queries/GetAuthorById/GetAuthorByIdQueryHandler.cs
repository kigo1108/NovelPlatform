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
            var author = await _authorRepo.GetByIdAsync(request.Id, ct);
            if (author == null)
                return Result<AuthorDto>.Fail(new Error(ErrorCode.AuthorNotFound, "Tác giả không tồn tại hoặc chưa được duyệt"));
            return Result<AuthorDto>.Ok(AuthorDto.MapToDto(author));
        }
    }
}
