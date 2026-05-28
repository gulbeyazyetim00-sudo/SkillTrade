using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillTrade.Models;

namespace SkillTrade.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduleController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ScheduleController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("create")]
        public IActionResult CreateSchedule([FromBody] CreateScheduleDto request)
        {
            var tradeRequest = _context.TradeRequests
                .FirstOrDefault(t => t.TradeRequestId == request.TradeRequestId);

            if (tradeRequest == null)
                return BadRequest(new { message = "Trade request not found." });

            if (tradeRequest.Status != "Accepted")
                return BadRequest(new { message = "Only accepted trade requests can be scheduled." });

            var existingSchedule = _context.Schedules
                .FirstOrDefault(s => s.TradeRequestId == request.TradeRequestId && !s.IsCancelled);

            if (existingSchedule != null)
                return BadRequest(new { message = "This trade request already has an active schedule." });

            var schedule = new Schedule
            {
                TradeRequestId = request.TradeRequestId,
                SessionDateTime = DateTime.SpecifyKind(request.SessionDateTime, DateTimeKind.Utc),
                DurationMinutes = 40,
                ZoomLink = "https://zoom.us/test",
                IsCancelled = false
            };

            _context.Schedules.Add(schedule);
            _context.SaveChanges();

            return Ok(new { message = "Schedule created successfully." });
        }

        [HttpGet("{email}")]
        public IActionResult GetSchedules(string email)
        {
            var user = _context.AppUsers.FirstOrDefault(u => u.Email == email);

            if (user == null)
                return BadRequest(new { message = "User not found." });

            var schedules = _context.Schedules
                .Include(s => s.TradeRequest)
                    .ThenInclude(t => t.Skill)
                .Include(s => s.TradeRequest)
                    .ThenInclude(t => t.Sender)
                .Include(s => s.TradeRequest)
                    .ThenInclude(t => t.Receiver)
                .Where(s =>
                    s.TradeRequest != null &&
                    (s.TradeRequest.SenderId == user.AppUserId ||
                     s.TradeRequest.ReceiverId == user.AppUserId))
                .Select(s => new
                {
                    id = s.ScheduleId,
                    tradeRequestId = s.TradeRequestId,
                    skill = s.TradeRequest!.Skill != null ? s.TradeRequest.Skill.Name : "Unknown",
                    sender = s.TradeRequest.Sender != null ? s.TradeRequest.Sender.Username : "Unknown",
                    receiver = s.TradeRequest.Receiver != null ? s.TradeRequest.Receiver.Username : "Unknown",
                    sessionDateTime = s.SessionDateTime,
                    durationMinutes = s.DurationMinutes,
                    zoomLink = s.ZoomLink,
                    isCancelled = s.IsCancelled
                })
                .ToList();

            return Ok(schedules);
        }

        [HttpPost("cancel")]
        public IActionResult CancelSchedule([FromBody] CancelScheduleDto request)
        {
            var schedule = _context.Schedules
                .Include(s => s.TradeRequest)
                .FirstOrDefault(s => s.ScheduleId == request.ScheduleId);

            if (schedule == null)
                return BadRequest(new { message = "Schedule not found." });

            if (schedule.IsCancelled)
                return BadRequest(new { message = "Schedule already cancelled." });

            schedule.IsCancelled = true;

            var senderWallet = _context.Wallets
                .FirstOrDefault(w => w.AppUserId == schedule.TradeRequest!.SenderId);

            if (senderWallet != null)
            {
                senderWallet.FreeCoins = Math.Max(0, senderWallet.FreeCoins - 20);

                _context.CoinTransactions.Add(new CoinTransaction
                {
                    WalletId = senderWallet.WalletId,
                    TransactionType = "Penalty",
                    CoinType = "FC",
                    Amount = 20,
                    TransactionDate = DateTime.UtcNow
                });
            }

            _context.SaveChanges();

            return Ok(new { message = "Schedule cancelled. 20 FC penalty applied." });
        }
    }

    public class CreateScheduleDto
    {
        public int TradeRequestId { get; set; }
        public DateTime SessionDateTime { get; set; }
    }

    public class CancelScheduleDto
    {
        public int ScheduleId { get; set; }
    }
}