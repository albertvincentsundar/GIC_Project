using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.API.Messaging;
using OrderService.Application;
using OrderService.Domain;
using OrderService.Infrastructure;
using Microsoft.Extensions.Logging;

namespace OrderService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly ILogger<OrdersController> _logger;
        private readonly IOrderService _orderService;        
        public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        /// <summary>
        /// Create new order
        /// </summary>
        /// <returns>Returns newly created order with details, OrderID will be an system auto-generated GUID</returns>
        [HttpPost]
        public async Task<IActionResult> Create(Order order)
        {
            try
            {
                var result = await _orderService.CreateOrderAsync(order);
                return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1} Error in {2}: {3}",
                         DateTime.Now,
                         nameof(Create),
                         "Error in creating new user:",
                         ex.Message));
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// List all orders 
        /// </summary>
        /// <returns> Return all orders </returns>
        [HttpGet]
        public IEnumerable<Order> GetAll() => _orderService.GetAll();


        /// <summary>
        /// Query existing order by passing Orderid (Guid is expected)
        /// </summary>
        /// <returns>Returns existing order details when found else Not found message will be returned</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var order = await _orderService.GetOrderAsync(id);
            return order is null ? NotFound() : Ok(order);
        }

    }
}
