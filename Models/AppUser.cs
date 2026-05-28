using System.ComponentModel.DataAnnotations;

namespace SkillTrade.Models
{
    public class AppUser
    {
        public int AppUserId { get; set; }

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        public string Role { get; set; } = "User";

        public bool IsBanned { get; set; } = false;

        public double AverageRating { get; set; } = 0;

        // Navigation Properties

        public Wallet? Wallet { get; set; }

        public List<Skill> Skills { get; set; } = new();

        public List<Rating> RatingsGiven { get; set; } = new();

        public List<Rating> RatingsReceived { get; set; } = new();

        public List<Comment> Comments { get; set; } = new();
    }
}