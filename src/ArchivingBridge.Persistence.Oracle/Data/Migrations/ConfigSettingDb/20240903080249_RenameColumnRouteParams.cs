using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Migrations.ConfigSettingDb
{
    /// <inheritdoc />
    public partial class RenameColumnRouteParams : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ABR_CFG_SETTINGS_U01",
                table: "ABR_CFG_SETTINGS");

            migrationBuilder.RenameColumn(
                name: "ROUTEPARAMS",
                table: "ABR_CFG_SETTINGS",
                newName: "MODULECONFIG");

            migrationBuilder.CreateIndex(
                name: "ABR_CFG_SETTINGS_U01",
                table: "ABR_CFG_SETTINGS",
                columns: new[] { "TENANTID", "MODULEID", "MODULECONFIG" },
                unique: true,
                filter: "\"MODULECONFIG\" IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ABR_CFG_SETTINGS_U01",
                table: "ABR_CFG_SETTINGS");

            migrationBuilder.RenameColumn(
                name: "MODULECONFIG",
                table: "ABR_CFG_SETTINGS",
                newName: "ROUTEPARAMS");

            migrationBuilder.CreateIndex(
                name: "ABR_CFG_SETTINGS_U01",
                table: "ABR_CFG_SETTINGS",
                columns: new[] { "TENANTID", "MODULEID", "ROUTEPARAMS" },
                unique: true,
                filter: "\"ROUTEPARAMS\" IS NOT NULL");
        }
    }
}
