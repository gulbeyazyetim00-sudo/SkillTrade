//using System;

//namespace SkillTrade.Models
//{
//    public class TradeRequest
//    {
//        // Class diyagramınızdaki alanlar
//        public int RequestId { get; set; }
//        public string Status { get; set; } = "pending";
//        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

//        // Review Hata #53: "Kim kime ne isteği atıyor belli değil" çözümü
//        public int SenderId { get; set; }
//        public int ReceiverId { get; set; }
//        public string RequestedSkill { get; set; } = string.Empty;
//        public string OfferedSkill { get; set; } = string.Empty;
//    }
//}
namespace SkillTrade.Models
{
    public class TradeRequest
    {
        public int TradeRequestId { get; set; }

        public int SenderId { get; set; }
        public AppUser? Sender { get; set; }

        public int ReceiverId { get; set; }
        public AppUser? Receiver { get; set; }

        public int SkillId { get; set; }
        public Skill? Skill { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Schedule? Schedule { get; set; }
    }
}