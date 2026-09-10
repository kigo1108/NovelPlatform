using FluentAssertions;
using Moq;
using NovelPlatform.Application.Features.Chapters.Commands.UnlockChapter;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System.Net.WebSockets;
using Xunit;

namespace NovelPlatform.Application.Tests.Features.Chapters;

public class UnlockChapterCommandHandlerTests
{
    private readonly Mock<IChapterRepo> _chapterRepoMock;
    private readonly Mock<IWalletRepo> _walletRepoMock;
    private readonly Mock<IWalletTransactionRepo> _transactionRepoMock;
    private readonly Mock<IChapterPurchaseRepo> _purchaseRepoMock;
    private readonly Mock<ICurrentUserContext> _currentUserContextMock;
    private readonly UnlockChapterCommandHandler _handler;

    public UnlockChapterCommandHandlerTests()
    {
        _chapterRepoMock = new Mock<IChapterRepo>();
        _walletRepoMock = new Mock<IWalletRepo>();
        _transactionRepoMock = new Mock<IWalletTransactionRepo>();
        _purchaseRepoMock = new Mock<IChapterPurchaseRepo>();
        _currentUserContextMock = new Mock<ICurrentUserContext>();

        _handler = new UnlockChapterCommandHandler(
            _chapterRepoMock.Object,
            _walletRepoMock.Object,
            _transactionRepoMock.Object,
            _purchaseRepoMock.Object,
            _currentUserContextMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnError_WhenChapterNotFound()
    {
        var command = new UnlockChapterCommand(It.IsAny<Guid>(), It.IsAny<Guid>());
        _currentUserContextMock.Setup(x => x.UserId).Returns(Guid.NewGuid());
        _chapterRepoMock.Setup(x => x.GetByIdAsync(command.ChapterId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Chapter?)null);

        var result = await _handler.Handle(command, CancellationToken.None);
        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be(ErrorCode.ChapterNotFound);
    }

    [Fact]
    public async Task Handle_ShouldReturnError_WhenInsufficientWalletBalance()
    {

        var userId = Guid.NewGuid();
        var chapterId = Guid.NewGuid();
        var novelId = Guid.NewGuid();
        var command = new UnlockChapterCommand(novelId, chapterId);
        
        var wallet = new UserWallet { UserId = userId, Balance = 5 };
        var chapter = new Chapter { Id = chapterId, NovelId = novelId, Price = 10, Status = ChapterStatus.Published };
        _currentUserContextMock.Setup(x => x.UserId).Returns(userId);
        _chapterRepoMock.Setup(x => x.GetByIdAsync(command.ChapterId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(chapter);
        _purchaseRepoMock.Setup(x => x.GetPurchaseAsync(userId, command.ChapterId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ChapterPurchase?)null);
        _walletRepoMock.Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(wallet); 

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be(ErrorCode.InsufficientWalletBalance);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenBalanceIsSufficient()
    {
        var userId = Guid.NewGuid();
        var chapterId = Guid.NewGuid();
        var novelId = Guid.NewGuid();
        var command = new UnlockChapterCommand(novelId, chapterId);

        var wallet = new UserWallet { UserId = userId, Balance = 10 };
        var chapter = new Chapter { Id = chapterId, NovelId = novelId, Price = 5, Status = ChapterStatus.Published };
        _currentUserContextMock.Setup(x => x.UserId).Returns(userId);
        _chapterRepoMock.Setup(x => x.GetByIdAsync(command.ChapterId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(chapter);
        _purchaseRepoMock.Setup(x => x.GetPurchaseAsync(userId, command.ChapterId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ChapterPurchase?)null);
        _walletRepoMock.Setup(x => x.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(wallet);
        _walletRepoMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _transactionRepoMock.Setup(x => x.AddAsync(It.IsAny<WalletTransaction>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _purchaseRepoMock.Setup(x => x.AddAsync(It.IsAny<ChapterPurchase>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        var result = await _handler.Handle(command, CancellationToken.None);
        if (!result.IsSuccess)
        {
            throw new Exception($"Test failed vi loi: {result.Error?.Code} - {result.Error?.Message}");
        }
        result.IsSuccess.Should().BeTrue();
        result.Error.Should().BeNull();
    }
}
