//using System;

//namespace SkillTrade.Models
//{
//    public class Schedule
//    {
//        public int ScheduleId { get; set; }
//        public DateTime Date { get; set; }
//        public TimeSpan Time { get; set; }

//        // Dersin hangi isteğe bağlı olduğunu gösteren bağlantı
//        public int RequestId { get; set; }
//        public int Duration { get; set; } = 40; // 40 dakika kuralı
//    }
//}
namespace SkillTrade.Models
{
    public class Schedule
    {
        public int ScheduleId { get; set; }

        public DateTime SessionDateTime { get; set; }

        public int DurationMinutes { get; set; } = 40;

        public string ZoomLink { get; set; } = string.Empty;

        public bool IsCancelled { get; set; } = false;

        public int TradeRequestId { get; set; }
        public TradeRequest? TradeRequest { get; set; }

        public List<Rating> Ratings { get; set; } = new();

        public List<Comment> Comments { get; set; } = new();
    }
}