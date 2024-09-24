using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Migrations.ConfigSettingDb
{
    /// <inheritdoc />
    public partial class AddRouteParams : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ROUTEPARAMS",
                table: "ABR_CFG_SETTINGS",
                type: "NVARCHAR2(400)",
                maxLength: 400,
                nullable: true,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ROUTEPARAMS",
                table: "ABR_CFG_SETTINGS");
        }
    }
}
