using MediatR;
using NovelPlatform.Application.DTOs.Novels;
using NovelPlatform.Application.Helpers;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Constants;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Novels.Commands.CreateNovel
{
    public class CreateNovelCommandHandler : IRequestHandler<CreateNovelCommand, Result<NovelDto>>
    {
        private readonly INovelRepo _novelRepo;
        private readonly ICurrentUserContext _currentUser;
        private readonly IAuthorRepo _authorRepo;
        private readonly IFileStorageRepo _fileStorageRepo;
        private readonly IGenreRepo _genreRepo;
        private readonly IJobSchedulerService _jobSchedulerService;

        public CreateNovelCommandHandler(INovelRepo novelRepo, ICurrentUserContext currentUser,
            IAuthorRepo authorRepo, IFileStorageRepo fileStorageRepo, IGenreRepo genreRepo, IJobSchedulerService jobSchedulerService)
        {
            _novelRepo = novelRepo;
            _currentUser = currentUser;
            _authorRepo = authorRepo;
            _fileStorageRepo = fileStorageRepo;
            _genreRepo = genreRepo;
            _jobSchedulerService = jobSchedulerService;
        }

        public async Task<Result<NovelDto>> Handle(CreateNovelCommand request, CancellationToken ct)
        {
            if (request.CoverFileId.HasValue)
            {
                var coverFileExists = await _fileStorageRepo.IsFileExistsAsync(request.CoverFileId.Value, ct);
                if (!coverFileExists) return Result<NovelDto>.Fail(new Error(ErrorCode.FileNotFound, "Tệp bìa không tồn tại"));
            }
            var uniqueListGenreIds = request.GenreIds.Distinct().ToList();
            int existingCount = await _genreRepo.CountByIdAsync(uniqueListGenreIds);
            if (uniqueListGenreIds.Count != existingCount) return Result<NovelDto>.Fail(new Error(ErrorCode.GenreNotFound, "Có Id thể loại không tồn tại trong hệ thống vui lòng kiểm tra lại danh sách id"));
            var NewNovel = new Novel();

            if (request.NovelType == NovelType.Converted || request.NovelType == NovelType.Translated)
            {
                if (!request.AuthorID.HasValue) return Result<NovelDto>.Fail(new Error(ErrorCode.AuthorRequired, "Tác giả không được để trống đối với Converted hoặc Translated"));
                var existingAuthor = await _authorRepo.IsAuthorApprovedAsync(request.AuthorID.Value, ct);
                if (!existingAuthor) return Result<NovelDto>.Fail(new Error(ErrorCode.AuthorNotFound, "Tác giả không tồn tại hoặc chưa được duyệt"));

                NewNovel = new Novel
                {
                    Title = request.Title,
                    Description = request.Description,
                    Type = request.NovelType,
                    AuthorId = request.AuthorID.Value,
                    UploaderId = _currentUser.UserId!.Value,
                    CoverFileId = request.CoverFileId,
                    NovelGenres = uniqueListGenreIds.Select(genreId => new NovelGenre
                    {
                        GenreId = genreId
                    }).ToList()
                };
            }
            else
            {
                var userId = _currentUser.UserId!.Value;
                var IsAuthorApproved = await _authorRepo.IsAuthorApprovedAsync(userId, ct);
                if (!IsAuthorApproved) return Result<NovelDto>.Fail(new Error(ErrorCode.UserNotApprovedAsAuthor, "Người dùng chưa được duyệt làm tác giả"));
                NewNovel = new Novel
                {
                    Title = request.Title,
                    Description = request.Description,
                    Type = request.NovelType,
                    AuthorId = userId,
                    UploaderId = userId,
                    CoverFileId = request.CoverFileId,
                    NovelGenres = uniqueListGenreIds.Select(genreId => new NovelGenre
                    {
                        GenreId = genreId
                    }).ToList()
                };
            }

            NewNovel.Slug = SlugHelper.GenerateSlug(NewNovel.Title);

            await _novelRepo.AddAsync(NewNovel, ct);
            await _novelRepo.SaveChangesAsync(ct);
            var savedNovel = await _novelRepo.GetNovelWithDetailsAsync(NewNovel.Id, ct);
            _jobSchedulerService.EnqueueSendNovelCreatedNotificationJob(NewNovel.Id);

            return Result<NovelDto>.Ok(NovelDto.MapToDto(savedNovel!));
        }
    }
}
