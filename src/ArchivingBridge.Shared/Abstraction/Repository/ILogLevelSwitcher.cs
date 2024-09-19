using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.Repository
{
  public interface ILogLevelSwitcher
  {
    void SetLogLevel(LogLevel logLevel);
  }
}
