using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Domain.Common;

namespace NovelPlatform.Application.Features.Novels.Queries.GetNovelBySlug
{
    public record GetNovelBySlugQuery(string Slug) : IRequest<Result<NovelDto>>;
}
