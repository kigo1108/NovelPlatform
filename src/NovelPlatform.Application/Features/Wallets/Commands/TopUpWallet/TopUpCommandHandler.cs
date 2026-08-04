using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NovelPlatform.Application.Features.Wallets.Commands.TopUpWallet
{
    public class TopUpCommandHandler : IRequestHandler<TopUpCommand, Result<string>>
    {
        private readonly IVNPayService _vnPayService;
        private readonly ICurrentUserContext _currentUserContext;

        public TopUpCommandHandler(IVNPayService vnPayService, ICurrentUserContext currentUserContext)
        {
            _vnPayService = vnPayService;
            _currentUserContext = currentUserContext;
        }

        public Task<Result<string>> Handle(TopUpCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserContext.UserId;
            var txnRef = $"USER_{userId}_{DateTime.UtcNow.Ticks}";
            var orderInfo = $"Nap {request.Amount:N0} VND vao tai khoan NovelPlatform";
            var paymentUrl = _vnPayService.CreatePaymentUrl(request.IpAddress, request.Amount, txnRef, orderInfo);

            return Task.FromResult(Result<string>.Ok(paymentUrl));
        }
    }
}
