using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.RuntimeLogger
{
  // Separate service to hold the global state
  public class GlobalLogLevelStore
  {
    private static readonly HashSet<LogLevel> _logLevels = new();
    private static readonly object _lockObject = new();

    public bool IsEnabled(LogLevel logLevel)
    {
      lock (_lockObject)
      {
        return _logLevels.Contains(logLevel);
      }
    }

    public void SetLogLevel(LogLevel logLevel)
    {
      lock (_lockObject)
      {
        switch (logLevel)
        {
          case LogLevel.Debug:
            LogLevelSetterHelper.SetDebugLevel(_logLevels);
            break;
          case LogLevel.Information:
            LogLevelSetterHelper.SetInfoLogLevel(_logLevels);
            break;
          case LogLevel.Warning:
            LogLevelSetterHelper.SetWarnLogLevel(_logLevels);
            break;
          case LogLevel.Error:
            LogLevelSetterHelper.SetErrorLogLevel(_logLevels);
            break;
          case LogLevel.Critical:
            LogLevelSetterHelper.SetCriticalLogLevel(_logLevels);
            break;
        }
      }
    }

    public void InitializeFrom(ILogger logger)
    {
      lock (_lockObject)
      {
        if (_logLevels.Count == 0)
        {
          var logLevels = Enum.GetValues(typeof(LogLevel)).Cast<LogLevel>();
          foreach (var level in logLevels)
          {
            if (logger.IsEnabled(level))
            {
              _logLevels.Add(level);
            }
          }
        }
      }
    }
  }

  public class RuntimeLoggerBridge<T> : IRuntimeLogger<T>
  {
    private readonly ILogger<T> _logger;
    private readonly GlobalLogLevelStore _logStore;

    public RuntimeLoggerBridge(ILogger<T> logger, GlobalLogLevelStore logStore)
    {
      _logger = logger;
      _logStore = logStore;
      _logStore.InitializeFrom(logger);
    }

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull =>
        _logger.BeginScope(state);

    public bool IsEnabled(LogLevel logLevel)
    {
      return _logStore.IsEnabled(logLevel);
    }

    public void LogIfLevelEnabled(LogLevel logLevel, Exception? exception, string message)
    {
      if (IsEnabled(logLevel))
      {
        _logger.Log(logLevel, exception, message);
      }
    }

    public void LogIfLevelEnabled<TState>(LogLevel logLevel, EventId eventId, TState state,
        Exception? exception, Func<TState, Exception?, string> formatter)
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
      _logStore.SetLogLevel(logLevel);
      return true;
    }
  }
}
