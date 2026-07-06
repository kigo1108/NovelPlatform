using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Novels.Queries.GetNovelById
{
    public record GetNovelByIdQuery(Guid Id) : IRequest<Result<NovelDto>>;
}
