using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Migrations.ConfigSettingDb
{
    public partial class InitialOracleConfigSettingsDbMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ABR_CFG_SETTINGS",
                columns: table => new
                {
                    Identifier = table.Column<Guid>(type: "RAW(16)", nullable: false, defaultValueSql: "(sys_guid())"),
                    TenantId = table.Column<Guid>(type: "RAW(16)", nullable: false),
                    ModuleId = table.Column<string>(type: "NVARCHAR2(80)", maxLength: 80, nullable: false),
                    AdapterType = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: false),
                    ConfigData = table.Column<string>(type: "LONG", nullable: true),
                    LastChanged = table.Column<DateTimeOffset>(type: "TIMESTAMP(7) WITH TIME ZONE", nullable: false, defaultValueSql: "(CURRENT_TIMESTAMP)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ABR_CFG_SETTINGS", x => x.Identifier);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConfigSettings",
                table: "ABR_CFG_SETTINGS",
                columns: new[] { "TenantId", "ModuleId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ABR_CFG_SETTINGS");
        }
    }
}
