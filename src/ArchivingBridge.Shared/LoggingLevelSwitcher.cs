using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Bosch.Nexeed.ArchivingBridge.Shared
{
  public class LoggingLevelSwitcher : ILogLevelSwitcher
  {
    private readonly ILogger<LoggingLevelSwitcher> _logger;
    private readonly IConfiguration _configuration;
    private readonly IOptionsMonitor<LoggerFilterOptions> _loggerFilterOptions;

    public LoggingLevelSwitcher(ILogger<LoggingLevelSwitcher> logger, IConfiguration configuration, IOptionsMonitor<LoggerFilterOptions> loggerFilterOptions)
    {
      _logger = logger;
      _configuration = configuration;
      _loggerFilterOptions = loggerFilterOptions;
    }

    public void SetLogLevel(LogLevel logLevel)
    {
      var loggerFilterOptions = _loggerFilterOptions.CurrentValue;
      loggerFilterOptions.MinLevel = logLevel;

      //Optionally, you can update specific categories
      //loggerFilterOptions.Rules.Add(new LoggerFilterRule("*", "*", LogLevel.Debug, null));

      _logger.LogInformation($"Log level changed to {logLevel}");
    }
  }
}
