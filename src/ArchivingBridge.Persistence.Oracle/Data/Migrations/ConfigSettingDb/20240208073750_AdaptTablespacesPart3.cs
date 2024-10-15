using System.Diagnostics.CodeAnalysis;
using Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Config;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Migrations.ConfigSettingDb
{
  [ExcludeFromCodeCoverage]
  public partial class AdaptTablespacesPart3 : Migration
  {
    protected override void Up(MigrationBuilder migrationBuilder)
    {
      if (DatabaseCreationContext.MoveData)
      {
        // 4. Drop old
        migrationBuilder.Sql("DROP Table OLD_ABR_CFG_SETTINGS;");
      }
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
      // nothing to do!
    }
  }
}
