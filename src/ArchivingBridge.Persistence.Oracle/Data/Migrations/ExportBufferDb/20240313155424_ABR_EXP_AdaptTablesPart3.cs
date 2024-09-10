using System.Diagnostics.CodeAnalysis;
using Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Config;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Migrations.ExportBufferDb
{
  [ExcludeFromCodeCoverage]
  /// <inheritdoc />
  public partial class ABR_EXP_AdaptTablesPart3 : Migration
  {
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
      if (DatabaseCreationContext.MoveData)
      {
        // 4. Drop old
        migrationBuilder.DropTable("OLD_ABR_EXP_TRANSACTIONS");
        migrationBuilder.DropTable("OLD_ABR_EXP_BUFFER");
        migrationBuilder.DropTable("OLD_ABR_EXP_BUNDLE");
      }
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
      // nothing to do!
    }
  }
}
