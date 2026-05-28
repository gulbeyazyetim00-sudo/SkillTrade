namespace SkillTrade.Models
{
    // RatingController'a gönderilen güvenli veri paketi
    public class RatingRequestPayload
    {
        public string MeetingId { get; set; } = string.Empty;
        public string TargetUserId { get; set; } = string.Empty;
        public int Score { get; set; } // Puan veri paketinin içinden okunur
    }

    // CommentController'a gönderilen güvenli veri paketi
    public class CommentRequestPayload
    {
        public string MeetingId { get; set; } = string.Empty;
        public string TargetUserId { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty; // Yorum metni veri paketinin içinden okunur
    }
}
