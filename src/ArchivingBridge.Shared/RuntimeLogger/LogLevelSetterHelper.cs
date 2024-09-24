using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.RuntimeLogger
{
  public static class LogLevelSetterHelper
  {
    public static void SetDebugLevel(HashSet<LogLevel> _logEnabledStore)
    {
      _logEnabledStore.Clear();
      _logEnabledStore.Add(LogLevel.Critical);
      _logEnabledStore.Add(LogLevel.Error);
      _logEnabledStore.Add(LogLevel.Warning);
      _logEnabledStore.Add(LogLevel.Information);
      _logEnabledStore.Add(LogLevel.Debug);
    }

    public static void SetErrorLogLevel(HashSet<LogLevel> _logEnabledStore)
    {
      _logEnabledStore.Clear();
      _logEnabledStore.Add(LogLevel.Critical);
      _logEnabledStore.Add(LogLevel.Error);
    }


    public static void SetInfoLogLevel(HashSet<LogLevel> _logEnabledStore)
    {
      _logEnabledStore.Clear();
      _logEnabledStore.Add(LogLevel.Critical);
      _logEnabledStore.Add(LogLevel.Error);
      _logEnabledStore.Add(LogLevel.Warning);
      _logEnabledStore.Add(LogLevel.Information);
    }

    public static void SetWarnLogLevel(HashSet<LogLevel> _logEnabledStore)
    {
      _logEnabledStore.Clear();
      _logEnabledStore.Add(LogLevel.Critical);
      _logEnabledStore.Add(LogLevel.Error);
      _logEnabledStore.Add(LogLevel.Warning);
    }

    public static void SetCriticalLogLevel(HashSet<LogLevel> _logEnabledStore)
    {
      _logEnabledStore.Clear();
      _logEnabledStore.Add(LogLevel.Critical);
    }
  }
}
