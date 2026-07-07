using NovelPlatform.Domain.Entities;
using System;

namespace NovelPlatform.Application.DTOs.Roles
{
    public record PermissionDto(
        Guid Id,
        string Key,
        string Label,
        string ResourceGroup,
        string? Description
    )
    {
        public static PermissionDto MapToDto(Permission entity)
        {
            return new PermissionDto(
                Id: entity.Id,
                Key: entity.Key,
                Label: entity.Label,
                ResourceGroup: entity.ResourceGroup,
                Description: entity.Description
            );
        }
    }
}
