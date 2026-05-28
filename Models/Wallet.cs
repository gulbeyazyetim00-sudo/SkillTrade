//namespace SkillTrade.Models
//{
//    public class Wallet
//    {
//        public int WalletId { get; set; }
//        public int Balance { get; set; } = 0;

//        // Review Hata #51: "Cüzdan kime ait belli değil" eleştirisinin çözümü
//        public int UserId { get; set; }
//    }
//}
namespace SkillTrade.Models
{
    public class Wallet
    {
        public int WalletId { get; set; }

        public int FreeCoins { get; set; } = 100;

        public int PremiumCoins { get; set; } = 0;

        public DateTime LastFreeCoinDistributionDate { get; set; } = DateTime.UtcNow;

        public int AppUserId { get; set; }

        public AppUser? AppUser { get; set; }

        public List<CoinTransaction> CoinTransactions { get; set; } = new();
    }
}