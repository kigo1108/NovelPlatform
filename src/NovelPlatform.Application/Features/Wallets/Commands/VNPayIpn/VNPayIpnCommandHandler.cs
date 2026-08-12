using MediatR;
using NovelPlatform.Application.Interfaces;
using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Enums;
using NovelPlatform.Domain.Exceptions;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.Application.Features.Wallets.Commands.VNPayIpn
{
    public class VNPayIpnCommandHandler : IRequestHandler<VNPayIpnCommand, Result<string>>
    {
        private readonly IVNPayService _vnPayService;
        private readonly IWalletRepo _walletRepo;
        private readonly IWalletTransactionRepo _transactionRepo;
        private readonly INotificationService _notificationService;

        public VNPayIpnCommandHandler(
            IVNPayService vnPayService,
            IWalletRepo walletRepo,
            IWalletTransactionRepo transactionRepo,
            INotificationService notificationService = null)
        {
            _vnPayService = vnPayService;
            _walletRepo = walletRepo;
            _transactionRepo = transactionRepo;
            _notificationService = notificationService;
        }

        public async Task<Result<string>> Handle(VNPayIpnCommand request, CancellationToken cancellationToken)
        {
            var vnpayData = request.VNPayData;
            if (!vnpayData.TryGetValue("vnp_SecureHash", out var vnp_SecureHash))
            {
                return Result<string>.Fail(new Error(ErrorCode.InvalidPaymentSignature, "Thiếu chữ ký"));
            }
            var isValidSignature = _vnPayService.ValidateSignature(vnp_SecureHash, vnpayData);
            if (!isValidSignature)
            {
                return Result<string>.Fail(new Error(ErrorCode.InvalidPaymentSignature, "Chữ ký thanh toán không hợp lệ"));
            }
            var vnp_ResponseCode = vnpayData["vnp_ResponseCode"];
            var vnp_TxnRef = vnpayData["vnp_TxnRef"];
            var vnp_Amount = Convert.ToDecimal(vnpayData["vnp_Amount"]) / 100;
            var parts = vnp_TxnRef.Split('_');
            if (parts.Length <3 || parts[0] !="USER" || !Guid.TryParse(parts[1], out var userId))
            {
                return Result<string>.Fail(new Error(ErrorCode.InvalidInput, "Mã giao dịch không hợp lệ"));
            }
            var existingTxn = await _transactionRepo.GetByRefIdAsync(vnp_TxnRef, cancellationToken);
            if(existingTxn != null) 
            {
                return Result<string>.Ok("Giao dịch đã được xử lý trước đó");
            }
            if (vnp_ResponseCode == "00")
            {
                var wallet = await _walletRepo.GetByUserIdAsync(userId, cancellationToken);
                bool isNewWallet = false;
                if (wallet == null)
                {
                    wallet = new UserWallet 
                    { 
                        UserId = userId, 
                        Balance = 0
                    };
                    await _walletRepo.AddAsync(wallet, cancellationToken);
                    isNewWallet = true;
                }
                
                wallet.Balance += vnp_Amount;
                
                if (!isNewWallet)
                {
                    await _walletRepo.UpdateAsync(wallet, cancellationToken);
                }
                var transaction = new WalletTransaction
                {
                    WalletId = wallet.Id,
                    Amount = vnp_Amount,
                    Type = "Deposit",
                    RefId = vnp_TxnRef,
                };
                await _transactionRepo.AddAsync(transaction, cancellationToken);
                
                await _walletRepo.SaveChangesAsync(cancellationToken);
                // thông báo nạp tiền thành công cho user
                await _notificationService.SendNotificationToUserAsync(userId, "Nạp tiền thành công", $"Bạn vừa nạp thành công {vnp_Amount} VNĐ vào ví. Số dư hiện tại của bạn là :{wallet.Balance}", NotificationType.Finance,cancellationToken);
            }
            return Result<string>.Ok("IPN xử lý thành công");

        }
    }
}
