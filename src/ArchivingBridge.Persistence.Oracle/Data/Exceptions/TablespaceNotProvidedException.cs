using Bosch.Foundation.Exceptions;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Exceptions
{
  /// <summary>
  /// Exception thrown when "PersistenceConfiguration:TableSpaceName" config was not provided
  /// </summary>
  public class TablespaceNotProvidedException : SharedBaseException
  {
    public TablespaceNotProvidedException() { }

    public TablespaceNotProvidedException(string message) : base(message) { }

    public TablespaceNotProvidedException(string message, Exception innerException) : base(message, innerException) { }
  }
}
