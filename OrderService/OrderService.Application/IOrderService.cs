using OrderService.Domain;

namespace OrderService.Application;

public interface IOrderService
{
    Task<Order> CreateOrderAsync(Order order);
    Task<Order?> GetOrderAsync(Guid id);
}