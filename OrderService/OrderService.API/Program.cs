using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using OrderService.API.Messaging;
using OrderService.Application;
using OrderService.Domain;
using OrderService.Infrastructure;
using Serilog;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Add EF Core In-Memory
builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseInMemoryDatabase("UserDb"));

builder.Services.AddScoped<IOrderService, OrderService.Application.OrderService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<KafkaProducerService>();
builder.Services.AddSingleton<KafkaConsumerService>();  //runs as background service

builder.Logging.ClearProviders();

//logging to console and to file
Log.Logger = new LoggerConfiguration()
.WriteTo.Console()
.WriteTo.File("Logs/order-microservice-log.txt", rollingInterval: RollingInterval.Day)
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
Console.WriteLine("Order Microservice is up and running..");