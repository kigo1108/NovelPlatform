using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Genres.Commands.DeleteGenre
{
    public record DeleteGenreCommand(Guid Id) : IRequest<Result>;
}
