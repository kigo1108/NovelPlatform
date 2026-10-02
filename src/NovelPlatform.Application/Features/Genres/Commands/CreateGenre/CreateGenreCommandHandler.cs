using MediatR;
using NovelPlatform.Application.DTOs.Genres;
using NovelPlatform.Application.Helpers;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Genres.Commands.CreateGenre
{
    public class CreateGenreCommandHandler : IRequestHandler<CreateGenreCommand, Result<GenreDto>>
    {
        private readonly IGenreRepo _genreRepo;

        public CreateGenreCommandHandler(IGenreRepo genreRepo)
        {
            _genreRepo = genreRepo;
        }

        public async Task<Result<GenreDto>> Handle(CreateGenreCommand request, CancellationToken cancellationToken)
        {
            var genre = new Genre
            {
                Name = request.Name,
                Description = request.Description
            };
            genre.Slug = SlugHelper.GenerateSlug(request.Name);
            await _genreRepo.AddAsync(genre);
            await _genreRepo.SaveChangesAsync(cancellationToken);

            return Result<GenreDto>.Ok(GenreDto.MapToDto(genre));
        }
    }
}
