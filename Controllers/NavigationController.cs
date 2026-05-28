using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillTrade.Models;

namespace SkillTrade.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NavigationController : ControllerBase
    {
        [HttpPost("lock")]
        public IActionResult LockNavigation()
        {
            // Puanlama yapmadan sayfadan çıkışı engelleyen UI/Routing kilidi
            return Ok(new { navigationLocked = true });
        }

        [HttpPost("unlock")]
        public IActionResult UnlockNavigation()
        {
            return Ok(new { navigationLocked = false });
        }

        [HttpPost("redirect")]
        public IActionResult RedirectUser([FromQuery] string targetView)
        {
            return Ok(new { targetRoute = targetView });
        }
    }
}
