using OrderService.Domain;

namespace OrderService.Application;

public interface IOrderService
{
    IEnumerable<Order> GetAll();
    Task<Order> CreateOrderAsync(Order order);
    Task<Order?> GetOrderAsync(Guid id);
}