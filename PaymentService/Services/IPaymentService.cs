using PaymentService.Models;

namespace PaymentService.Services
{
    public interface IPaymentService
    {
        Task<Payment> InitiatePaymentAsync(InitiatePaymentRequest request);
        Task<Payment?> GetPaymentStatusAsync(int paymentId);
        Task<Payment?> ProcessRefundAsync(RefundRequest request);
        Task HandleOrderCreatedEventAsync(string orderEventJson);
    }
}