using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction
{
  public interface IRuntimeLogger
  {
    IDisposable? BeginScope<TState>(TState state) where TState : notnull;
    bool IsEnabled(LogLevel logLevel);
    bool Enable(LogLevel logLevel);
    void LogIfLevelEnabled(LogLevel logLevel, string message);
    void LogIfLevelEnabled(LogLevel loglevel, Exception exception, string message);
    void LogIfLevelEnabled<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter);
  }
  public interface IRuntimeLogger<out TCategoryName> : IRuntimeLogger
  {
  }
}
