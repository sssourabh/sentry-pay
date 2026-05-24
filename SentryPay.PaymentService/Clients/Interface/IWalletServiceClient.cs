namespace SentryPay.PaymentService.Clients.Interface
{
    public interface IWalletServiceClient
    {
        Task<bool> DebitAsync(string userId, decimal amount);
    }
}
