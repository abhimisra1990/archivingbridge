using System.Configuration;
using Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Config;
using Microsoft.EntityFrameworkCore.Migrations;
using Oracle.ManagedDataAccess.Client;

#nullable disable

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Migrations.ConfigSettingDb
{
    public partial class AdaptTablespaces : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
          if (DatabaseCreationContext.MoveData)
          {
            // 1. Rename to old
            migrationBuilder.Sql("ALTER TABLE ABR_CFG_SETTINGS RENAME TO OLD_ABR_CFG_SETTINGS; COMMIT;");

            // 2. Create New_tables
            InitialOracleConfigSettingsDbMigration.CreateNewStructure(migrationBuilder);
          }
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
