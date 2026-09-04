using MediatR;
using NovelPlatform.Domain.Common;
using System;
using System.Text.Json.Serialization;

namespace NovelPlatform.Application.Features.Genres.Commands.UpdateGenre
{
    public class UpdateGenreCommand : IRequest<Result>
    {
        [JsonIgnore]
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
