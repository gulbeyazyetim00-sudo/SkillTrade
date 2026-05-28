//using System;

//namespace SkillTrade.Models
//{
//    public class CoinTransaction
//    {
//        // Class diyagramınızdaki alanlar
//        public int TransactionId { get; set; }
//        public int Amount { get; set; }
//        public DateTime Date { get; set; } = DateTime.UtcNow;

//        // Review Hata #52: "İşlemin hangi cüzdanda olduğu belli değil" çözümü
//        public int WalletId { get; set; }
//        public string TransactionType { get; set; } = "payment";
//    }
//}
namespace SkillTrade.Models
{
    public class CoinTransaction
    {
        public int CoinTransactionId { get; set; }

        public string TransactionType { get; set; } = string.Empty;

        public string CoinType { get; set; } = string.Empty;

        public int Amount { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        public int WalletId { get; set; }

        public Wallet? Wallet { get; set; }
    }
}