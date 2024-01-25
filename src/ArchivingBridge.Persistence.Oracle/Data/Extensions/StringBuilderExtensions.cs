using System.Text;
using Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Config;
using Microsoft.Extensions.Primitives;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Extensions;
public static class StringBuilderExtensions
{
  public static StringBuilder AppendDefaultBlockStorageParameter(this StringBuilder builder)
  {
    
    builder.Append("\r\n");
    builder.Append(" PCTFREE 10 INITRANS 8 MAXTRANS 255 ");
    return builder;
  }

  public static StringBuilder AppendTableSpace(this StringBuilder builder)
  {
    string tablespaceName = DatabaseCreationContext.TableSpaceName;
    if (!string.IsNullOrWhiteSpace(tablespaceName))
    {
      builder.Append("\r\n TABLESPACE " + tablespaceName );
    }
    builder.AppendDefaultBlockStorageParameter();
    return builder;
  }
}
