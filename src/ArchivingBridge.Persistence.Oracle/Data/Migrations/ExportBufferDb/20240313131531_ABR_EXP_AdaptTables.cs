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
            migrationBuilder.DropUniqueConstraint("PK_ABR_EXP_TRANSACTIONS", "OLD_ABR_EXP_TRANSACTIONS");
            migrationBuilder.DropForeignKey("FK_ExBufferTrx_ExBuffer", "OLD_ABR_EXP_TRANSACTIONS");
                                             
          // migrationBuilder.DropIndex("PK_ABR_EXP_TRANSACTIONS");

            migrationBuilder.RenameTable("ABR_EXP_BUFFER", newName: "OLD_ABR_EXP_BUFFER");
            migrationBuilder.DropUniqueConstraint("PK_ABR_EXP_BUFFER", "OLD_ABR_EXP_BUFFER");
            migrationBuilder.DropForeignKey("FK_ExportBuffer_Bundles", "OLD_ABR_EXP_BUFFER");
           // migrationBuilder.DropIndex("PK_ABR_EXP_BUFFER");
            migrationBuilder.DropIndex("IX_ABR_EXP_BUFFER_BundleId");

            migrationBuilder.RenameTable("ABR_EXP_BUNDLE", newName: "OLD_ABR_EXP_BUNDLE");
            migrationBuilder.DropUniqueConstraint("PK_ABR_EXP_BUNDLE", "OLD_ABR_EXP_BUNDLE");
            //migrationBuilder.DropIndex("PK_ABR_EXP_BUNDLE");
          }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
