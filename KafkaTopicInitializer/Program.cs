using Confluent.Kafka;
using Confluent.Kafka.Admin;

var bootstrapServers = "host.docker.internal:9092";
var topicsToCreate = new[] { "user-created", "order-created" };

var config = new AdminClientConfig { BootstrapServers = bootstrapServers };

using var adminClient = new AdminClientBuilder(config).Build();

var metadata = adminClient.GetMetadata(TimeSpan.FromSeconds(5));
var existingTopics = metadata.Topics
    .Where(t => t.Error.Code == ErrorCode.NoError)
    .Select(t => t.Topic)
    .ToHashSet();

var newTopics = topicsToCreate
    .Where(topic => !existingTopics.Contains(topic))
    .Select(topic => new TopicSpecification
    {
        Name = topic,
        NumPartitions = 1,
        ReplicationFactor = 1
    })
    .ToList();

if (newTopics.Any())
{
    try
    {
        await adminClient.CreateTopicsAsync(newTopics);
        Console.WriteLine($"✅ Created topics: {string.Join(", ", newTopics.Select(t => t.Name))}");
    }
    catch (CreateTopicsException e)
    {
        foreach (var result in e.Results)
        {
            Console.WriteLine($"❌ Failed to create topic '{result.Topic}': {result.Error.Reason}");
        }
    }
}
else
{
    Console.WriteLine("ℹ️ All required topics already exist.");
}
