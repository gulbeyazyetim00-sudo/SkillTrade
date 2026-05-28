using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillTrade.Models;

namespace SkillTrade.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        [HttpGet("profile/{userId}")]
        public ActionResult<User> GetUserProfile(string userId)
        {
            return Ok(new User());
        }

        [HttpPut("update-avatar")]
        public IActionResult UpdateAvatar([FromBody] string imageUrl)
        {
            return Ok(new { message = "Profile picture updated." });
        }
    }
}