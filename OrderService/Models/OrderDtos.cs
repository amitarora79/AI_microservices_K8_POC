using System.ComponentModel.DataAnnotations;

namespace OrderService.Models
{
    public class CreateOrderRequest
    {
        [Required]
        public string CustomerId { get; set; } = string.Empty;
        public string? Details { get; set; }
    }

    public class UpdateOrderStatusRequest
    {
        [Required]
        public int OrderId { get; set; }
        [Required]
        public OrderStatus Status { get; set; }
    }
}