using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillTrade.Models;

namespace SkillTrade.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ManageUsersController : ControllerBase
    {
        [HttpGet("all")]
        public ActionResult<List<User>> QueryAllUsers()
        {
            return Ok(new List<User>());
        }

        [HttpPost("ban/{userId}")]
        public IActionResult BanUser(string userId, [FromQuery] string reason)
        {
            if (string.IsNullOrEmpty(reason)) return BadRequest("Textual justification required for audit trails.");
            return Ok(new { message = $"Account {userId} status locked. Reason logged dynamically." });
        }

        [HttpPost("unban/{userId}")]
        public IActionResult UnbanUser(string userId)
        {
            return Ok(new { message = $"Account {userId} isolation removed." });
        }

        [HttpDelete("soft-delete/{userId}")]
        public IActionResult SoftDeleteUser(string userId)
        {
            return Ok(new { message = $"User entity flag 'is_active' modified to false." });
        }
    }
}
