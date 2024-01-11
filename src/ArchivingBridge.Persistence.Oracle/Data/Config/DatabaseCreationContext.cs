using Microsoft.Extensions.Options;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Config;

/// <summary>
/// Context for handling the values of the migration.
/// </summary>
public static class DatabaseCreationContext
{
  /// <summary>
  /// Name of the tablespace for the migration.
  /// </summary>
  public static string TableSpaceName { get; set; } = string.Empty;

  /// <summary>
  /// Fill the config in start up before execute database migration.
  /// </summary>
  /// <param name="config">, from appsettings.</param>
  public static void Fill(IOptions<DatabaseCreationConfig> config)
  {
    if (config.Value == null)
    {
      return;
    }

    if (!string.IsNullOrWhiteSpace(config.Value.TablespaceName))
    {
      TableSpaceName = config.Value.TablespaceName;
    }
  }

}
