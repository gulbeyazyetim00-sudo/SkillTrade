using Microsoft.AspNetCore.Mvc;
using SkillTrade.Models;

namespace SkillTrade.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Email and password are required." });
            }

            var existingUser = _context.AppUsers
                .FirstOrDefault(u => u.Email == request.Email);

            if (existingUser != null)
            {
                return BadRequest(new { message = "This email is already registered." });
            }

            var user = new AppUser
            {
                Username = request.Email.Split('@')[0],
                Email = request.Email,
                Password = request.Password,
                Role = "User",
                IsBanned = false,
                AverageRating = 0
            };

            _context.AppUsers.Add(user);
            _context.SaveChanges();

            var wallet = new Wallet
            {
                AppUserId = user.AppUserId,
                FreeCoins = 100,
                PremiumCoins = 0,
                LastFreeCoinDistributionDate = DateTime.UtcNow
            };

            _context.Wallets.Add(wallet);
            _context.SaveChanges();

            return Ok(new { message = "Account created successfully." });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var user = _context.AppUsers
                .FirstOrDefault(u => u.Email == request.Email && u.Password == request.Password);

            if (user == null)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            if (user.IsBanned)
            {
                return Unauthorized(new { message = "This account is banned." });
            }

            return Ok(new
            {
                message = "Login successful.",
                userId = user.AppUserId,
                username = user.Username,
                email = user.Email,
                role = user.Role
            });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            return Ok(new { message = "Session token invalidated." });
        }
    }

    public class RegisterRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}