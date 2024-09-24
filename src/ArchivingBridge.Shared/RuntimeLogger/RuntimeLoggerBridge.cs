using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.RuntimeLogger
{
  public class RuntimeLoggerBridge<T> : IRuntimeLogger<T>
  {
    private readonly ILogger<T> _logger;
    private static readonly HashSet<LogLevel> _logEnabledStore = new();

    public RuntimeLoggerBridge(ILogger<T> logger)
    {
      _logger = logger;
      _logEnabledStore.Clear();
      RuntimeLoggerBridge<T>.BuildLogEnabledLevels(logger);
    }

    private static void BuildLogEnabledLevels(ILogger logger)
    {
      var logLevels = Enum.GetValues(typeof(LogLevel)).Cast<LogLevel>();
      foreach (var logLevel in logLevels)
      {
        if (logger.IsEnabled(logLevel))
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
      if (IsEnabled(logLevel))
      {
        _logger.Log(logLevel, eventId, state, exception, formatter);
      }
    }

    public void LogIfLevelEnabled(LogLevel logLevel, string message)
    {
      if (IsEnabled(logLevel))
      {
        _logger.Log(logLevel, message);
      }
    }

    public bool Enable(LogLevel logLevel)
    {
      switch (logLevel)
      {
        case LogLevel.Debug:
          LogLevelSetterHelper.SetDebugLevel(_logEnabledStore);
          return true;
        case LogLevel.Information:
          LogLevelSetterHelper.SetInfoLogLevel(_logEnabledStore);
          return true;
        case LogLevel.Warning:
          LogLevelSetterHelper.SetWarnLogLevel(_logEnabledStore);
          return true;
        case LogLevel.Error:
          LogLevelSetterHelper.SetErrorLogLevel(_logEnabledStore);
          return true;
      }
      return false;
    }
  }
}
