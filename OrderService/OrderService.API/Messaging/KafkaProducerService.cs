using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using static OrderService.API.Messaging.EventClass;

namespace OrderService.API.Messaging
{
    public class KafkaProducerService : IHostedService
    {
        private readonly IProducer<Null, string> _producer;
        private readonly string _topicName;
        private readonly ILogger<KafkaProducerService> _logger;
        public KafkaProducerService(IConfiguration config, ILogger<KafkaProducerService> logger)
        {
            _logger = logger;
            _topicName = config["Kafka:PublishTopic"];
            var producerConfig = new ProducerConfig
            {
                BootstrapServers = config["Kafka:BootstrapServers"]
            };

            _producer = new ProducerBuilder<Null, string>(producerConfig).Build();
        }


        public async Task PublishOrderCreatedEventAsync(OrderCreatedEvent ordeEvent)
        {
            try
            {
                var message = new Message<Null, string>
                {
                    Value = JsonConvert.SerializeObject(ordeEvent)
                };

                var result = await _producer.ProduceAsync(_topicName, message);
                
                _logger.LogInformation(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1}: {2}",
                             DateTime.Now,
                             nameof(PublishOrderCreatedEventAsync),
                             $"OrderCreated Event sent to {result.TopicPartitionOffset}"));
                Console.WriteLine($"OrderCreated Event sent to {result.TopicPartitionOffset}");
            }
            catch (ProduceException<string, string> ex)
            {
                _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] Error in {1}: {2} {3} {4}",
                         DateTime.Now,
                         nameof(PublishOrderCreatedEventAsync),
                         "Kafka produce failed: {Reason}", ex.Error.Reason,
                         ex.Message));
                // Optionally rethrow or handle based on ex.Error.Code
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] Error in {1}: {2}",
                         DateTime.Now,
                         nameof(PublishOrderCreatedEventAsync),
                         ex.Message));

            }
        }


        public async Task StartAsync(CancellationToken cancellationToken)
        {
            // You can now safely start producing messages
            _logger.LogInformation(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1}: {2}",
                             DateTime.Now,
                             nameof(StartAsync),
                             "KafkaProducerService started."));
            Console.WriteLine("KafkaProducerService started.");
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1}: {2}",
                             DateTime.Now,
                             nameof(StartAsync),
                             "KafkaProducerService stopped."));
            Console.WriteLine("KafkaProducerService stopped.");
            return Task.CompletedTask;
        }
    }
}
