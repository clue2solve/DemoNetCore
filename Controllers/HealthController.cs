using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace DemoNetCore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {

        private readonly ILogger<HealthController> _logger;

        public HealthController(ILogger<HealthController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public ActionResult<String> Get()
        {
            return Ok("OK");
        }
        // WeatherForecastController
        [HttpGet("version")]
        public ActionResult<string> GetVersion()
        {
            String version = Assembly.GetExecutingAssembly().GetName().Version?.ToString();

            return Ok(version);
        }
    }
}
