using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Serilog_Appsetting.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly ILogger<TestController> _logger;

        public TestController(ILogger<TestController> logger)
        {
            _logger = logger;
        }

        [HttpGet("logtest")]
        public IActionResult LogTest()
        {
            _logger.LogInformation("This is an information log from {Controller}", nameof(TestController));
            _logger.LogWarning("This is a warning log from {Controller}", nameof(TestController));
            _logger.LogError("This is an error log from {Controller}", nameof(TestController));

            return Ok("Logs have been written. Check console and Logs folder.");
        }
    }
}
