using OrderService.Models;

namespace OrderService.Services
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(CreateOrderRequest request);
        Task<Order?> UpdateOrderStatusAsync(UpdateOrderStatusRequest request);
        Task<Order?> GetOrderByIdAsync(int orderId);
    }
}