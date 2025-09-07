using Microsoft.EntityFrameworkCore;
using PaymentService.Data;
using PaymentService.Models;
using System.Text.Json;

namespace PaymentService.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly PaymentsDbContext _context;
        public PaymentService(PaymentsDbContext context)
        {
            _context = context;
        }

        public async Task<Payment> InitiatePaymentAsync(InitiatePaymentRequest request)
        {
            var payment = new Payment
            {
                OrderId = request.OrderId,
                Amount = request.Amount,
                Status = PaymentStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
            // Simulate payment processing
            payment.Status = PaymentStatus.Completed;
            await _context.SaveChangesAsync();
            return payment;
        }

        public async Task<Payment?> GetPaymentStatusAsync(int paymentId)
        {
            return await _context.Payments.FindAsync(paymentId);
        }

        public async Task<Payment?> ProcessRefundAsync(RefundRequest request)
        {
            var payment = await _context.Payments.FindAsync(request.PaymentId);
            if (payment == null || payment.Status != PaymentStatus.Completed) return null;
            payment.Status = PaymentStatus.Refunded;
            payment.RefundedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return payment;
        }

        public async Task HandleOrderCreatedEventAsync(string orderEventJson)
        {
            // Deserialize order event and auto-initiate payment (simulate amount)
            var order = JsonSerializer.Deserialize<OrderCreatedEvent>(orderEventJson);
            if (order != null)
            {
                var payment = new Payment
                {
                    OrderId = order.Id,
                    Amount = order.Amount,
                    Status = PaymentStatus.Completed,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Payments.Add(payment);
                await _context.SaveChangesAsync();
            }
        }
    }

    public class OrderCreatedEvent
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
    }
}