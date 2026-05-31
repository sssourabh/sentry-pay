namespace SentryPay.WalletService.Producers.Interface
{
    public interface IKafkaProducer
    {
        Task ProduceAsync(string topic, string message);
    }
}
