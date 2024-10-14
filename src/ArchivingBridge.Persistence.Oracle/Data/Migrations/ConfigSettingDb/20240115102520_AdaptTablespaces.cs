using System.Diagnostics.CodeAnalysis;
using Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Config;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Migrations.ConfigSettingDb
{
  [ExcludeFromCodeCoverage]
  public partial class AdaptTablespaces : Migration
  {
    protected override void Up(MigrationBuilder migrationBuilder)
    {
      if (DatabaseCreationContext.MoveData)
      {
        migrationBuilder.RenameTable(name: "ABR_CFG_SETTINGS", newName: "OLD_ABR_CFG_SETTINGS");
        migrationBuilder.DropUniqueConstraint("PK_ABR_CFG_SETTINGS", "OLD_ABR_CFG_SETTINGS");
        migrationBuilder.DropIndex("IX_ConfigSettings"); // IX_ConfigSettings

        //migrationBuilder.DropIndex("PK_ABR_CFG_SETTINGS"); // PK
      }
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
      // nothing to do!
    }
  }
}
