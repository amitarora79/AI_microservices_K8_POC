using System.ComponentModel.DataAnnotations;

namespace PaymentService.Models
{
    public class InitiatePaymentRequest
    {
        [Required]
        public int OrderId { get; set; }
        [Required]
        public decimal Amount { get; set; }
    }

    public class RefundRequest
    {
        [Required]
        public int PaymentId { get; set; }
    }
}