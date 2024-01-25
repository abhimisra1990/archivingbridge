namespace Bosch.Nexeed.ArchivingBridge.Abstraction;

public interface IDataSourceInfo
{
  string CreateConnectionString();
  string GetTableSpace();
}
