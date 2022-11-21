using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bosch.Nexeed.ArchivingBridge.Persistence.SqlServer.Data.Migrations.ExportBufferDb
{
    public partial class InitialSqlServerExportBufferDbMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ABR_EXP_BUFFER",
                columns: table => new
                {
                    Identifier = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "(newid())"),
                    ConfigKey = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContentId = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ContentData = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    ContentMetaInfo = table.Column<string>(type: "text", nullable: true),
                    ContentHash = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    ArchivingState = table.Column<short>(type: "smallint", nullable: false),
                    ArchivingDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LastChanged = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "(getdate())"),
                    RetryCount = table.Column<short>(type: "smallint", nullable: true),
                    LastMessage = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ABR_EXP_BUFFER", x => x.Identifier);
                });

            migrationBuilder.CreateTable(
                name: "ABR_EXP_TRANSACTIONS",
                columns: table => new
                {
                    ExportItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "(getdate())"),
                    InstanceId = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ABR_EXP_TRANSACTIONS", x => x.ExportItemId);
                    table.ForeignKey(
                        name: "FK_ExportBufferTrx_ExportBuffer",
                        column: x => x.ExportItemId,
                        principalTable: "ABR_EXP_BUFFER",
                        principalColumn: "Identifier");
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ABR_EXP_TRANSACTIONS");

            migrationBuilder.DropTable(
                name: "ABR_EXP_BUFFER");
        }
    }
}
