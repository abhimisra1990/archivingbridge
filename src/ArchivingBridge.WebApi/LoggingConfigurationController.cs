using Bosch.Foundation.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Bosch.Nexeed.ArchivingBridge.RuntimeLogger;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.WebApi
{
  [ApiController]
  [Route("[controller]")]
  public class LoggingConfigurationController : ControllerBase
  {
    private readonly IRuntimeLogger<LoggingConfigurationController> _logger;

    public LoggingConfigurationController(IRuntimeLogger<LoggingConfigurationController> logger, IMediator mediator, ITenantAccessor tenantAccessor)
    {
      _logger = logger;
    }

    [HttpPost("setLogLevel")]
    public IActionResult SetLogLevel([FromQuery] string logLevel)
    {
      if (Enum.TryParse(typeof(LogLevel), logLevel, true, out var parsedLogLevel))
      {
        var logLevelEnum = (LogLevel)parsedLogLevel;
        _logger.Enable(logLevelEnum);
        return Ok($"Log level set to {logLevelEnum}");
      }
      else
      {
        return BadRequest($"Invalid log level: {logLevel}. Please use one of the following: Trace, Debug, Information, Warning, Error, Critical, None.");
      }
    }

    [HttpGet("TestLogs")]
    public IActionResult TestLogs(string data)
    {
      try
      {
        _logger.LogInformation("X----------------------------------------X INFO " + data);
        _logger.LogDebug("X----------------------------------------X DEBUG " + data);
        _logger.LogWarning("X----------------------------------------X WARN " + data);
        _logger.LogError("X----------------------------------------X ERROR " + data);
        throw new Exception("Test exception");

        return Ok("Test Ended");
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, ex.Message);
        return Ok("Test Ended");
      }
    }
  }
}
