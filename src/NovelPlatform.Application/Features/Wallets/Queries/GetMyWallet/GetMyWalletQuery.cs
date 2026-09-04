using MediatR;
using NovelPlatform.Application.DTOs.Wallets;
using NovelPlatform.Domain.Common;

namespace NovelPlatform.Application.Features.Wallets.Queries.GetMyWallet
{
    public record GetMyWalletQuery() : IRequest<Result<WalletDto>>;
}
