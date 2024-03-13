using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Migrations.ExportBufferDb
{
    /// <inheritdoc />
    public partial class ABR_EXP_AdaptTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
          migrationBuilder.RenameTable("ABR_EXP_BUFFER", newName: "OLD_ABR_EXP_BUFFER");
          migrationBuilder.DropIndex("");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
