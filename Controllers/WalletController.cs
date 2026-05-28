using Microsoft.AspNetCore.Mvc;
using SkillTrade.Models;

namespace SkillTrade.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WalletController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public WalletController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("{email}")]
        public IActionResult GetWallet(string email)
        {
            var user = _context.AppUsers.FirstOrDefault(u => u.Email == email);

            if (user == null)
            {
                return NotFound(new { message = "User not found." });
            }

            var wallet = _context.Wallets.FirstOrDefault(w => w.AppUserId == user.AppUserId);

            if (wallet == null)
            {
                wallet = new Wallet
                {
                    AppUserId = user.AppUserId,
                    FreeCoins = 100,
                    PremiumCoins = 0,
                    LastFreeCoinDistributionDate = DateTime.UtcNow
                };

                _context.Wallets.Add(wallet);
                _context.SaveChanges();
            }

            return Ok(new
            {
                freeCoins = wallet.FreeCoins,
                premiumCoins = wallet.PremiumCoins
            });
        }

        [HttpPost("convert")]
        public IActionResult ConvertPcToFc([FromBody] ConvertCoinRequest request)
        {
            var user = _context.AppUsers.FirstOrDefault(u => u.Email == request.Email);

            if (user == null)
            {
                return NotFound(new { message = "User not found." });
            }

            var wallet = _context.Wallets.FirstOrDefault(w => w.AppUserId == user.AppUserId);

            if (wallet == null)
            {
                return NotFound(new { message = "Wallet not found." });
            }

            if (request.PremiumCoinAmount <= 0 || request.PremiumCoinAmount > wallet.PremiumCoins)
            {
                return BadRequest(new { message = "Invalid Premium Coin amount." });
            }

            wallet.PremiumCoins -= request.PremiumCoinAmount;
            wallet.FreeCoins = Math.Min(1500, wallet.FreeCoins + (int)(request.PremiumCoinAmount * 3.5));

            var transaction = new CoinTransaction
            {
                WalletId = wallet.WalletId,
                TransactionType = "Conversion",
                CoinType = "PC_TO_FC",
                Amount = request.PremiumCoinAmount,
                TransactionDate = DateTime.UtcNow
            };

            _context.CoinTransactions.Add(transaction);
            _context.SaveChanges();

            return Ok(new
            {
                message = "Coins converted successfully.",
                freeCoins = wallet.FreeCoins,
                premiumCoins = wallet.PremiumCoins
            });
        }
        [HttpGet("transactions/{email}")]
        public IActionResult GetTransactions(string email)
        {
            var user = _context.AppUsers.FirstOrDefault(u => u.Email == email);

            if (user == null)
                return NotFound(new { message = "User not found." });

            var wallet = _context.Wallets.FirstOrDefault(w => w.AppUserId == user.AppUserId);

            if (wallet == null)
                return NotFound(new { message = "Wallet not found." });

            var transactions = _context.CoinTransactions
                .Where(t => t.WalletId == wallet.WalletId)
                .OrderByDescending(t => t.TransactionDate)
                .Select(t => new
                {
                    id = t.CoinTransactionId,
                    type = t.TransactionType,
                    coinType = t.CoinType,
                    amount = t.Amount,
                    date = t.TransactionDate
                })
                .ToList();

            return Ok(transactions);
        }
    }


    public class ConvertCoinRequest
    {
        public string Email { get; set; } = string.Empty;
        public int PremiumCoinAmount { get; set; }
    }
}