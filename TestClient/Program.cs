using Serilog;
using TestClient.Components;
using TestClient.Components.Products;
using UserService.Domain;
using Microsoft.EntityFrameworkCore;

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseInMemoryDatabase("ProductDb"));

    // Configure logging
    builder.Logging.ClearProviders();
    builder.Logging.AddConsole();
    builder.Logging.AddDebug();
    builder.Logging.AddEventSourceLogger();
    builder.Logging.SetMinimumLevel(LogLevel.Debug);
    builder.Logging.AddConsole();

    Log.Logger = new LoggerConfiguration()
        .MinimumLevel.Error()
        .WriteTo.File("logs/TestClientlog.txt", rollingInterval: RollingInterval.Day)
        .CreateLogger();

    builder.Host.UseSerilog();

    // Add services to the container.
    builder.Services.AddRazorComponents()
        .AddInteractiveServerComponents();

    string userServiceEndPoint = builder.Configuration.GetSection("apiSettings:userServiceEndPoint").Value.ToString();
    string orderServiceEndPoint = builder.Configuration.GetSection("apiSettings:orderServiceEndPoint").Value.ToString();


    builder.Services.AddHttpClient("UserService", client =>
    {
        client.BaseAddress = new Uri(userServiceEndPoint);
    });

    builder.Services.AddScoped<UserApiService>();

    builder.Services.AddHttpClient("OrderService", client =>
    {
        client.BaseAddress = new Uri(orderServiceEndPoint);
    });
    builder.Services.AddScoped<OrderApiService>();

    // Register services BEFORE Build()
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy =>
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
    });

    var app = builder.Build();


    // Configure the HTTP request pipeline.
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Error", createScopeForErrors: true);
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
    }

    app.UseCors("AllowAll");
    app.UseHttpsRedirection();
    app.UseStaticFiles();
    app.UseAntiforgery();

    app.MapRazorComponents<App>()
        .AddInteractiveServerRenderMode();

    app.Run();
}
catch (Exception ex)
{
    Console.WriteLine($"Startup failed: {ex.Message}");
}

public interface IUserServiceClient
{
    Task<User> AddUserAsync(User user);
}

