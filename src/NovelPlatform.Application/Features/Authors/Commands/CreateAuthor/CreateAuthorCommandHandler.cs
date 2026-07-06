using MediatR;
using NovelPlatform.Application.DTOs.Authors;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Authors.Commands.CreateAuthor
{
    public class CreateAuthorCommandHandler : IRequestHandler<CreateAuthorCommand, Result<AuthorDto>>
    {
        private readonly IAuthorRepo _authorRepo;
        private readonly ICurrentUserContext _currentUser;
        private readonly IFileStorageRepo _fileStorageRepo;

        public CreateAuthorCommandHandler(IAuthorRepo authorRepo, ICurrentUserContext currentUser,
            IFileStorageRepo fileStorageRepo)
        {
            _authorRepo = authorRepo;
            _currentUser = currentUser;
            _fileStorageRepo = fileStorageRepo;
        }

        public async Task<Result<AuthorDto>> Handle(CreateAuthorCommand request, CancellationToken ct)
        {
            if (request.AvatarFileId.HasValue)
            {
                var existsFile = await _fileStorageRepo.IsFileExistsAsync(request.AvatarFileId.Value, ct);
                if (!existsFile)
                {
                    return Result<AuthorDto>.Fail(new Error(ErrorCode.FileNotFound, "File Avatar không tồn tại."));
                }
            }
            var newAuthor = new Author
            {
                Name = request.Name,
                Description = request.Description,
                AvatarFileId = request.AvatarFileId,
                Status = AuthorStatus.Pending,
            };
            await _authorRepo.AddAsync(newAuthor, ct);
            await _authorRepo.SaveChangesAsync();
            return Result<AuthorDto>.Ok(AuthorDto.MapToDto(newAuthor));
        }
    }
}
