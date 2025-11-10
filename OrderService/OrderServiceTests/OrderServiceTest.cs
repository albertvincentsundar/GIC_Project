using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using OrderService.API.Messaging;
using OrderService.Domain;
using OrderService.Infrastructure;
using Xunit;
using static OrderService.API.Messaging.EventClass;
using static System.Net.WebRequestMethods;
using OrderCreatedEvent = OrderService.API.Messaging.EventClass.UserCreatedEvent;
using OrderMicroService = OrderService.Application.OrderService;
namespace OrderServiceTests
{
    public class OrderServiceTest
    {
        private OrderDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<OrderDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            return new OrderDbContext(options);
        }

        [Fact]
        public async Task CreateOrder_ShouldAddOrderToInMemory()
        {
            var context = GetDbContext();

            var mockConfig = new Mock<IConfiguration>();
            var mockUserEvent = new Mock<UserCreatedEvent>();
            var mockProducer = new Mock<KafkaProducerService>(mockConfig.Object);
            var mockLogger = new Mock<ILogger<OrderMicroService>>();
            var service = new OrderMicroService(context, mockProducer.Object, mockLogger.Object);

            var newOrder = await service.CreateOrderAsync(new Order { Product = "laptop", Quantity=1, Price=1300, Id = Guid.Empty});

            Assert.NotEqual(Guid.Empty, newOrder.Id);
        }

        [Fact]
        public async Task GetOrderByIdAsync_ShouldReturnCorrectOrder()
        {
            var context = GetDbContext();

            var mockConfig = new Mock<IConfiguration>();
            var mockUserEvent = new Mock<UserCreatedEvent>();
            var mockProducer = new Mock<KafkaProducerService>(mockConfig.Object);
            var mockLogger = new Mock<ILogger<OrderMicroService>>();
            var service = new OrderMicroService(context, mockProducer.Object, mockLogger.Object);

            var newOrder = await service.CreateOrderAsync(new Order { Product = "laptop", Quantity = 1, Price = 1300, Id = Guid.Empty, UserId = Guid.Empty });
            var fetchedOrder = await service.GetOrderAsync(newOrder.Id);

            Assert.NotNull(fetchedOrder);
            Assert.Equal("laptop", fetchedOrder.Product);
            Assert.Equal(1300, fetchedOrder.Price);
            Assert.Equal(1, fetchedOrder.Quantity);
        }

        [Fact]
        public async Task GetAllOrdersAsync_ShouldReturnAllOrders()
        {
            var context = GetDbContext();

            var mockConfig = new Mock<IConfiguration>();
            var mockUserEvent = new Mock<UserCreatedEvent>();
            var mockProducer = new Mock<KafkaProducerService>(mockConfig.Object);
            var mockLogger = new Mock<ILogger<OrderMicroService>>();
            var service = new OrderMicroService(context, mockProducer.Object, mockLogger.Object);

            var newOrder1 = await service.CreateOrderAsync(new Order { Product = "laptop", Quantity = 1, Price = 1300, Id = Guid.Empty, UserId = Guid.NewGuid() });
            var newOrder2 = await service.CreateOrderAsync(new Order { Product = "IPad", Quantity = 1, Price = 700, Id = Guid.Empty, UserId = Guid.NewGuid() });

            var orders = service.GetAll();

            Assert.Equal(2, orders.Count());
        }
    }
}