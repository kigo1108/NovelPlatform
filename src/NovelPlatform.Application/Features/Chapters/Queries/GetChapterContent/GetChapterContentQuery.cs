using MediatR;
using NovelPlatform.Domain.Common;
using System;

namespace NovelPlatform.Application.Features.Chapters.Queries.GetChapterContent
{
    public record GetChapterContentQuery(Guid ChapterId) : IRequest<Result<string>>;
}
