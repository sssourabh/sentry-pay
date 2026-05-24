using Microsoft.AspNetCore.Mvc;
using SentryPay.WalletService.DTOs;
using SentryPay.WalletService.Services.Interface;

namespace SentryPay.WalletService.Controllers
{
    [ApiController]
    [Route("api/wallets")]
    public class WalletsController : ControllerBase
    {
        private readonly IWalletService _walletService;

        public WalletsController(IWalletService walletService)
        {
            _walletService = walletService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateWallet(CreateWalletRequest request)
        {
            var wallet = await _walletService.CreateWalletAsync(request);
            return Ok(wallet);
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetWallet(string userId)
        {
            var wallet = await _walletService.GetWalletAsync(userId);

            if (wallet is null)
            {
                return NotFound();
            }

            return Ok(wallet);
        }

        [HttpPost("debit")]
        public async Task<IActionResult> Debit(DebitWalletRequest request)
        {
            await _walletService.DebitAsync(request);

            return Ok(new
            {
                Message = "Wallet debited successfully"
            });
        }

        [HttpPost("credit")]
        public async Task<IActionResult> Credit(CreditWalletRequest request)
        {
            await _walletService.CreditAsync(request);

            return Ok(new
            {
                Message = "Wallet credited successfully"
            });
        }
    }
}
