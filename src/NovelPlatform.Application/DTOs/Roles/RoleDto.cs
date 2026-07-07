using NovelPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NovelPlatform.Application.DTOs.Roles
{
    public record RoleDto(
        Guid Id,
        string Name,
        string? Description,
        int UserCount,
        int PermissionCount,
        List<string> Permissions
    )
    {
        public static RoleDto MapToDto(Role entity)
        {
            return new RoleDto(
                Id: entity.Id,
                Name: entity.Name,
                Description: entity.Description,
                UserCount: entity.UserRoles?.Count ?? 0,
                PermissionCount: entity.RolePermissions?.Count ?? 0,
                Permissions: entity.RolePermissions?.Select(rp => rp.PermissionKey).ToList() ?? new List<string>()
            );
        }
    }
}
