using MediatR;
using NovelPlatform.Application.DTOs.Novels;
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
        private readonly IUserRepo _userRepo;
        private readonly INotificationService _notificationService;
        private readonly IGenreRepo _genreRepo;

        public CreateNovelCommandHandler(INovelRepo novelRepo, ICurrentUserContext currentUser,
            IAuthorRepo authorRepo, IFileStorageRepo fileStorageRepo,
            IUserRepo userRepo, INotificationService notificationService, IGenreRepo genreRepo)
        {
            _novelRepo = novelRepo;
            _currentUser = currentUser;
            _authorRepo = authorRepo;
            _fileStorageRepo = fileStorageRepo;
            _userRepo = userRepo;
            _notificationService = notificationService;
            _genreRepo = genreRepo;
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

            // TODO: Tạo Slug từ Title (Dùng SlugHelper.GenerateSlug)
            NewNovel.Slug = NovelPlatform.Application.Helpers.SlugHelper.GenerateSlug(NewNovel.Title);

            await _novelRepo.AddAsync(NewNovel, ct);
            await _novelRepo.SaveChangesAsync(ct);
            var savedNovel = await _novelRepo.GetNovelWithDetailsAsync(NewNovel.Id, ct);
            await _notificationService.SendNotificationToUserAsync(NewNovel.CreatedBy!.Value, "Đăng ký đăng truyện thành công", "Bạn đã đăng ký đăng truyện thành công. Vui lòng chờ xét duyệt.", NotificationType.Novel, ct);
            var adminIds = await _userRepo.GetUserIdsByPermissionAsync(Permissions.Novel.Approve, ct);
            await _notificationService.SendNotificationToUsersAsync(adminIds, "Có truyện mới đăng ký", $"Truyện {NewNovel.Title} vừa đăng ký. Vui lòng kiểm tra và xét duyệt.", NotificationType.Novel, ct);

            return Result<NovelDto>.Ok(NovelDto.MapToDto(savedNovel!));
        }
    }
}
