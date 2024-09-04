using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Migrations.ConfigSettingDb
{
    /// <inheritdoc />
    public partial class AddRouteParamsColumnIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ABR_CFG_SETTINGS_U01",
                table: "ABR_CFG_SETTINGS");

            migrationBuilder.AlterColumn<string>(
                name: "ROUTEPARAMS",
                table: "ABR_CFG_SETTINGS",
                type: "NVARCHAR2(400)",
                maxLength: 400,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(400)",
                oldMaxLength: 400);

            migrationBuilder.CreateIndex(
                name: "ABR_CFG_SETTINGS_U01",
                table: "ABR_CFG_SETTINGS",
                columns: new[] { "TENANTID", "MODULEID", "ROUTEPARAMS" },
                unique: true,
                filter: "\"ROUTEPARAMS\" IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ABR_CFG_SETTINGS_U01",
                table: "ABR_CFG_SETTINGS");

            migrationBuilder.AlterColumn<string>(
                name: "ROUTEPARAMS",
                table: "ABR_CFG_SETTINGS",
                type: "NVARCHAR2(400)",
                maxLength: 400,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "NVARCHAR2(400)",
                oldMaxLength: 400,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "ABR_CFG_SETTINGS_U01",
                table: "ABR_CFG_SETTINGS",
                columns: new[] { "TENANTID", "MODULEID" },
                unique: true);
        }
    }
}
