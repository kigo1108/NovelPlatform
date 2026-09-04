using MediatR;
using NovelPlatform.Application.DTOs.Genres;
using NovelPlatform.Domain.Common;
using System.Collections.Generic;

namespace NovelPlatform.Application.Features.Genres.Queries.GetAllGenres
{
    public record GetAllGenresQuery() : IRequest<Result<List<GenreDto>>>;
}
