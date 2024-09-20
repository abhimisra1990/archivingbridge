using Bosch.Foundation.Abstractions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Thinktecture.Extensions.Configuration;

namespace Bosch.Nexeed.ArchivingBridge.WebApi
{
  [ApiController]
  [Route("[controller]")]
  public class LogLevelController : BaseController
  {
    private readonly ILoggingConfiguration _loggingConfig;

    public LogLevelController(ILogger<LogLevelController> logger, ILoggingConfiguration loggingConfig, IMediator mediator, ITenantAccessor tenantAccessor) : base(logger, mediator, tenantAccessor)
    {
      _loggingConfig = loggingConfig;
    }

    // Set the log level for a given category
    [HttpPost("setLogLevel")]
    public IActionResult SetLogLevel([FromQuery] LogLevel logLevel)
    {
      _loggingConfig.SetLevel(LogLevel.Error, "Default");
      return Ok($"Log Level set to {logLevel.ToString()}");
    }

    // Reset log levels to default
    [HttpGet("Test")]
    public IActionResult TestLogs(string data)
    {
      _logger.LogInformation("X------X------------X-------XX----- info" + data);
      _logger.LogDebug("X------X------------X-------XX----- debug" + data);
      _logger.LogWarning("X------X------------X-------XX----- warning" + data);
      _logger.LogError("X------X------------X-------XX----- error" + data);

      return Ok("Log levels have been tested.");
    }
  }
}
