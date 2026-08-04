using MediatR;
using NovelPlatform.Domain.Common;

namespace NovelPlatform.Application.Features.Wallets.Commands.TopUpWallet
{
    public record TopUpCommand(decimal Amount, string IpAddress) : IRequest<Result<string>>;
}
