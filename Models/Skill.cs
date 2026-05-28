using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SkillTrade.Models
{
    public class Skill
    {
        [Key]
        public int SkillId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Hashtags { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public int FreeCoinPrice { get; set; }

        public int ProviderId { get; set; }

        [ForeignKey("ProviderId")]
        public AppUser? Provider { get; set; }

        public List<TradeRequest> TradeRequests { get; set; } = new();
    }
}
