using OrderService.Domain;
using UserService.Domain;

namespace TestClient.Components
{
    public class OrderApiService
    {
        private readonly HttpClient _http;
        private readonly ILogger<UserApiService> _logger;
        public OrderApiService(IHttpClientFactory factory, ILogger<UserApiService> logger)
        {
            _http = factory.CreateClient("OrderService");
            _logger = logger;
        }

        public async Task<List<Order>> GetAllOrdersAsync()
        {
            try
            {
                return await _http.GetFromJsonAsync<List<Order>>("api/orders");
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] Error in {1}: {2}",
                         DateTime.Now,
                         nameof(GetAllOrdersAsync),
                         ex.Message));

                return null;
            }

        }

        public async Task<Order> GetOrderByIdAsync(Guid id)
        {
            try
            {
                return await _http.GetFromJsonAsync<Order>($"api/orders/{id}");
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] Error in {1}: {2}",
                         DateTime.Now,
                         nameof(GetOrderByIdAsync),
                         ex.Message));

                return null;
            }
        }

        public async Task<Order?> CreateOrderAsync(Order newOrder)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("api/orders", newOrder);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<Order>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] Error in {1}: {2}",
                         DateTime.Now,
                         nameof(CreateOrderAsync),
                         ex.Message));
                return null;

            }
            return null;
        }
    }

}
