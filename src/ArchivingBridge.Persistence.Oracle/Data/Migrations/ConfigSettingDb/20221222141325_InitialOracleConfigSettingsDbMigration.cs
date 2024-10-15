using System.Diagnostics.CodeAnalysis;
using System.Text;
using Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Extensions;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Migrations.ConfigSettingDb
{
  [ExcludeFromCodeCoverage]
  public partial class InitialOracleConfigSettingsDbMigration : Migration
  {
    private const string TableNameCfgSettings = "ABR_CFG_SETTINGS";

    protected override void Up(MigrationBuilder migrationBuilder)
    {
      CreateNewStructure(migrationBuilder);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.DropTable(
          name: "ABR_CFG_SETTINGS");
    }

    public static void CreateNewStructure(MigrationBuilder migrationBuilder)
    {
      // Create Table ABR_CFG_SETTINGS
      migrationBuilder.Sql(CreateCfgSettingsTable());

      //  ABR_CFG_SETTINGS PK
      StringBuilder pkCfgSettingsBuilder = new StringBuilder();
      pkCfgSettingsBuilder.Append("ALTER TABLE " + TableNameCfgSettings + "\r\n\r\n" +
                                  "  ADD CONSTRAINT " + TableNameCfgSettings + "_PK PRIMARY KEY (IDENTIFIER)\r\n\r\n" +
                                  "  USING INDEX \r\n\r\n");
      pkCfgSettingsBuilder.AppendTableSpace();
      migrationBuilder.Sql(pkCfgSettingsBuilder.ToString());

      //  ABR_CFG_SETTINGS Additional Index
      StringBuilder ixCfgSettingsBuilder = new StringBuilder();
      ixCfgSettingsBuilder.Append("CREATE UNIQUE INDEX " + TableNameCfgSettings + "_U01 ");
      ixCfgSettingsBuilder.Append("ON " + TableNameCfgSettings + "(TENANTID, MODULEID)");
      ixCfgSettingsBuilder.AppendTableSpace();
      migrationBuilder.Sql(ixCfgSettingsBuilder.ToString());
    }
    private static string CreateCfgSettingsTable()
    {
      StringBuilder partTelegramTableSql = new StringBuilder();
      partTelegramTableSql.Append("Create table " + TableNameCfgSettings + " (\r\n" +
                                 " IDENTIFIER             RAW(16) DEFAULT SYS_GUID() NOT NULL,\r\n" +
                                 " TENANTID               RAW(16) NOT NULL,\r\n" +
                                 " MODULEID               NVARCHAR2(80) NOT NULL,\r\n" +
                                 " ADAPTERTYPE            NVARCHAR2(30) NOT NULL,\r\n" +
                                 " CONFIGDATA             CLOB,\r\n" +
                                 " LASTCHANGED            TIMESTAMP(7) WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL\r\n ");
      partTelegramTableSql.Append(")");

      partTelegramTableSql.AppendTableSpace();

      return partTelegramTableSql.ToString();
    }
  }


}
