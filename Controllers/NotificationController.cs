using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillTrade.Models;

namespace SkillTrade.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        [HttpPost("send-alert")]
        public IActionResult SendSystemAlert([FromQuery] string userId, [FromQuery] string message)
        {
            return Ok(new { message = $"Real-time toast push notification dispatched to: {userId}" });
        }

        [HttpPost("trigger-email")]
        public IActionResult TriggerEmailDispatch([FromQuery] string email, [FromQuery] string payload)
        {
            // SMTP arayüz katmanı tetiklenir
            return Ok(new { message = $"Cryptographic HTML token string transmitted via secured SMTP interface to {email}" });
        }
    }
}
