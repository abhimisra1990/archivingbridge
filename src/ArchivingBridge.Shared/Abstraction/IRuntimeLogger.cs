using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction
{
  public interface IRuntimeLogger 
  {
    IDisposable? BeginScope<TState>(TState state) where TState : notnull;
    bool IsEnabled(LogLevel logLevel);
    void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter);
  }
  public interface IRuntimeLogger<out TCategoryName> : IRuntimeLogger
  {
  }
}
