using MediatR;
using NovelPlatform.Application.DTOs.Authors;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using System;

namespace NovelPlatform.Application.Features.Authors.Queries.GetAuthors
{
    public record GetAuthorsQuery(
        int PageNumber = 1,
        int PageSize = 10,
        AuthorStatus? Status = null,
        string? SearchKeyword = null
    ) : IRequest<Result<ResultPaging<AuthorDto>>>;
}
