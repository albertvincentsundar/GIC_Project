namespace UserService.API.Messaging
{
    using Confluent.Kafka;
    using Confluent.Kafka.Admin;
    using Newtonsoft.Json;
    using System.Text.Json;
    using Microsoft.Extensions.Logging;

    public class KafkaProducerService : IHostedService
    {
        private readonly IProducer<Null, string> _producer;
        
        private readonly string _bootstrapServers = "host.docker.internal:9092";
        private readonly string _topicName = "user-created";
        private readonly ILogger<KafkaConsumerService> _logger;
        public KafkaProducerService(IConfiguration config, ILogger<KafkaConsumerService> logger)
        {
            _logger = logger;
            var producerConfig = new ProducerConfig
            {
                BootstrapServers = config["Kafka:BootstrapServers"]
            };            

            _producer = new ProducerBuilder<Null, string>(producerConfig).Build();
        }


        public async Task PublishUserCreatedEventAsync(UserCreatedEvent userEvent)
        {
            try
            {
                var message = new Message<Null, string>
                {
                    Value = JsonConvert.SerializeObject(userEvent)
                };

                var result = await _producer.ProduceAsync(_topicName, message);
                _logger.LogInformation(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1}: {2}",
                             DateTime.Now,
                             nameof(PublishUserCreatedEventAsync),
                             $"UserCreated Event sent to {result.TopicPartitionOffset}"));
                Console.WriteLine($"UserCreated Event sent to {result.TopicPartitionOffset}");
            }
            catch (ProduceException<string, string> ex)
            {
                _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] Error in {1}: {2} {3} {4}",
                         DateTime.Now,
                         nameof(PublishUserCreatedEventAsync),
                         "Kafka produce failed: {Reason}", ex.Error.Reason,
                         ex.Message));
                // Optionally rethrow or handle based on ex.Error.Code
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] Error in {1}: {2}",
                         DateTime.Now,
                         nameof(PublishUserCreatedEventAsync),
                         ex.Message));

            }
        }


        public async Task StartAsync(CancellationToken cancellationToken)
        {
            // You can now safely start producing messages
            _logger.LogInformation(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1}: {2}",
                         DateTime.Now,
                         nameof(PublishUserCreatedEventAsync),
                         "KafkaProducerService started."));

            Console.WriteLine("KafkaProducerService started.");
        }
       
        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1}: {2}",
                         DateTime.Now,
                         nameof(PublishUserCreatedEventAsync),
                         "KafkaProducerService stopped."));
            Console.WriteLine("KafkaProducerService stopped.");
            return Task.CompletedTask;
        }

   


    }


}
