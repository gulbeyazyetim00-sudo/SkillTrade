namespace SkillTrade.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        // Şifre açık metin olarak değil, BCrypt hash olarak tutulur (Review eleştirisi düzeltildi)
        public string PasswordHash { get; set; } = string.Empty;
        public float RatingScore { get; set; } = 0.0f;
        public string UserRole { get; set; } = "user"; // "user" veya "admin"
    }
}
