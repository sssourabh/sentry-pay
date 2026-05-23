using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SentryPay.PaymentService.Data;
using SentryPay.PaymentService.DTOs;
using SentryPay.PaymentService.Entities;
using SentryPay.PaymentService.Services.Interfaces;

namespace SentryPay.PaymentService.Controllers
{
    [ApiController]
    [Route("api/payments")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(
            IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePayment(
            CreatePaymentRequest request)
        {
            var payment = await _paymentService
                .CreatePaymentAsync(request);

            return Ok(payment);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPayment(Guid id)
        {
            var payment = await _paymentService
                .GetPaymentByIdAsync(id);

            if (payment is null)
                return NotFound();

            return Ok(payment);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPayments()
        {
            var payments = await _paymentService
                .GetAllPaymentsAsync();

            return Ok(payments);
        }

        [HttpPost("{id}/process")]
        public async Task<IActionResult> ProcessPayment(Guid id)
        {
            await _paymentService.ProcessPaymentAsync(id);

            return Ok(new
            {
                Message = "Payment processed successfully"
            });
        }
    }
}
