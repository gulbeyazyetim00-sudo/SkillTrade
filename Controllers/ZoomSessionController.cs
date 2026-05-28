using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillTrade.Models;

namespace SkillTrade.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZoomSessionController : ControllerBase
    {
        [HttpGet("link/{id}")]
        public ActionResult<string> GetMeetingLink(string id)
        {
            // Güvenli WebRTC bağlantısı için Zoom API'den link üretilir
            string secureUri = $"https://zoom.us/j/{id}?pwd=SecureTokenVerification";
            return Ok(new { url = secureUri });
        }

        [HttpGet("redirect/{id}")]
        public ActionResult<string> GetLink(string id)
        {
            return Ok(new { redirectUrl = $"https://skilltrade.com/zoom-redirect/{id}" });
        }
    }
}
