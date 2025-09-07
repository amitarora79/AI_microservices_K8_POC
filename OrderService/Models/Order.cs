using System.ComponentModel.DataAnnotations;

namespace OrderService.Models
{
    public enum OrderStatus
    {
        Created,
        Processing,
        Completed,
        Cancelled
    }

    public class Order
    {
        public int Id { get; set; }
        [Required]
        public string CustomerId { get; set; } = string.Empty;
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [Required]
        public OrderStatus Status { get; set; } = OrderStatus.Created;
        public string? Details { get; set; }
    }
}