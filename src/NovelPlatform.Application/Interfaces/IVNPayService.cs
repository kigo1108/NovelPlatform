using System.Collections.Generic;

namespace NovelPlatform.Application.Interfaces
{
    public interface IVNPayService
    {
        string CreatePaymentUrl(string ipAddress, decimal amount, string txnRef, string orderInfo);
        bool ValidateSignature(string secureHash, Dictionary<string, string> vnpayData);
    }
}
