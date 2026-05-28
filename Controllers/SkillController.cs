using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillTrade.Models;

namespace SkillTrade.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SkillController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SkillController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetSkills()
        {
            var skills = _context.Skills
                .Include(s => s.Provider)
                .Select(s => new
                {
                    id = s.SkillId,
                    title = s.Name,
                    category = s.Category,
                    description = s.Description,
                    price = s.FreeCoinPrice,
                    teacher = s.Provider != null ? s.Provider.Username : "Unknown"
                })
                .ToList();

            return Ok(skills);
        }

        [HttpPost("create")]
        public IActionResult CreateSkill([FromBody] CreateSkillRequest request)
        {
            var user = _context.AppUsers.FirstOrDefault(u => u.Email == request.ProviderEmail);

            if (user == null)
            {
                return BadRequest(new { message = "User not found. Please login again." });
            }

            var skill = new Skill
            {
                Name = request.Name,
                Category = request.Category,
                Description = request.Description,
                Hashtags = request.Hashtags ?? "",
                ImageUrl = request.ImageUrl ?? "",
                FreeCoinPrice = request.FreeCoinPrice,
                ProviderId = user.AppUserId
            };

            _context.Skills.Add(skill);
            _context.SaveChanges();

            return Ok(new { message = "Skill saved successfully." });
        }
    }

    public class CreateSkillRequest
    {
        public string ProviderEmail { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Hashtags { get; set; }
        public string? ImageUrl { get; set; }
        public int FreeCoinPrice { get; set; }
    }
}