namespace TestClient.Components
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System.Net.Http;
    using System.Net.Http.Json;
    using UserService.Domain;
    using static System.Net.WebRequestMethods;

    public class UserApiService
    {
        private readonly HttpClient _http;

        private readonly ILogger<UserApiService> _logger;       

        public UserApiService(IHttpClientFactory factory, ILogger<UserApiService> logger)
        {
            _http = factory.CreateClient("UserService");
            _logger = logger;
        }

        public async Task<List<User>> GetAllAsync()
        {
            try
            {
                return await _http.GetFromJsonAsync<List<User>>("api/user") ?? [];
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] Error in {1}: {2}",
                         DateTime.Now,
                         nameof(GetAllAsync),
                         ex.Message));

                return null;
            }
        }

       public async Task<User?> GetByIdAsync(Guid id)
        {
            try
            {
                Guid userId = id;
                return await _http.GetFromJsonAsync<User>($"api/user/{userId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] Error in {1}: {2}",
                         DateTime.Now,
                         nameof(GetByIdAsync),
                         ex.Message));

                return null;
            }            

        }

        public async Task<User?> CreateUserAsync(User newUser)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("api/user", newUser);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<User>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] Error in {1}: {2}",
                         DateTime.Now,
                         nameof(GetByIdAsync),
                         ex.Message));

                return null;
            }
            return null;
        }  
        

    }

}
