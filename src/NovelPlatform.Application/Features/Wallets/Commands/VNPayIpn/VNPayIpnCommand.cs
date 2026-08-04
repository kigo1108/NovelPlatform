using MediatR;
using NovelPlatform.Domain.Common;
using System.Collections.Generic;

namespace NovelPlatform.Application.Features.Wallets.Commands.VNPayIpn
{
    public record VNPayIpnCommand(Dictionary<string, string> VNPayData) : IRequest<Result<string>>;
}
