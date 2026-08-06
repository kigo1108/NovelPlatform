using MediatR;
using NovelPlatform.Domain.Common;
using System;
using System.Collections.Generic;

namespace NovelPlatform.Application.Features.Novels.Commands.SyncNovelViews;

public record SyncNovelViewsCommand(Dictionary<Guid, int> ChapterViews) : IRequest<Result<bool>>;
