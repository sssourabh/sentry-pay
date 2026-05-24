using Microsoft.AspNetCore.Mvc;
using SentryPay.PaymentService.DTOs;
using SentryPay.PaymentService.Services.Interfaces;

namespace SentryPay.PaymentService.Controllers
{
    [ApiController]
    [Route("api/payments")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePayment(CreatePaymentRequest request)
        {
            var payment = await _paymentService.CreatePaymentAsync(request);

            return Ok(payment);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPayment(Guid id)
        {
            var payment = await _paymentService.GetPaymentByIdAsync(id);

            if (payment is null)
                return NotFound();

            return Ok(payment);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPayments()
        {
            var payments = await _paymentService.GetAllPaymentsAsync();

            return Ok(payments);
        }

        [HttpPost("{id}/process")]
        public async Task<IActionResult>ProcessPayment(Guid id, [FromHeader(Name = "Idempotency-Key")] string idempotencyKey)
        {
            var result = await _paymentService.ProcessPaymentAsync(id, idempotencyKey);

            return Ok(result);
        }
    }
}
