using Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Config;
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
          if (DatabaseCreationContext.MoveData)
          {
            migrationBuilder.RenameTable("ABR_EXP_TRANSACTIONS", newName: "OLD_ABR_EXP_TRANSACTIONS");
            migrationBuilder.DropUniqueConstraint("ABR_EXP_TRANSACTIONS_PK", "OLD_ABR_EXP_TRANSACTIONS");
            migrationBuilder.DropForeignKey("ABR_EXP_TRANSACTIONS_FK01", "OLD_ABR_EXP_TRANSACTIONS");
            migrationBuilder.DropIndex("ABR_EXP_TRANSACTIONS_PK");
            migrationBuilder.DropIndex("ABR_EXP_TRANSACTIONS_PK");

            migrationBuilder.RenameTable("ABR_EXP_BUFFER", newName: "OLD_ABR_EXP_BUFFER");
            migrationBuilder.DropUniqueConstraint("ABR_EXP_BUFFER_PK", "OLD_ABR_EXP_BUFFER");
            migrationBuilder.DropForeignKey("ABR_EXP_BUFFER_FK01", "OLD_ABR_EXP_BUFFER");
            migrationBuilder.DropIndex("ABR_EXP_BUFFER_PK");

            migrationBuilder.RenameTable("ABR_EXP_BUNDLE", newName: "OLD_ABR_EXP_BUNDLE");
            migrationBuilder.DropUniqueConstraint("ABR_EXP_BUNDLE_PK", "OLD_ABR_EXP_BUNDLE");
            migrationBuilder.DropIndex("ABR_EXP_BUNDLE_PK");
          }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
