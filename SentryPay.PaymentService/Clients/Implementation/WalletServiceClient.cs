using SentryPay.PaymentService.Clients.Interface;
using SentryPay.PaymentService.DTOs;

namespace SentryPay.PaymentService.Clients.Implementation
{
    public class WalletServiceClient : IWalletServiceClient
    {
        private readonly HttpClient _httpClient;

        public WalletServiceClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> DebitAsync(string userId, decimal amount)
        {
            var request = new DebitWalletRequest
            {
                UserId = userId,
                Amount = amount
            };

            var response = await _httpClient.PostAsJsonAsync("https://localhost:7002/api/wallets/debit", request);

            return response.IsSuccessStatusCode;
        }
    }
}
