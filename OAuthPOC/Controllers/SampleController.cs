using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace OAuthPOC.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)] //  Ensures only valid JWT tokens can access this endpoint
    [ApiController]
    [Route("api/[controller]")]
    public class SampleController : ControllerBase
    {
        [HttpGet("data")]
        public IActionResult GetData()
        {
            var userName = User.Identity?.Name ?? "Unknown";

            return Ok(new
            {
                message = "✅ You have accessed a protected API using OAuth 2.0",
                user = userName
            });
        }
    }
}
