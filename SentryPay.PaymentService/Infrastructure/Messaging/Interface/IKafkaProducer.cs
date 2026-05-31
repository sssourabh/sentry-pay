namespace SentryPay.PaymentService.Infrastructure.Messaging.Interface
{
    public interface IKafkaProducer
    {
        Task ProduceAsync<T>(string topic, T message, CancellationToken cancellationToken = default);
    }
}
