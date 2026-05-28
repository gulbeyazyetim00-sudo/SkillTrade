namespace SkillTrade.Models
{
    public class Comment
    {
        public int CommentId { get; set; }

        public string Text { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int WriterId { get; set; }
        public AppUser? Writer { get; set; }

        public int ScheduleId { get; set; }
        public Schedule? Schedule { get; set; }

        public List<AdminActionLog> AdminActionLogs { get; set; } = new();
    }
}