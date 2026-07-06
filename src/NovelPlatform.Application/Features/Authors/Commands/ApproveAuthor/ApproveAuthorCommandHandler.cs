using MediatR;
using NovelPlatform.Application.DTOs.Authors;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Authors.Commands.ApproveAuthor
{
    public class ApproveAuthorCommandHandler : IRequestHandler<ApproveAuthorCommand, Result<AuthorDto>>
    {
        private readonly IAuthorRepo _authorRepo;

        public ApproveAuthorCommandHandler(IAuthorRepo authorRepo)
        {
            _authorRepo = authorRepo;
        }

        public async Task<Result<AuthorDto>> Handle(ApproveAuthorCommand request, CancellationToken ct)
        {
            var author = await _authorRepo.GetByIdAsync(request.Id, ct);
            if (author == null) return Result<AuthorDto>.Fail(new Error(ErrorCode.AuthorNotFound, "Không tìm thấy tác giả."));
            author.Status = request.Status;
            await _authorRepo.SaveChangesAsync(ct);
            return Result<AuthorDto>.Ok(AuthorDto.MapToDto(author));
        }
    }
}
