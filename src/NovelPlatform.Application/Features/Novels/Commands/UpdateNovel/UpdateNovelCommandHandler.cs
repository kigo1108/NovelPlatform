using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Novels.Commands.UpdateNovel
{
    public class UpdateNovelCommandHandler : IRequestHandler<UpdateNovelCommand, Result<NovelDto>>
    {
        private readonly INovelRepo _novelRepo;
        private readonly ICurrentUserContext _currentUser;
        private readonly IFileStorageRepo _fileStorageRepo;
        private readonly IAuthorRepo _authorRepo;

        public UpdateNovelCommandHandler(INovelRepo novelRepo, ICurrentUserContext currentUser,
            IFileStorageRepo fileStorageRepo, IAuthorRepo authorRepo)
        {
            _novelRepo = novelRepo;
            _currentUser = currentUser;
            _fileStorageRepo = fileStorageRepo;
            _authorRepo = authorRepo;
        }

        public async Task<Result<NovelDto>> Handle(UpdateNovelCommand request, CancellationToken ct)
        {
            var novel = await _novelRepo.GetByIdAsync(request.Id, ct);
            if (novel == null)
            {
                return Result<NovelDto>.Fail(new Error(ErrorCode.NotFound, "Không tìm thấy tiểu thuyết."));
            }

            var userId = _currentUser.UserId!.Value;
            if (userId != novel.UploaderId)
            {
                return Result<NovelDto>.Fail(new Error(ErrorCode.CantEditNovel, "Bạn không có quyền sửa truyện này"));
            }
            if (request.CoverFileId.HasValue && request.CoverFileId.Value != novel.CoverFileId)
            {
                var coverFileExists = await _fileStorageRepo.IsFileExistsAsync(request.CoverFileId.Value, ct);
                if (!coverFileExists) return Result<NovelDto>.Fail(new Error(ErrorCode.FileNotFound, "Tệp bìa không tồn tại"));
            }
            if (request.AuthorId.HasValue && request.AuthorId.Value != novel.AuthorId)
            {
                if (novel.Type == NovelType.Converted || novel.Type == NovelType.Translated)
                {
                    var existingAuthor = await _authorRepo.IsAuthorApprovedAsync(request.AuthorId.Value, ct);
                    if (!existingAuthor) return Result<NovelDto>.Fail(new Error(ErrorCode.AuthorNotFound, "Tác giả không tồn tại hoặc chưa được duyệt"));
                }
                else
                {
                    return Result<NovelDto>.Fail(new Error(ErrorCode.AuthorRequired, "Không thể thay đổi tác giả đối với tiểu thuyết gốc"));
                }
            }
                

            novel.Title = request.Title?? novel.Title;
            novel.Description = request.Description?? novel.Description;
            novel.AuthorId = request.AuthorId ?? novel.AuthorId;
            novel.CoverFileId = request.CoverFileId ?? novel.CoverFileId;
            novel.Status = request.Status;

            await _novelRepo.SaveChangesAsync(ct);
            var updatedNovel = await _novelRepo.GetNovelWithDetailsAsync(novel.Id, ct);

            return Result<NovelDto>.Ok(NovelDto.MapToDto(updatedNovel!));
        }
    }
}
