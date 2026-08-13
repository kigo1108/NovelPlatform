using MediatR;
using NovelPlatform.Application.DTOs.Chapters;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Chapters.Commands.UnlockChapter
{
    public class UnlockChapterCommandHandler : IRequestHandler<UnlockChapterCommand, Result<ChapterDto>>
    {
        private readonly IChapterRepo _chapterRepo;
        private readonly IWalletRepo _walletRepo;
        private readonly IWalletTransactionRepo _transactionRepo;
        private readonly IChapterPurchaseRepo _purchaseRepo;
        private readonly ICurrentUserContext _currentUserContext;

        public UnlockChapterCommandHandler(
            IChapterRepo chapterRepo,
            IWalletRepo walletRepo,
            IWalletTransactionRepo transactionRepo,
            IChapterPurchaseRepo purchaseRepo,
            ICurrentUserContext currentUserContext)
        {
            _chapterRepo = chapterRepo;
            _walletRepo = walletRepo;
            _transactionRepo = transactionRepo;
            _purchaseRepo = purchaseRepo;
            _currentUserContext = currentUserContext;
        }

        public async Task<Result<ChapterDto>> Handle(UnlockChapterCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserContext.UserId;
            if (userId == null || userId.Value == Guid.Empty)
            {
                return Result<ChapterDto>.Fail(new Error(ErrorCode.UnAuthorized, "Bạn chưa đăng nhập"));
            }
            var chapter = await _chapterRepo.GetByIdAsync(request.ChapterId, cancellationToken);
            if (chapter == null || chapter.Status != ChapterStatus.Published)
            {
                return Result<ChapterDto>.Fail(new Error(ErrorCode.chapterNotFound, "chương không tồn tại"));
            }
            if (chapter.Price <= 0)
            {
                return Result<ChapterDto>.Fail(new Error(ErrorCode.ChapterFree, "Chương này miễn phí"));
            }
            var existingPurchase = await _purchaseRepo.GetPurchaseAsync(userId.Value, request.ChapterId, cancellationToken);
            if (existingPurchase != null)
            {
                return Result<ChapterDto>.Fail(new Error(ErrorCode.ChapterAlreadyPurchased, "Bạn đã mua chương này rồi"));
            }

            var chapterPrice = chapter.Price;
            var userWallet = await _walletRepo.GetByUserIdAsync(userId.Value, cancellationToken);
            if (userWallet == null)
            {
                return Result<ChapterDto>.Fail(new Error(ErrorCode.WalletNotFound, "Ví tiền không tồn tại"));
            }
            if (userWallet.Balance < chapterPrice)
            {
                return Result<ChapterDto>.Fail(new Error(ErrorCode.InsufficientWalletBalance, "Số dư trong ví không đủ"));
            }
            userWallet.Balance -= chapterPrice;
            await _walletRepo.UpdateAsync(userWallet, cancellationToken);
            var transaction = new WalletTransaction
            {
                WalletId = userWallet.Id,
                Amount = chapterPrice,
                Type = "Debit",
                RefId = $"BUY_CH_{chapter.Id}"
            };
            await _transactionRepo.AddAsync(transaction, cancellationToken);
            var purchase = new ChapterPurchase
            {
                UserId = userId.Value,
                ChapterId = chapter.Id,
                Price = chapterPrice,
            };
            await _purchaseRepo.AddAsync(purchase, cancellationToken);
            await _walletRepo.SaveChangesAsync(cancellationToken);

            return Result<ChapterDto>.Ok(ChapterDto.MapToDto(chapter, ""));
        }
    }
}
