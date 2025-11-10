using Confluent.Kafka;
using System.Text.Json;
using static OrderService.API.Messaging.EventClass;

namespace OrderService.API.Messaging
{
    public class KafkaConsumerService : BackgroundService
    {
        private readonly IConsumer<Null, string> _consumer;      
        
        private readonly string _subscribetopic;
        private readonly IConfiguration _config;
        private readonly ILogger<KafkaConsumerService> _logger;

        public KafkaConsumerService(IConfiguration config, ILogger<KafkaConsumerService> logger)
        {
            _logger = logger;
            _config = config;
            _subscribetopic = config["Kafka:SubsriptionTopic"];
            var consumerConfig = new ConsumerConfig
            {
                BootstrapServers = config["Kafka:BootstrapServers"],
                GroupId = $"consumer-{_subscribetopic}",
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            _consumer = new ConsumerBuilder<Null, string>(consumerConfig).Build();
            _consumer.Subscribe(_subscribetopic);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var consumerConfig = new ConsumerConfig
            {
                BootstrapServers = _config["Kafka:BootstrapServers"],
                GroupId = _config["Kafka:GroupId"],
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

             await Task.Run(() =>
            {
                using var consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
                consumer.Subscribe(_subscribetopic);

                _logger.LogInformation(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1}: {2}",
                         DateTime.Now,
                         nameof(ExecuteAsync),
                         "KafkaConsumerService started. Listening to topic: {Topic}", _subscribetopic));

                try
                {
                    while (!stoppingToken.IsCancellationRequested)
                    {
                        var result = consumer.Consume(stoppingToken);
                        _logger.LogInformation(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1}: {2}",
                         DateTime.Now,
                         nameof(ExecuteAsync),
                         "Received message: {Message}", result.Message.Value));          
                        try
                        {
                            var userEvent = JsonSerializer.Deserialize<UserCreatedEvent>(result.Message.Value);
                            HandleUserCreatedEvent(userEvent);
                        }
                        catch (JsonException ex)
                        {
                            _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] Error in {1}: {2} : {3}",
                                 DateTime.Now,
                                 nameof(ExecuteAsync),
                                 "Failed to deserialize UserCreatedEvent",
                                 ex.Message));
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    _logger.LogInformation(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1}: {2}",
                         DateTime.Now,
                         nameof(ExecuteAsync),
                         "KafkaConsumerService is stopping..."));                    
                }
                finally
                {
                    consumer.Close();
                }
            }, stoppingToken);
        }

        private void HandleUserCreatedEvent(UserCreatedEvent userEvent)
        {
            if (userEvent == null)
            {
                _logger.LogWarning(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1}: {2}",
                        DateTime.Now,
                        nameof(HandleUserCreatedEvent),
                        "Received null UserCreatedEvent"));
                return;
            }

            _logger.LogInformation(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1}: {2}",
                       DateTime.Now,
                       nameof(HandleUserCreatedEvent),
                       "Handling UserCreatedEvent: UserId={UserId}, Email={Email}",
                            userEvent.UserId, userEvent.Email));           

            // Example: Save to database, call another service, or trigger business logic
            try
            {
                // Simulate business logic
                //_logger.LogInformation("User {UserId} created at {CreatedAt}", userEvent.UserId, userEvent.CreatedAt);

                //TO-DO write business logic when a user is created
                
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] Error in {1}: {2} : {3}",
                                DateTime.Now,
                                nameof(ExecuteAsync),
                                "Error handling UserCreatedEvent for UserId={UserId}", userEvent.UserId,
                                ex.Message));                
            }
        }

    }
}
