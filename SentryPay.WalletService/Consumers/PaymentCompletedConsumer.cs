using Confluent.Kafka;
using SentryPay.WalletService.Producers.Interface;

namespace SentryPay.WalletService.Consumers
{
    public class PaymentCompletedConsumer : BackgroundService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<PaymentCompletedConsumer> _logger;
        private readonly IKafkaProducer _kafkaProducer;

        public PaymentCompletedConsumer(
            IConfiguration configuration,
            ILogger<PaymentCompletedConsumer> logger,
            IKafkaProducer kafkaProducer)
        {
            _configuration = configuration;
            _logger = logger;
            _kafkaProducer = kafkaProducer;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var config = new ConsumerConfig
            {
                BootstrapServers = _configuration["Kafka:BootstrapServers"],

                GroupId = "wallet-service-group",

                AutoOffsetReset = AutoOffsetReset.Latest
            };

            using var consumer = new ConsumerBuilder<Ignore, string>(config).Build();

            consumer.Subscribe("payment-completed");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var result = consumer.Consume(
                        TimeSpan.FromSeconds(1));

                    if (result is null)
                    {
                        continue;
                    }

                    var retryCount = 0;

                    var processed = false;

                    while (!processed && retryCount < 3)
                    {
                        try
                        {
                            retryCount++;

                            _logger.LogInformation(
                                "Processing payment event. Attempt: {RetryCount}",
                                retryCount);

                            // Simulate processing failure
                            throw new Exception("Simulated processing failure");

                            // Real logic will come later

                            processed = true;

                            _logger.LogInformation(
                                "Payment event processed successfully");
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex,
                                "Processing failed on retry {RetryCount}",
                                retryCount);

                            await Task.Delay(2000, stoppingToken);
                        }
                    }

                    if (!processed)
                    {
                        _logger.LogWarning(
                            "Sending message to DLQ");

                        await _kafkaProducer.ProduceAsync(
                            "payment-created-dlq",
                            result.Message.Value);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "Kafka consumer error");
                }

                await Task.Delay(100, stoppingToken);
            }

            await Task.CompletedTask;
        }
    }
}
