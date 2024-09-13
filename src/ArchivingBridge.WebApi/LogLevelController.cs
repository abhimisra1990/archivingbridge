using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Thinktecture.Extensions.Configuration;

namespace Bosch.Nexeed.ArchivingBridge.WebApi
{
  [ApiController]
  [Route("api/[controller]")]
  public class LogLevelController : ControllerBase
  {
    private readonly LoggingConfiguration _loggingConfig;

    public LogLevelController(LoggingConfiguration loggingConfig)
    {
      _loggingConfig = loggingConfig;
    }

    // Set the log level for a given category
    [HttpPost]
    public IActionResult SetLogLevel([FromQuery] string category, [FromQuery] string logLevel)
    {
      if (Enum.TryParse(typeof(LogLevel), logLevel, true, out var level))
      {
        _loggingConfig.SetLevel((LogLevel)level, category);
        return Ok($"Log level for {category} set to {logLevel}");
      }
      else
      {
        return BadRequest("Invalid log level.");
      }
    }

    // Reset log levels to default
    [HttpPost("reset")]
    public IActionResult ResetLogLevels()
    {
      _loggingConfig.ResetLevel();
      return Ok("Log levels have been reset to default.");
    }
  }
}
