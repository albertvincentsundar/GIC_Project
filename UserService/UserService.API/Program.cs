using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;
using UserService.API.Messaging;
using UserService.Application;
using UserService.Domain;
using UserService.Infrastructure;
using Serilog;

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddControllers();

    // Add EF Core In-Memory
    builder.Services.AddDbContext<UserDbContext>(options =>
        options.UseInMemoryDatabase("UserDb"));

    builder.Services.AddScoped<IUserService, UserService.Application.UserService>();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    builder.Services.AddSingleton<KafkaProducerService>();
    builder.Services.AddSingleton<KafkaConsumerService>();  //runs in background

    // Add logging
    builder.Logging.ClearProviders();

    //logging to console and to file
    Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Logs/user-microservice-log.txt", rollingInterval: RollingInterval.Day)
    .Enrich.FromLogContext()
    .CreateLogger();

    // Replace default logging with Serilog
    builder.Host.UseSerilog();

    builder.Services.AddHostedService<KafkaProducerService>();

    //builder.Services.AddHostedService(sp =>
    //{
    //    var config = sp.GetRequiredService<IConfiguration>();
    //    return new KafkaProducerService(config);
    //});


    var app = builder.Build();

    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseRouting();
    app.MapControllers();
    app.Run();
    Console.WriteLine("User Microservice is up and running..");

}
catch (Exception ex)
{
    Console.WriteLine($"Startup failed: {ex.Message}");
}


