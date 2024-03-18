using Bosch.Foundation.Database.EfHelpers.Abstractions;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction;

public interface IDataSourceInfo
{
  DatasourceTypes Type { get; set; }

  string CreateConnectionString();
  string GetTableSpace();
}
