using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.Data;
using MyApp.DTOs;
using MyApp.Models;
using Stripe;
using Stripe.Checkout;

namespace MyApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;

        public PaymentController(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
            StripeConfiguration.ApiKey = _config["Stripe:SecretKey"];
        }

        [HttpPost("create-payment-intent")]
        public async Task<IActionResult> CreatePaymentIntent([FromBody] PaymentRequest request)
        {
            try
            {
                if (!decimal.TryParse(request.PackagePrice, out decimal priceDecimal))
                    return BadRequest(new { error = "Invalid package price" });

                // Stripe expects amount in smallest currency unit (fils)
                long amount = (long)(priceDecimal * 100);

                if (amount <= 0)
                    return BadRequest(new { error = "Amount must be greater than zero" });

                var options = new PaymentIntentCreateOptions
                {
                    Amount = amount,
                    Currency = "aed",
                    PaymentMethodTypes = new List<string> { "card" },
                };

                var service = new PaymentIntentService();
                var paymentIntent = await service.CreateAsync(options);

                return Ok(new { clientSecret = paymentIntent.ClientSecret, id = paymentIntent.Id });
            }
            catch (StripeException stripeEx)
            {
                return BadRequest(new { error = stripeEx.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }


        [HttpPost("record-payment")]
        public async Task<IActionResult> RecordPayment([FromBody] PaymentRequest request)
        {
            var payment = new Payment
            {
                UserId = request.UserId,
                PackageTitle = request.PackageTitle ?? string.Empty,
                PackagePrice = request.PackagePrice ?? string.Empty,
                PackageWeight = request.PackageWeight ?? string.Empty,
                PaymentIntentId = request.PaymentIntentId ?? string.Empty,
                PaymentStatus = request.PaymentStatus ?? string.Empty
            };

            _db.Payments.Add(payment);
            await _db.SaveChangesAsync();

            return Ok(payment);
        }

        [HttpGet("history/{userId}")]
        public async Task<IActionResult> GetPaymentHistory(int userId)
        {
            var payments = await _db.Payments
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return Ok(payments);
        }
    }
}
