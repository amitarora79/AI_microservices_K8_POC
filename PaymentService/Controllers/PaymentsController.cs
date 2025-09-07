using Microsoft.AspNetCore.Mvc;
using PaymentService.Models;
using PaymentService.Services;

namespace PaymentService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost]
        public async Task<IActionResult> InitiatePayment(InitiatePaymentRequest request)
        {
            var payment = await _paymentService.InitiatePaymentAsync(request);
            return Ok(payment);
        }

        [HttpGet("{paymentId}")]
        public async Task<IActionResult> GetPaymentStatus(int paymentId)
        {
            var payment = await _paymentService.GetPaymentStatusAsync(paymentId);
            if (payment == null) return NotFound();
            return Ok(payment);
        }

        [HttpPost("refund")]
        public async Task<IActionResult> ProcessRefund(RefundRequest request)
        {
            var payment = await _paymentService.ProcessRefundAsync(request);
            if (payment == null) return BadRequest("Refund not possible.");
            return Ok(payment);
        }
    }
}