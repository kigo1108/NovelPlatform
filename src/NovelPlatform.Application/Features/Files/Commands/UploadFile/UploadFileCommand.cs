using System;
using System.IO;
using MediatR;
using NovelPlatform.Domain.Common;
using NovelPlatform.Application.Features.Files.DTOs;
using NovelPlatform.Domain.Enums;

namespace NovelPlatform.Application.Features.Files.Commands.UploadFile
{
    // Gợi ý kiến trúc: Để tầng Application không bị phụ thuộc vào IFormFile của ASP.NET Core, 
    // chúng ta sử dụng Stream và FileName.
    public record UploadFileCommand(
        Stream FileStream, 
        string FileName, 
        string ContentType, 
        long Length,
        FileCategory Category,
        Guid? UploadedById
    ) : IRequest<Result<FileStorageDto>>;
}
