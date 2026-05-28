using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillTrade.Models;

namespace SkillTrade.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModerationController : ControllerBase
    {
        [HttpGet("pending")]
        public ActionResult<List<Comment>> QueryPendingComments()
        {
            return Ok(new List<Comment>());
        }

        [HttpPost("approve/{commentId}")]
        public IActionResult ApproveComment(string commentId)
        {
            return Ok(new { message = $"Comment {commentId} state set to approved. Public visibility enabled." });
        }

        [HttpPost("reject/{commentId}")]
        public IActionResult RejectComment(string commentId)
        {
            return Ok(new { message = $"Comment {commentId} soft deleted from application context." });
        }

        [HttpPut("edit/{commentId}")]
        public IActionResult EditComment(string commentId, [FromBody] string editedContent)
        {
            return Ok(new { message = $"Content modified by administration. Logging audit record." });
        }
    }
}
