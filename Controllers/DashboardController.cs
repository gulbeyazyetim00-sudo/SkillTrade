using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillTrade.Models;

namespace SkillTrade.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        [HttpGet("feed/{userId}")]
        public IActionResult GetUserFeed(string userId)
        {
            // Kullanıcının ilgi alanlarına göre dinamik yetenek listesini çeker
            return Ok(new { activeSkills = "Paginated list of active skills" });
        }
    }
}