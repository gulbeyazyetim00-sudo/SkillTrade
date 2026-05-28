using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillTrade.Models;

namespace SkillTrade.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TradeManagementController : ControllerBase
    {
        [HttpPost("accept/{requestId}")]
        public IActionResult AcceptRequest(string requestId)
        {
            // Review Hata #29-30: Accept sonrası Schedule akışına yönlendirme
            return Ok(new { message = "Trade accepted. Proceed to scheduling phase." });
        }

        [HttpPost("reject/{requestId}")]
        public IActionResult RejectRequest(string requestId)
        {
            return Ok(new { message = "Trade request rejected and archived." });
        }
    }
}
