using Confluent.Kafka;
using SentryPay.WalletService.Producers.Interface;

namespace SentryPay.WalletService.Producers.Implementation
{
    public class KafkaProducer : IKafkaProducer
    {
        private readonly IConfiguration _configuration;

        public KafkaProducer(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task ProduceAsync(string topic, string message)
        {
            var config = new ProducerConfig
            {
                BootstrapServers = _configuration["Kafka:BootstrapServers"]
            };

            using var producer = new ProducerBuilder<Null, string>(config).Build();

            await producer.ProduceAsync(topic, new Message<Null, string>
                {
                    Value = message
                });
        }
    }
}
