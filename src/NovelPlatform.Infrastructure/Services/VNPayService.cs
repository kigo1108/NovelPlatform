using Microsoft.Extensions.Configuration;
using NovelPlatform.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace NovelPlatform.Infrastructure.Services
{
    public class VNPayService : IVNPayService
    {
        private readonly IConfiguration _configuration;

        public VNPayService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string CreatePaymentUrl(string ipAddress, decimal amount, string txnRef, string orderInfo)
        {
            var vnpayConfig = _configuration.GetSection("VNPay");
            var vnp_TmnCode = vnpayConfig["TmnCode"];
            var vnp_HashSecret = vnpayConfig["HashSecret"];
            var vnp_Url = vnpayConfig["BaseUrl"];
            var vnp_ReturnUrl = vnpayConfig["ReturnUrl"];

            // Lấy IP client
            var vnp_IpAddr = string.IsNullOrEmpty(ipAddress) ? "127.0.0.1" : ipAddress;

            var vnp_Params = new SortedList<string, string>(new VNPayCompare())
            {
                { "vnp_Version", vnpayConfig["Version"] },
                { "vnp_Command", vnpayConfig["Command"] },
                { "vnp_TmnCode", vnp_TmnCode },
                { "vnp_Amount", ((long)(amount * 100)).ToString() }, // VNPay yêu cầu nhân 100
                { "vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss") },
                { "vnp_CurrCode", vnpayConfig["CurrCode"] },
                { "vnp_IpAddr", vnp_IpAddr },
                { "vnp_Locale", vnpayConfig["Locale"] },
                { "vnp_OrderInfo", orderInfo },
                { "vnp_OrderType", "other" }, // Loại hàng hoá
                { "vnp_ReturnUrl", vnp_ReturnUrl },
                { "vnp_TxnRef", txnRef }
            };

            var data = new StringBuilder();
            foreach (var kv in vnp_Params)
            {
                if (!string.IsNullOrEmpty(kv.Value))
                {
                    data.Append(WebUtility.UrlEncode(kv.Key) + "=" + WebUtility.UrlEncode(kv.Value) + "&");
                }
            }
            var queryString = data.ToString().TrimEnd('&');

            var secureHash = HmacSHA512(vnp_HashSecret, queryString);
            var paymentUrl = vnp_Url + "?" + queryString + "&vnp_SecureHash=" + secureHash;

            return paymentUrl;
        }

        public bool ValidateSignature(string secureHash, Dictionary<string, string> vnpayData)
        {
            var vnp_HashSecret = _configuration["VNPay:HashSecret"];
            
            var sortedData = new SortedList<string, string>(new VNPayCompare());
            foreach (var kv in vnpayData)
            {
                if (!string.IsNullOrEmpty(kv.Value) && kv.Key != "vnp_SecureHash" && kv.Key != "vnp_SecureHashType")
                {
                    sortedData.Add(kv.Key, kv.Value);
                }
            }

            var hashData = new StringBuilder();
            foreach (var kv in sortedData)
            {
                hashData.Append(WebUtility.UrlEncode(kv.Key) + "=" + WebUtility.UrlEncode(kv.Value) + "&");
            }
            var hashString = hashData.ToString().TrimEnd('&');

            var myChecksum = HmacSHA512(vnp_HashSecret, hashString);
            return myChecksum.Equals(secureHash, StringComparison.InvariantCultureIgnoreCase);
        }

        private string HmacSHA512(string key, string inputData)
        {
            var hash = new StringBuilder();
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] inputBytes = Encoding.UTF8.GetBytes(inputData);
            using (var hmac = new HMACSHA512(keyBytes))
            {
                byte[] hashValue = hmac.ComputeHash(inputBytes);
                foreach (var theByte in hashValue)
                {
                    hash.Append(theByte.ToString("x2"));
                }
            }
            return hash.ToString();
        }
    }

    public class VNPayCompare : IComparer<string>
    {
        public int Compare(string x, string y)
        {
            if (x == y) return 0;
            if (x == null) return -1;
            if (y == null) return 1;
            var vnpCompare = string.Compare(x, y, StringComparison.Ordinal);
            if (vnpCompare != 0) return vnpCompare;
            return string.Compare(x, y, StringComparison.Ordinal);
        }
    }
}
