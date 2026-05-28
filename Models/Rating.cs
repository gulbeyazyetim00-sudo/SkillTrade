namespace SkillTrade.Models
{
    public class Rating
    {
        public int RatingId { get; set; }

        public int Score { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int RaterId { get; set; }
        public AppUser? Rater { get; set; }

        public int RatedUserId { get; set; }
        public AppUser? RatedUser { get; set; }

        public int ScheduleId { get; set; }
        public Schedule? Schedule { get; set; }
    }
}