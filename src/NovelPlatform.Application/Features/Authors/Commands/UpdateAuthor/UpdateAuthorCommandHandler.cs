using MediatR;
using NovelPlatform.Application.DTOs.Authors;
using NovelPlatform.Application.Helpers;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Constants;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Authors.Commands.UpdateAuthor
{
    public class UpdateAuthorCommandHandler : IRequestHandler<UpdateAuthorCommand, Result<AuthorDto>>
    {
        private readonly IAuthorRepo _authorRepo;
        private readonly ICurrentUserContext _currentUser;
        private readonly IFileStorageRepo _fileStorageRepo;

        public UpdateAuthorCommandHandler(IAuthorRepo authorRepo, ICurrentUserContext currentUser,
            IFileStorageRepo fileStorageRepo)
        {
            _authorRepo = authorRepo;
            _currentUser = currentUser;
            _fileStorageRepo = fileStorageRepo;
        }

        public async Task<Result<AuthorDto>> Handle(UpdateAuthorCommand request, CancellationToken ct)
        {
            var author = await _authorRepo.GetByIdAsync(request.Id, ct);
            if (author == null) return Result<AuthorDto>.Fail(new Error(ErrorCode.AuthorNotFound, "Không tìm thấy tác giả."));
            var currentUserId = _currentUser.UserId;
            if (author.CreatedBy != currentUserId && !_currentUser.HasPermission(Permissions.Author.Edit))
            {
                return Result<AuthorDto>.Fail(new Error(ErrorCode.CantEditAuthor, "Bạn không có quyền sửa tác giả này."));
            }
            if (request.AvatarFileId.HasValue && request.AvatarFileId != author.AvatarFileId)
            {
                var existsFile = await _fileStorageRepo.IsFileExistsAsync(request.AvatarFileId.Value, ct);
                if (!existsFile)
                {
                    return Result<AuthorDto>.Fail(new Error(ErrorCode.FileNotFound, "File Avatar không tồn tại."));
                }
            }
            if (request.Name != null && request.Name != author.Name)
            {
                author.Name = request.Name;
                author.Slug = SlugHelper.GenerateSlug(request.Name);
            }
            author.Description = request.Description ?? author.Description;
            author.AvatarFileId = request.AvatarFileId ?? author.AvatarFileId;
            await _authorRepo.SaveChangesAsync(ct);
            return Result<AuthorDto>.Ok(AuthorDto.MapToDto(author));
        }
    }
}
