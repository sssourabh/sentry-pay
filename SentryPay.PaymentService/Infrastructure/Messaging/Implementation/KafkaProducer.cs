using Confluent.Kafka;
using SentryPay.PaymentService.Infrastructure.Messaging.Interface;
using System.Text.Json;

namespace SentryPay.PaymentService.Infrastructure.Messaging.Implementation
{
    public class KafkaProducer : IKafkaProducer
    {
        private readonly IProducer<string, string> _producer;

        public KafkaProducer(IConfiguration configuration)
        {
            var config = new ProducerConfig
            {
                BootstrapServers = configuration["Kafka:BootstrapServers"]
            };

            _producer = new ProducerBuilder<string, string>(config).Build();
        }

        public async Task ProduceAsync<T>(string topic, T message, CancellationToken cancellationToken = default)
        {
            var jsonMessage = JsonSerializer.Serialize(message);

            await _producer.ProduceAsync(topic, new Message<string, string>
                {
                    Key = Guid.NewGuid().ToString(),
                    Value = jsonMessage
                },
                cancellationToken);
        }
    }
}
