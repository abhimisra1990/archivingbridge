using Bosch.Foundation.Database.EfHelpers.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Exceptions;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Config;

/// <summary>
/// Context for handling the values of the migration.
/// </summary>
public static class DatabaseCreationContext
{
  /// <summary>
  /// Type of the database.
  /// </summary>
  public static DatasourceTypes DatabaseType { get; set; }

  /// <summary>
  /// Name of the tablespace for the migration.
  /// </summary>
  public static string TableSpaceName { get; private set; } = string.Empty;

  public static bool MoveData { get; set; }

  /// <summary>
  /// Fill the config in start up before execute database migration.
  /// </summary>
  /// <param name="tableSpaceName">, from appsettings.</param>
  public static void Fill(string tableSpaceName)
  {
    Console.WriteLine("====tableSpaceName====" + tableSpaceName);
    if (string.IsNullOrWhiteSpace(tableSpaceName))
    {
      throw new TablespaceNotProvidedException("The setting PersistenceConfiguration:TableSpaceName was not provided");
    }

    TableSpaceName = tableSpaceName;
  }

}
