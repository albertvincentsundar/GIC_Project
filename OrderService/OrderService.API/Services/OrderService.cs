using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using OrderService.API.Messaging;
using OrderService.Domain;
using OrderService.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OrderService.API.Messaging.EventClass;

namespace OrderService.Application
{
    public class OrderService : IOrderService
    {
        private readonly OrderDbContext _context;
        private readonly KafkaProducerService kafkaProducer;
        private readonly ILogger<OrderService> _logger;
        public OrderService(OrderDbContext context, KafkaProducerService kafka, ILogger<OrderService> logger)
        {
            _context = context;
            kafkaProducer = kafka;
            _logger = logger;
        }

        public IEnumerable<Order> GetAll() => _context.Orders.ToList();

        public async Task<Order> CreateOrderAsync(Order order)
        {
            try
            {
                _context.Orders.Add(order);
                await _context.SaveChangesAsync();            
        
                // Create and publish the event
                var orderEvent = new OrderCreatedEvent
                    {
                        OrderId = order.Id,
                        UserId = order.UserId,
                        Product = order.Product,
                        Quantity = order.Quantity,
                        Price = order.Price
                    };

                await kafkaProducer.PublishOrderCreatedEventAsync(orderEvent);
                return order;
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] Error in {1}: {2}: {3} ",
                        DateTime.Now,
                        nameof(CreateOrderAsync),
                        "Database update failed while saving order.",
                        dbEx.Message));
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] Error in {1}: {2}",
                         DateTime.Now,
                         nameof(CreateOrderAsync),
                         ex.Message));

                return null;
            }

        }

        public async Task<Order?> GetOrderAsync(Guid id)
        {
            return await _context.Orders.FindAsync(id);
        }
    }
    }
