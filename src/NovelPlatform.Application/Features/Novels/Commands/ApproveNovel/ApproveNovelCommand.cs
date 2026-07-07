using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using System;

using System.Text.Json.Serialization;

namespace NovelPlatform.Application.Features.Novels.Commands.ApproveNovel
{
    public record ApproveNovelCommand(
        [property: JsonIgnore] Guid Id,
        bool IsApproved
    ) : IRequest<Result<NovelDto>>;
}
