using Microsoft.AspNetCore.Mvc;

namespace LimitingAPIRequests.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RequestController : ControllerBase
    {
        private readonly ILogger<RequestController> _logger;

        public RequestController(ILogger<RequestController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Simple endpoint to test rate limiting.
        /// </summary>
        [HttpGet("hit")]
        public IActionResult Hit()
        {
            var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "anonymous";
            var time = DateTime.UtcNow;

            _logger.LogInformation("Request from {ClientIp} at {Time}", clientIp, time);

            Response.Headers.Add("X-API-Status", "ON");
            Response.Headers.Add("X-Request-Handled-At", time.ToString("o"));

            return Ok(new
            {
                Message = "Request successful",
                ClientIp = clientIp,
                Time = time
            });
        }
    }
}
