using MediatR;
using NovelPlatform.Application.DTOs.Wallets;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;
using System;
using System.Linq;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Wallets.Queries.GetWalletTransactions
{
    public class GetWalletTransactionsQueryHandler : IRequestHandler<GetWalletTransactionsQuery, Result<ResultPaging<WalletTransactionDto>>>
    {
        private readonly IWalletTransactionRepo _transactionRepo;
        private readonly IWalletRepo _walletRepo;
        private readonly ICurrentUserContext _currentUserContext;

        public GetWalletTransactionsQueryHandler(IWalletTransactionRepo transactionRepo, IWalletRepo walletRepo, ICurrentUserContext currentUserContext)
        {
            _transactionRepo = transactionRepo;
            _walletRepo = walletRepo;
            _currentUserContext = currentUserContext;
        }

        public async Task<Result<ResultPaging<WalletTransactionDto>>> Handle(GetWalletTransactionsQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUserContext.UserId;
            if (userId == null) return Result<ResultPaging<WalletTransactionDto>>.Fail(new Error(ErrorCode.UnAuthorized, "Bạn cần đăng nhập để thực hiện chức năng này."));
            var wallet = await _walletRepo.GetByUserIdAsync(userId.Value, cancellationToken);
            if (wallet == null) return Result<ResultPaging<WalletTransactionDto>>.Fail(new Error(ErrorCode.WalletNotFound, "Ví của bạn chưa được tạo."));
            var (items, total) = await _transactionRepo.GetPageAsync(wallet.Id, request.Page, request.PageSize, cancellationToken);
            var dtoList = items.Select(t => WalletTransactionDto.MapToDto(t)).ToList();
            var resultPaging = new ResultPaging<WalletTransactionDto>().SetResponsePaging(dtoList, total, request.PageSize);
            return Result<ResultPaging<WalletTransactionDto>>.Ok(resultPaging);
        }
    }
}
