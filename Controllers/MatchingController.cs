using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillTrade.Models;

namespace SkillTrade.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchingController : ControllerBase
    {
        // Öznitelikler (Attributes)
        private readonly string _matchingSystem = "StandardEngine";
        private readonly User _userModel = new User();

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string skill)
        {
            if (string.IsNullOrEmpty(skill)) return BadRequest("Skill query cannot be empty.");
            return Ok(new { message = $"Searching execution completed for: {skill}" });
        }

        [HttpGet("matches")]
        public IActionResult FindMatches([FromQuery] string skill)
        {
            return Ok(new { message = $"Matches gathered for skill: {skill}" });
        }

        [HttpGet("users-by-skill")]
        public ActionResult<List<User>> GetUsersBySkill([FromQuery] string skill)
        {
            // Eşleşen kullanıcıların listesi döndürülür
            return Ok(new List<User>());
        }
    }
}
