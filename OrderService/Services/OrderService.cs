using Azure.Messaging.ServiceBus;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OrderService.Data;
using OrderService.Models;

namespace OrderService.Services
{
    public class OrderService : IOrderService
    {
        private readonly OrdersDbContext _context;
        private readonly ServiceBusClient _serviceBusClient;
        private readonly string _topicName;

        public OrderService(OrdersDbContext context, ServiceBusClient serviceBusClient, IConfiguration config)
        {
            _context = context;
            _serviceBusClient = serviceBusClient;
            _topicName = config["ServiceBus:OrderTopic"] ?? "orders";
        }

        public async Task<Order> CreateOrderAsync(CreateOrderRequest request)
        {
            var order = new Order
            {
                CustomerId = request.CustomerId,
                Details = request.Details,
                Status = OrderStatus.Created,
                CreatedAt = DateTime.UtcNow
            };
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            await PublishOrderCreatedEvent(order);
            return order;
        }

        public async Task<Order?> UpdateOrderStatusAsync(UpdateOrderStatusRequest request)
        {
            var order = await _context.Orders.FindAsync(request.OrderId);
            if (order == null) return null;
            order.Status = request.Status;
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<Order?> GetOrderByIdAsync(int orderId)
        {
            return await _context.Orders.FindAsync(orderId);
        }

        private async Task PublishOrderCreatedEvent(Order order)
        {
            var sender = _serviceBusClient.CreateSender(_topicName);
            var message = new ServiceBusMessage(System.Text.Json.JsonSerializer.Serialize(order));
            await sender.SendMessageAsync(message);
        }
    }
}