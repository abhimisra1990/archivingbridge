using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge
{
  public class RuntimeLoggerBridge : IRuntimeLogger
  {
    private readonly ILogger _logger;
    readonly HashSet<LogLevel> _logEnabledStore;

    public RuntimeLoggerBridge(ILogger logger) 
    {
      _logger = logger;
      _logEnabledStore = [];
      BuildLogEnabledLevels();
    }

    private void BuildLogEnabledLevels()
    {
      IEnumerable<LogLevel> logLevels = Enum.GetValues(typeof(LogLevel)).Cast<LogLevel>();
      foreach (LogLevel logLevel in logLevels)
      {
        if (_logger.IsEnabled(logLevel))
        {
          _logEnabledStore.Add(logLevel);
        }
      }
    }

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => _logger.BeginScope(state);

    public bool IsEnabled(LogLevel logLevel)
    {
      return _logEnabledStore.Contains(logLevel);
    }

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
      if (_logEnabledStore.Contains(logLevel))
      {
        _logger.Log(logLevel, eventId, state, exception, formatter);
      }
    }
  }
}
