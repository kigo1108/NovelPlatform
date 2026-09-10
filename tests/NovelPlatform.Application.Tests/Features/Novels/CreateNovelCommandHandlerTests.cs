using FluentAssertions;
using Moq;
using NovelPlatform.Application.Features.Novels.Commands.CreateNovel;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using Xunit;

namespace NovelPlatform.Application.Tests.Features.Novels;

public class CreateNovelCommandHandlerTests
{
    private readonly Mock<INovelRepo> _novelRepoMock;
    private readonly Mock<ICurrentUserContext> _currentUserMock;
    private readonly Mock<IAuthorRepo> _authorRepoMock;
    private readonly Mock<IFileStorageRepo> _fileStorageRepoMock;
    private readonly Mock<IUserRepo> _userRepoMock;
    private readonly Mock<INotificationService> _notificationServiceMock;
    private readonly Mock<IGenreRepo> _genreRepoMock;
    private readonly CreateNovelCommandHandler _handler;

    public CreateNovelCommandHandlerTests()
    {
        _novelRepoMock = new Mock<INovelRepo>();
        _currentUserMock = new Mock<ICurrentUserContext>();
        _authorRepoMock = new Mock<IAuthorRepo>();
        _fileStorageRepoMock = new Mock<IFileStorageRepo>();
        _userRepoMock = new Mock<IUserRepo>();
        _notificationServiceMock = new Mock<INotificationService>();
        _genreRepoMock = new Mock<IGenreRepo>();
        _handler = new CreateNovelCommandHandler(
        _novelRepoMock.Object, _currentUserMock.Object, _authorRepoMock.Object,
        _fileStorageRepoMock.Object, _userRepoMock.Object,
        _notificationServiceMock.Object, _genreRepoMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnError_WhenCoverFileNotFound()
    {
        var authorId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var coverFileId = Guid.NewGuid();
        var genreId = Guid.NewGuid();
        var categoryIds = new List<Guid> { genreId };
        var command = new CreateNovelCommand("truyện test", "mô tả test",authorId,NovelType.Converted, coverFileId, categoryIds);

        _fileStorageRepoMock.Setup(x => x.IsFileExistsAsync(coverFileId, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var result = await _handler.Handle(command, CancellationToken.None);
        // TODO: Kiểm tra kết quả (Assert) trả về lỗi FileNotFound
        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be(ErrorCode.FileNotFound);
    }

    [Fact]
    public async Task Handle_ShouldReturnError_WhenGenreNotFound()
    {
        // TODO: Viết logic giả lập (Arrange) số lượng Genre trong DB trả về ít hơn số lượng GenreIds truyền lên
        var authorId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var coverFileId = Guid.NewGuid();
        var categoryIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };
        var command = new CreateNovelCommand("truyện test", "mô tả test", authorId, NovelType.Converted, coverFileId, categoryIds);

        _fileStorageRepoMock.Setup(x => x.IsFileExistsAsync(coverFileId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _genreRepoMock.Setup(x => x.CountByIdAsync(It.IsAny<List<Guid>>())).ReturnsAsync(0);
        // TODO: Gọi handler (Act)
        var result = await _handler.Handle(command, CancellationToken.None);
        // TODO: Kiểm tra kết quả (Assert) trả về lỗi GenreNotFound
        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be(ErrorCode.GenreNotFound);
    }

    [Fact]
    public async Task Handle_ShouldReturnError_WhenUserNotApprovedAsAuthor_ForOriginalNovel()
    {
        // TODO: Viết logic giả lập (Arrange) NovelType không phải là Converted/Translated, nhưng User chưa được duyệt làm tác giả
        var authorId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var coverFileId = Guid.NewGuid();
        var categoryIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };
        var command = new CreateNovelCommand("truyện test", "mô tả test", authorId, NovelType.Converted, coverFileId, categoryIds);

        _fileStorageRepoMock.Setup(x => x.IsFileExistsAsync(coverFileId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _genreRepoMock.Setup(x => x.CountByIdAsync(It.IsAny<List<Guid>>())).ReturnsAsync(categoryIds.Count);
        _authorRepoMock.Setup(x => x.IsAuthorApprovedAsync(authorId, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        // TODO: Gọi handler (Act)
        var result = await _handler.Handle(command, CancellationToken.None);
        // TODO: Kiểm tra kết quả (Assert) trả về lỗi UserNotApprovedAsAuthor
        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be(ErrorCode.AuthorNotFound);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenNovelIsCreatedSuccessfully()
    {
        // TODO (Nâng cao): Viết logic giả lập (Arrange) tất cả điều kiện đều đúng cho 1 truyện Original
        var authorId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var coverFileId = Guid.NewGuid();
        var categoryIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };
        var command = new CreateNovelCommand("truyện test", "mô tả test", authorId, NovelType.Converted, coverFileId, categoryIds);

        _fileStorageRepoMock.Setup(x => x.IsFileExistsAsync(coverFileId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _genreRepoMock.Setup(x => x.CountByIdAsync(It.IsAny<List<Guid>>())).ReturnsAsync(categoryIds.Count);
        _authorRepoMock.Setup(x => x.IsAuthorApprovedAsync(authorId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _currentUserMock.Setup(x => x.UserId).Returns(userId);
        var NewNovel = new Novel
        {
            Title = command.Title,
            Description = command.Description,
            Type = command.NovelType,
            AuthorId = authorId,
            UploaderId = userId,
            CoverFileId = command.CoverFileId,
            NovelGenres = categoryIds.Select(genreId => new NovelGenre
            {
                GenreId = genreId
            }).ToList(),
            CreatedBy = userId
        };
        _novelRepoMock.Setup(x => x.AddAsync(It.IsAny<Novel>(), It.IsAny<CancellationToken>()))
        .Callback<Novel, CancellationToken>((novel, ct) =>
        {
            novel.CreatedBy = userId;
        })
        .Returns(Task.CompletedTask);
        _novelRepoMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _novelRepoMock.Setup(x => x.GetNovelWithDetailsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(new Novel { Id = Guid.NewGuid(), Title = "Test", CreatedBy = userId });
        _notificationServiceMock.Setup(x => x.SendNotificationToUserAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<NotificationType>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _userRepoMock.Setup(x => x.GetByUserNameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(new User { Id = userId, Username = "testuser" });
        _notificationServiceMock.Setup(x => x.SendNotificationToUserAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<NotificationType>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        // TODO: Gọi handler (Act)
        var result = await _handler.Handle(command, CancellationToken.None);
        if (!result.IsSuccess)
        {
            throw new Exception($"Test failed vi loi: {result.Error?.Code} - {result.Error?.Message}");
        }
        result.IsSuccess.Should().BeTrue();
        result.Error.Should().BeNull();
        // TODO: Kiểm tra kết quả (Assert) trả về thành công và kiểm tra hàm AddAsync của NovelRepo đã được gọi 1 lần (dùng Verify)
    }
}
