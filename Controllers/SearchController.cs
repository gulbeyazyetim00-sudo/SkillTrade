using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillTrade.Models;

namespace SkillTrade.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : ControllerBase
    {
        [HttpGet("query")]
        public IActionResult ExecuteSearch([FromQuery] string keyword)
        {
            // Review Hata #18: Search işlemlerinin ayrı Controller'da yapılması (Düzeltildi)
            return Ok(new { results = $"Search results for: {keyword}" });
        }
    }
}