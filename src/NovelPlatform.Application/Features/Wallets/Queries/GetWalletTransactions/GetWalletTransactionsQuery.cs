using MediatR;
using NovelPlatform.Application.DTOs.Wallets;
using NovelPlatform.Domain.Common;
using System.Collections.Generic;

namespace NovelPlatform.Application.Features.Wallets.Queries.GetWalletTransactions
{
    public record GetWalletTransactionsQuery(int Page = 1, int PageSize = 10) : IRequest<Result<ResultPaging<WalletTransactionDto>>>;
}
