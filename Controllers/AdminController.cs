using Microsoft.AspNetCore.Mvc;
using SkillTrade.Models;

namespace SkillTrade.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("users")]
        public IActionResult GetUsers()
        {
            var users = _context.AppUsers
                .Select(u => new
                {
                    id = u.AppUserId,
                    username = u.Username,
                    email = u.Email,
                    role = u.Role,
                    isBanned = u.IsBanned,
                    averageRating = u.AverageRating
                })
                .ToList();

            return Ok(users);
        }

        [HttpPost("ban")]
        public IActionResult BanOrUnbanUser([FromBody] BanUserDto request)
        {
            var admin = _context.AppUsers.FirstOrDefault(u => u.Email == request.AdminEmail);
            var user = _context.AppUsers.FirstOrDefault(u => u.AppUserId == request.UserId);

            if (admin == null)
                return BadRequest(new { message = "Admin not found." });

            if (user == null)
                return BadRequest(new { message = "User not found." });

            user.IsBanned = request.IsBanned;

            _context.AdminActionLogs.Add(new AdminActionLog
            {
                AdminId = admin.AppUserId,
                Action = request.IsBanned ? "Ban User" : "Unban User",
                TargetType = "User",
                TargetId = user.AppUserId,
                CreatedAt = DateTime.UtcNow
            });

            _context.SaveChanges();

            return Ok(new { message = request.IsBanned ? "User banned." : "User unbanned." });
        }

        [HttpGet("logs")]
        public IActionResult GetLogs()
        {
            var logs = _context.AdminActionLogs
                .OrderByDescending(l => l.CreatedAt)
                .Select(l => new
                {
                    id = l.AdminActionLogId,
                    adminId = l.AdminId,
                    action = l.Action,
                    targetType = l.TargetType,
                    targetId = l.TargetId,
                    createdAt = l.CreatedAt
                })
                .ToList();

            return Ok(logs);
        }
    }

    public class BanUserDto
    {
        public string AdminEmail { get; set; } = string.Empty;
        public int UserId { get; set; }
        public bool IsBanned { get; set; }
    }
}