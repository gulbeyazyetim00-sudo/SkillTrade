using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillTrade.Models;

namespace SkillTrade.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TradeRequestController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TradeRequestController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("send")]
        public IActionResult SendTradeRequest([FromBody] SendTradeRequestDto request)
        {
            var sender = _context.AppUsers.FirstOrDefault(u => u.Email == request.SenderEmail);
            var skill = _context.Skills.FirstOrDefault(s => s.SkillId == request.SkillId);

            if (sender == null)
                return BadRequest(new { message = "Sender user not found." });

            if (skill == null)
                return BadRequest(new { message = "Skill not found." });

            if (sender.AppUserId == skill.ProviderId)
                return BadRequest(new { message = "You cannot request your own skill." });

            var tradeRequest = new TradeRequest
            {
                SenderId = sender.AppUserId,
                ReceiverId = skill.ProviderId,
                SkillId = skill.SkillId,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            _context.TradeRequests.Add(tradeRequest);
            _context.SaveChanges();

            return Ok(new { message = "Trade request sent successfully." });
        }

        [HttpGet("{email}")]
        public IActionResult GetRequests(string email)
        {
            var user = _context.AppUsers.FirstOrDefault(u => u.Email == email);

            if (user == null)
                return BadRequest(new { message = "User not found." });

            var requests = _context.TradeRequests
                .Include(t => t.Sender)
                .Include(t => t.Receiver)
                .Include(t => t.Skill)
                .Where(t => t.SenderId == user.AppUserId || t.ReceiverId == user.AppUserId)
                .Select(t => new
                {
                    id = t.TradeRequestId,
                    from = t.Sender != null ? t.Sender.Username : "Unknown",
                    to = t.Receiver != null ? t.Receiver.Username : "Unknown",
                    skill = t.Skill != null ? t.Skill.Name : "Unknown",
                    status = t.Status
                })
                .ToList();

            return Ok(requests);
        }

        [HttpPost("update")]
        public IActionResult UpdateRequest([FromBody] UpdateTradeRequestDto request)
        {
            var tradeRequest = _context.TradeRequests.FirstOrDefault(t => t.TradeRequestId == request.TradeRequestId);

            if (tradeRequest == null)
                return BadRequest(new { message = "Trade request not found." });

            tradeRequest.Status = request.Status;
            _context.SaveChanges();

            return Ok(new { message = $"Trade request {request.Status}." });
        }
    }

    public class SendTradeRequestDto
    {
        public string SenderEmail { get; set; } = string.Empty;
        public int SkillId { get; set; }
    }

    public class UpdateTradeRequestDto
    {
        public int TradeRequestId { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}