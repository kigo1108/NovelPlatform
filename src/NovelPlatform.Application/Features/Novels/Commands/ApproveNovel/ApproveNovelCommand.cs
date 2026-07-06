using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Novels.Commands.ApproveNovel
{
    public record ApproveNovelCommand(
        Guid Id,
        bool IsApproved
    ) : IRequest<Result<NovelDto>>;
}
