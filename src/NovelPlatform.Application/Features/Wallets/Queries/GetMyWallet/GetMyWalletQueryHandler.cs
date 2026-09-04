using MediatR;
using NovelPlatform.Application.DTOs.Authors;
using NovelPlatform.Application.DTOs.Wallets;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Wallets.Queries.GetMyWallet
{
    public class GetMyWalletQueryHandler : IRequestHandler<GetMyWalletQuery, Result<WalletDto>>
    {
        private readonly IWalletRepo _walletRepo;
        private readonly ICurrentUserContext _currentUserContext;
        public GetMyWalletQueryHandler(IWalletRepo walletRepo, ICurrentUserContext currentUserContext)
        {
            _walletRepo = walletRepo;
            _currentUserContext = currentUserContext;
        }

        public async Task<Result<WalletDto>> Handle(GetMyWalletQuery request, CancellationToken cancellationToken)
        {
            
            var userId = _currentUserContext.UserId;
            if (userId == null) return Result<WalletDto>.Fail(new Error(ErrorCode.UnAuthorized, "Bạn cần đăng nhập để thực hiện chức năng này."));
            var wallet = await _walletRepo.GetByUserIdAsync(userId.Value, cancellationToken);
            // chưa có ví thì tạo ví mới với số dư 0
            if (wallet == null)
            {
                wallet = new UserWallet
                {
                    UserId = userId.Value,
                    Balance = 0,
                };
                await _walletRepo.AddAsync(wallet, cancellationToken);
                await _walletRepo.SaveChangesAsync(cancellationToken);
            }
            return Result<WalletDto>.Ok(WalletDto.MapToDto(wallet));
        }
    }
}
