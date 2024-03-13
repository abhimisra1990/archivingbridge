using Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Config;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Migrations.ConfigSettingDb
{
    public partial class AdaptTablespaces : Migration
    {
    protected override void Up(MigrationBuilder migrationBuilder)
    {
      if (DatabaseCreationContext.MoveData)
      {
        migrationBuilder.RenameTable(name: "ABR_CFG_SETTINGS", newName: "OLD_ABR_CFG_SETTINGS");
        migrationBuilder.DropUniqueConstraint("ABR_CFG_SETTINGS_PK", "OLD_ABR_CFG_SETTINGS");
        migrationBuilder.DropIndex("ABR_CFG_SETTINGS_U01");

        migrationBuilder.DropIndex("ABR_CFG_SETTINGS_PK");
      }
    }

    protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
