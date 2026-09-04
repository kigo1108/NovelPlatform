using MediatR;
using NovelPlatform.Application.DTOs.BookMark;
using NovelPlatform.Application.DTOs.Genres;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Repositories;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Genres.Queries.GetAllGenres
{
    public class GetAllGenresQueryHandler : IRequestHandler<GetAllGenresQuery, Result<List<GenreDto>>>
    {
        private readonly IGenreRepo _genreRepo;

        public GetAllGenresQueryHandler(IGenreRepo genreRepo)
        {
            _genreRepo = genreRepo;
        }

        public async Task<Result<List<GenreDto>>> Handle(GetAllGenresQuery request, CancellationToken cancellationToken)
        {
            var allGenres = await _genreRepo.GetAllAsync(cancellationToken);
            var dtoList = allGenres.Select(x => GenreDto.MapToDto(x)).ToList();
            return Result<List<GenreDto>>.Ok(dtoList);
        }
    }
}
