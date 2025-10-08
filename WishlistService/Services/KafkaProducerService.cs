using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace WishlistService.Services
{
    public class KafkaProducerService
    {
        private readonly string _bootstrapServers;
        private readonly string _topic;

        public KafkaProducerService(IConfiguration config)
        {
            _bootstrapServers = config["Kafka:BootstrapServers"]!;
            _topic = config["Kafka:Topic"]!;
        }

        public async Task PublishAsync(object message)
        {
            var config = new ProducerConfig { BootstrapServers = _bootstrapServers };
            using var producer = new ProducerBuilder<Null, string>(config).Build();
            var payload = JsonSerializer.Serialize(message);
            await producer.ProduceAsync(_topic, new Message<Null, string> { Value = payload });
        }
    }
}
