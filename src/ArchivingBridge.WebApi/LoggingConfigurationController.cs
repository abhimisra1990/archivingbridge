using Bosch.Foundation.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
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
    public IActionResult SetLogLevel([FromQuery] LogLevel logLevel)
    {
      _logger.Enable(logLevel);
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
