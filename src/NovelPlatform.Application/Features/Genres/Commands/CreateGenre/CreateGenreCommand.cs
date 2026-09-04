using MediatR;
using NovelPlatform.Application.DTOs.Genres;
using NovelPlatform.Domain.Common;

namespace NovelPlatform.Application.Features.Genres.Commands.CreateGenre
{
    public record CreateGenreCommand(
        string Name,
        string Slug,
        string? Description
    ) : IRequest<Result<GenreDto>>;
}
