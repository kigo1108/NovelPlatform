using System;
using MediatR;
using NovelPlatform.Domain.Common;

namespace NovelPlatform.Application.Features.Files.Commands.DeleteFile
{
    public record DeleteFileCommand(Guid FileId, Guid? UserId) : IRequest<Result<Unit>>;
}
