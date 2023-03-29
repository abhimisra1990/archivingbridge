using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bosch.Nexeed.ArchivingBridge.Persistence.SqlServer.Data.Migrations.ConfigSettingsDb
{
    public partial class InitialSqlServerConfigSettingsDbMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ABR_CFG_SETTINGS",
                columns: table => new
                {
                    Identifier = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "(newid())"),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModuleId = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    AdapterType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ConfigData = table.Column<string>(type: "text", nullable: true),
                    LastChanged = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "(getdate())")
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
