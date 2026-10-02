using MediatR;
using NovelPlatform.Application.Helpers;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Genres.Commands.UpdateGenre
{
    public class UpdateGenreCommandHandler : IRequestHandler<UpdateGenreCommand, Result>
    {
        private readonly IGenreRepo _genreRepo;

        public UpdateGenreCommandHandler(IGenreRepo genreRepo)
        {
            _genreRepo = genreRepo;
        }

        public async Task<Result> Handle(UpdateGenreCommand request, CancellationToken cancellationToken)
        {
            var genre = await _genreRepo.GetByIdAsync(request.Id, cancellationToken);
            if (genre == null)
            {
                return Result.Fail(new Error(ErrorCode.NotFound, "Thể loại không tồn tại."));
            }
            if (request.Name !=null && genre.Name != request.Name)
            {
                genre.Name = request.Name;
                genre.Slug = SlugHelper.GenerateSlug(request.Name);
            } 
            genre.Description = request.Description;

            await _genreRepo.SaveChangesAsync(cancellationToken);
            return Result.Ok();
        }
    }
}
