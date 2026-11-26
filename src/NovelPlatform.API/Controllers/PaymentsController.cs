using MediatR;
using Microsoft.AspNetCore.Mvc;
using NovelPlatform.Application.Features.Wallets.Commands.TopUpWallet;
using NovelPlatform.Application.Features.Wallets.Commands.VNPayIpn;
using Swashbuckle.AspNetCore.Annotations;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NovelPlatform.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Tags("5. Thanh toán (Payments)")]
    public class PaymentsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;

        public PaymentsController(IMediator mediator, IConfiguration configuration)
        {
            _mediator = mediator;
            _configuration = configuration;
        }

        public class TopUpRequest
        {
            public decimal Amount { get; set; }
        }
        private Dictionary<string, string> ExtractVNPayQueryParams()
        {
            return Request.Query.ToDictionary(k => k.Key, v => v.Value.ToString());
        }

        [HttpPost("vnpay/topup")]
        [SwaggerOperation(Summary = "Tạo link nạp tiền VNPay", Description = "Yêu cầu đăng nhập. Trả về một URL VNPay để redirect người dùng sang trang thanh toán.")]
        public async Task<IActionResult> TopUp([FromBody] TopUpRequest request)
        {
            // Lấy IP của người dùng để gửi cho VNPay
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
            
            var command = new TopUpCommand(request.Amount, ipAddress);
            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpGet("vnpay/ipn")]
        [SwaggerOperation(Summary = "VNPay IPN Webhook", Description = "API này dành cho Server VNPay gọi ngầm để cộng tiền (KHÔNG CẦN TOKEN).")]
        public async Task<IActionResult> VNPayIpn()
        {
            var vnpayData = ExtractVNPayQueryParams();

            var command = new VNPayIpnCommand(vnpayData);
            var result = await _mediator.Send(command);

            // Dù thành công hay thất bại (như sai chữ ký), ta vẫn phải báo trạng thái cho VNPay
            // Tuy nhiên, nếu là giao dịch lỗi, VNPay thường yêu cầu trả về mã lỗi cụ thể của họ.
            // Để đơn giản, ở đây ta cứ trả về status 200 kèm message để VNPay biết ta đã nhận được.
            if (!result.IsSuccess)
            {
                return Ok(new { RspCode = "99", Message = "Error processing IPN" });
            }

            return Ok(new { RspCode = "00", Message = "Confirm Success" });
        }
        
        [HttpGet("vnpay/return")]
        [SwaggerOperation(Summary = "VNPay Return URL", Description = "URL này dùng để chuyển hướng trình duyệt của User về sau khi thanh toán.")]
        public async Task<IActionResult> VNPayReturn()
        {

            var clientUrl = _configuration["BrevoSettings:ClientAppUrl"]?.TrimEnd('/') ?? "http://localhost:5173";

            var vnpayData = ExtractVNPayQueryParams();
            var result = await _mediator.Send(new VNPayIpnCommand(vnpayData));
            var responseCode = Request.Query["vnp_ResponseCode"].ToString();

            if (result.IsSuccess && responseCode == "00")
            {
                var amount = decimal.TryParse(Request.Query["vnp_Amount"], out var raw) ? raw / 100m : 0m;
                return Redirect($"{clientUrl}/wallet?payment=success&amount={amount}");
            }
            return Redirect($"{clientUrl}/wallet?payment=failed");
        }
    }
}
