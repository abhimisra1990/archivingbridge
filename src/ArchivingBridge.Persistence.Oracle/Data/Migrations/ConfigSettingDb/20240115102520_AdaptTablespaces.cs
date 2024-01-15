using System.Configuration;
using Microsoft.EntityFrameworkCore.Migrations;
using Oracle.ManagedDataAccess.Client;

#nullable disable

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Migrations.ConfigSettingDb
{
    public partial class AdaptTablespaces : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
          try
          {
            // 0. Check to Move
            migrationBuilder.Sql("SELECT \r\n\"Identifier\" FROM ABR_CFG_SETTINGS;");

            // 1. Rename to old
            migrationBuilder.Sql("ALTER TABLE ABR_CFG_SETTINGS RENAME TO OLD_ABR_CFG_SETTINGS;");

            // 2. Create New_tables
            InitialOracleConfigSettingsDbMigration.CreateNewStructure(migrationBuilder);

            // 3. Move Data
            migrationBuilder.Sql("DECLARE\r\n  " +
                                 "CURSOR c_table_data IS\r\n" +
                                 "    SELECT \r\n" +
                                 "       \"Identifier\",\r\n" +
                                 "       \"TenantId\",       \r\n" +
                                 "       \"ModuleId\",       \r\n" +
                                 "       \"AdapterType\",    \r\n" +
                                 "       \"ConfigData\",     \r\n" +
                                 "       \"LastChanged\"    \r\n" +
                                 "    FROM OLD_ABR_CFG_SETTINGS;\r\n" +
                                 "\r\n" +
                                 "  TYPE t_tableData IS TABLE OF OLD_ABR_CFG_SETTINGS%ROWTYPE;\r\n" +
                                 "  tab_Data t_tableData;\r\n" +
                                 "\r\n" +
                                 "BEGIN\r\n" +
                                 "  OPEN c_table_data;\r\n" +
                                 "  LOOP\r\n" +
                                 "    FETCH c_table_data BULK COLLECT\r\n" +
                                 "      INTO tab_Data LIMIT 10000;\r\n" +
                                 "    EXIT WHEN tab_Data.COUNT = 0;\r\n  \r\n" +
                                 "    FORALL i IN 1 .. tab_Data.COUNT\r\n    \r\n    \r\n" +
                                 "      INSERT /*+ APPEND */\r\n" +
                                 "      INTO ABR_CFG_SETTINGS\r\n" +
                                 "      VALUES tab_Data\r\n" +
                                 "        (i);\r\n  \r\n" +
                                 "    COMMIT;\r\n  \r\n    " +
                                 "  END LOOP;\r\n\r\n" +
                                 "  CLOSE c_table_data;\r\n\r\n" +
                                 "END;");

            // 4. Drop old
            migrationBuilder.Sql("DROP Table OLD_ABR_CFG_SETTINGS;");
          }
          catch (OracleException)
          {
            try
            {
              //  0. Check OLD_ exist
              migrationBuilder.Sql("SELECT \r\n\"Identifier\" FROM OLD_ABR_CFG_SETTINGS;");
              throw new ConfigurationException(
                "Automatic migration to new structure not completed. Please check the database.");

            }
            catch (OracleException)
            {
              // All fine - Do nothing
            }
          }
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
