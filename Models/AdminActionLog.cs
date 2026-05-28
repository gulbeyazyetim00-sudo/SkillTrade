namespace SkillTrade.Models
{
    public class AdminActionLog
    {
        public int AdminActionLogId { get; set; }

        public int AdminId { get; set; }
        public AppUser? Admin { get; set; }

        public string Action { get; set; } = string.Empty;

        public string TargetType { get; set; } = string.Empty;

        public int TargetId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}