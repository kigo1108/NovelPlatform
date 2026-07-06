using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Novels.Commands.DeleteNovel
{
    public record DeleteNovelCommand(Guid Id) : IRequest<Result<bool>>;
}
