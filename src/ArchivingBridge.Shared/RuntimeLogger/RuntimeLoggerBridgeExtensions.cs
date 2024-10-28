using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.RuntimeLogger
{
  public static class RuntimeLoggerBridgeExtensions
  {
    public static void LogDebug(this IRuntimeLogger runtimeLogger, string message)
    {
      runtimeLogger.LogIfLevelEnabled(LogLevel.Debug, message);
    }

    public static void LogError(this IRuntimeLogger runtimeLogger, string message)
    {
      runtimeLogger.LogIfLevelEnabled(LogLevel.Error, message);
    }

    public static void LogError(this IRuntimeLogger runtimeLogger, Exception exception, string message)
    {
      runtimeLogger.LogIfLevelEnabled(LogLevel.Error, exception, message);
    }

    public static void LogCritical(this IRuntimeLogger runtimeLogger, string message)
    {
      runtimeLogger.LogIfLevelEnabled(LogLevel.Critical, message);
    }

    public static void LogWarning(this IRuntimeLogger runtimeLogger, string message)
    {
      runtimeLogger.LogIfLevelEnabled(LogLevel.Warning, message);
    }

    public static void LogInformation(this IRuntimeLogger runtimeLogger, string message)
    {
      runtimeLogger.LogIfLevelEnabled(LogLevel.Information, message);
    }
  }
}
