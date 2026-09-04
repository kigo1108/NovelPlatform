using NovelPlatform.Domain.Entities;
using System;

namespace NovelPlatform.Application.DTOs.Genres
{
    public record GenreDto
    (
        Guid Id,
        string Name,
        string Slug,
        string? Description
     )
    {
        public static GenreDto MapToDto(Genre entity)
        {
            return new GenreDto(
                Id: entity.Id,
                Name: entity.Name,
                Slug: entity.Slug,
                Description: entity.Description
                );
        }

    }
}
