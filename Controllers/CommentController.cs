using Microsoft.AspNetCore.Mvc;
using SkillTrade.Models;

namespace SkillTrade.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CommentController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("create")]
        public IActionResult CreateComment([FromBody] CreateCommentDto request)
        {
            var writer = _context.AppUsers.FirstOrDefault(u => u.Email == request.WriterEmail);

            if (writer == null)
                return BadRequest(new { message = "Writer user not found." });

            var comment = new Comment
            {
                WriterId = writer.AppUserId,
                ScheduleId = request.ScheduleId,
                Text = request.Text,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            _context.Comments.Add(comment);
            _context.SaveChanges();

            return Ok(new { message = "Comment submitted for moderation." });
        }

        [HttpGet("pending")]
        public IActionResult GetPendingComments()
        {
            var comments = _context.Comments
                .Where(c => c.Status == "Pending")
                .Select(c => new
                {
                    id = c.CommentId,
                    user = c.Writer != null ? c.Writer.Username : "Unknown",
                    text = c.Text,
                    status = c.Status
                })
                .ToList();

            return Ok(comments);
        }

        [HttpPost("moderate")]
        public IActionResult ModerateComment([FromBody] ModerateCommentDto request)
        {
            var comment = _context.Comments.FirstOrDefault(c => c.CommentId == request.CommentId);

            if (comment == null)
                return BadRequest(new { message = "Comment not found." });

            comment.Status = request.Status;
            _context.SaveChanges();

            return Ok(new { message = $"Comment {request.Status}." });
        }
    }

    public class CreateCommentDto
    {
        public string WriterEmail { get; set; } = string.Empty;

        public int ScheduleId { get; set; }

        public string Text { get; set; } = string.Empty;
    }

    public class ModerateCommentDto
    {
        public int CommentId { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}