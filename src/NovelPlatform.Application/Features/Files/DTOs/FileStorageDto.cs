using System;
using NovelPlatform.Domain.Entities;

namespace NovelPlatform.Application.Features.Files.DTOs
{
    public class FileStorageDto
    {
        public Guid Id { get; set; }
        public string OriginalFileName { get; set; } = string.Empty;
        public string? FilePath { get; set; }
        public string Extension { get; set; } = string.Empty;
        public long FileSize { get; set; }
        
        public static FileStorageDto MapToDto(FileStorage fileStorage) => new()
        {
            Id = fileStorage.Id,
            OriginalFileName = fileStorage.OriginalFileName,
            FilePath = fileStorage.FilePath,
            Extension = fileStorage.Extension,
            FileSize = fileStorage.FileSize
        };
    }
}
