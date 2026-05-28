using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillTrade.Models;

namespace SkillTrade.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RatingController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RatingController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("create")]
        public IActionResult CreateRating([FromBody] CreateRatingDto request)
        {
            var rater = _context.AppUsers.FirstOrDefault(u => u.Email == request.RaterEmail);

            if (rater == null)
                return BadRequest(new { message = "Rater user not found." });

            var schedule = _context.Schedules
                .Include(s => s.TradeRequest)
                .FirstOrDefault(s => s.ScheduleId == request.ScheduleId);

            if (schedule == null || schedule.TradeRequest == null)
                return BadRequest(new { message = "Schedule not found." });

            int ratedUserId;

            if (schedule.TradeRequest.SenderId == rater.AppUserId)
                ratedUserId = schedule.TradeRequest.ReceiverId;
            else
                ratedUserId = schedule.TradeRequest.SenderId;

            var rating = new Rating
            {
                RaterId = rater.AppUserId,
                RatedUserId = ratedUserId,
                ScheduleId = request.ScheduleId,
                Score = request.Score,
                CreatedAt = DateTime.UtcNow
            };

            _context.Ratings.Add(rating);
            _context.SaveChanges();

            var ratedUser = _context.AppUsers.FirstOrDefault(u => u.AppUserId == ratedUserId);

            if (ratedUser != null)
            {
                ratedUser.AverageRating = _context.Ratings
                    .Where(r => r.RatedUserId == ratedUserId)
                    .Average(r => r.Score);

                _context.SaveChanges();
            }

            return Ok(new { message = "Evaluation submitted successfully." });
        }
    }

    public class CreateRatingDto
    {
        public string RaterEmail { get; set; } = string.Empty;
        public int ScheduleId { get; set; }
        public int Score { get; set; }
    }
}