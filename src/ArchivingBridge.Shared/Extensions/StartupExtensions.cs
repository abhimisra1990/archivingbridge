
using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Configuration;

namespace Bosch.Nexeed.ArchivingBridge.Extensions
{
  [ExcludeFromCodeCoverage]
  public static class StartupExtensions
  {
    /// <summary>
    /// Used in all services to ensure a common default configuration
    /// Put in here only things which are used by ALL services.
    /// </summary>
    /// <param name="configManager"></param>
    public static void AddCommonConfiguration(this ConfigurationManager configManager)
    {
      configManager.AddJsonFile("appsettings.json", false, false);
      // Add global environment variable prefix
      configManager.AddEnvironmentVariables(Constants.EnvConfigurationPrefixes.NexeedConfiguratorGlobal);
    }


  }
}
