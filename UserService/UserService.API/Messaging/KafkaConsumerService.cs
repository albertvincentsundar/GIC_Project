using Confluent.Kafka;
using Confluent.Kafka.Admin;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using UserService.Domain;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace UserService.API.Messaging
{
    
    public class KafkaSettings
    {
        public string Topic { get; set; }
    }

    public class KafkaConsumerService : BackgroundService
    {
        private readonly IConsumer<Null, string> _consumer;
        private readonly string _subscribetopic;
        private readonly IConfiguration _config;
        private readonly ILogger<KafkaConsumerService> _logger;
        public KafkaConsumerService(IConfiguration config, ILogger<KafkaConsumerService> logger)
        {
            try
            {
                _logger = logger;
                _subscribetopic = config["Kafka:SubsriptionTopic"];
                _config = config;
                var consumerConfig = new ConsumerConfig
                {
                    BootstrapServers = config["Kafka:BootstrapServers"],
                    GroupId = $"consumer-{_subscribetopic}",
                    AutoOffsetReset = AutoOffsetReset.Earliest
                };

                _consumer = new ConsumerBuilder<Null, string>(consumerConfig).Build();
                _consumer.Subscribe(_subscribetopic);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] Error in {1}: {2}",
                         DateTime.Now,
                         nameof(KafkaConsumerService),
                         ex.Message));
  
            }
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                var config = new ConsumerConfig
                {
                    BootstrapServers = _config["Kafka:BootstrapServers"],
                    GroupId = _config["Kafka:GroupId"],
                    AutoOffsetReset = AutoOffsetReset.Earliest
                };

                using var consumer = new ConsumerBuilder<string, string>(config).Build();
                consumer.Subscribe(_subscribetopic);

                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var result = consumer.Consume(stoppingToken);
                        _logger.LogInformation("Received message: {Message}", result.Message.Value);

                        // Deserialize and process
                        var userEvent = JsonSerializer.Deserialize<UserCreatedEvent>(result.Message.Value);
                        // Handle orderCreatedEvent...
                        // trigger some logic upon events
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1} Error in {2}: {3}",
                       DateTime.Now, "Kafka consume error",
                       nameof(ExecuteAsync),
                       ex.Message));                       
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] Error in {1}: {2}",
                         DateTime.Now,
                         nameof(ExecuteAsync),
                         ex.Message));

            }

        }      
    }

}
