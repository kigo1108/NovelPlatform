using MediatR;
using NovelPlatform.Application.DTOs.Authors;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Authors.Queries.GetAuthorById
{
    public record GetAuthorByIdQuery(Guid Id) : IRequest<Result<AuthorDto>>;
}
