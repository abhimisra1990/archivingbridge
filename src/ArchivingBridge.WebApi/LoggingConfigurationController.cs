using Bosch.Foundation.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.WebApi
{
  [ApiController]
  [Route("[controller]")]
  public class LoggingConfigurationController : BaseController
  {
    private readonly ILogLevelSwitcher _loggingLevelSwitcher;

    public LoggingConfigurationController(ILogger<LoggingConfigurationController> logger, IMediator mediator, ITenantAccessor tenantAccessor, ILogLevelSwitcher loggingLevelSwitcher) : base(logger, mediator, tenantAccessor)
    {
      _loggingLevelSwitcher = loggingLevelSwitcher;
    }

    [HttpPost("setLogLevel")]
    public IActionResult SetLogLevel([FromQuery] LogLevel logLevel)
    {
      _loggingLevelSwitcher.SetLogLevel(logLevel);
      return Ok($"Log level set to {logLevel}");
    }

    [HttpGet("TestLogs")]
    public IActionResult TestLogs(string data)
    {
      _logger.LogInformation("X----------------------------------------X INFO " + data);
      _logger.LogDebug("X----------------------------------------X DEBUG " + data);
      _logger.LogWarning("X----------------------------------------X WARN " + data);
      _logger.LogError("X----------------------------------------X ERROR " + data);
      return Ok("Test Ended");
    }
  }
}
