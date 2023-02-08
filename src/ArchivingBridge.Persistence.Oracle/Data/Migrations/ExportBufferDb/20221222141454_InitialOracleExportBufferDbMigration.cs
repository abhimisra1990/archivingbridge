using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Migrations.ExportBufferDb
{
    public partial class InitialOracleExportBufferDbMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ABR_EXP_BUNDLE",
                columns: table => new
                {
                    Identifier = table.Column<Guid>(type: "RAW(16)", nullable: false),
                    ConfigKey = table.Column<Guid>(type: "RAW(16)", nullable: false),
                    ProcState = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    LastChanged = table.Column<DateTimeOffset>(type: "TIMESTAMP(7) WITH TIME ZONE", nullable: false, defaultValueSql: "(CURRENT_TIMESTAMP)"),
                    DateCreated = table.Column<DateTimeOffset>(type: "TIMESTAMP(7) WITH TIME ZONE", nullable: false, defaultValueSql: "(CURRENT_TIMESTAMP)"),
                    CustomData = table.Column<string>(type: "NVARCHAR2(1024)", maxLength: 1024, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ABR_EXP_BUNDLE", x => x.Identifier);
                });

            migrationBuilder.CreateTable(
                name: "ABR_EXP_BUFFER",
                columns: table => new
                {
                    Identifier = table.Column<Guid>(type: "RAW(16)", nullable: false, defaultValueSql: "(sys_guid())"),
                    ConfigKey = table.Column<Guid>(type: "RAW(16)", nullable: false),
                    ContentId = table.Column<string>(type: "NVARCHAR2(80)", maxLength: 80, nullable: false),
                    ContentData = table.Column<byte[]>(type: "RAW(2000)", nullable: true),
                    ContentMetaInfo = table.Column<string>(type: "text(2000)", nullable: true),
                    ContentType = table.Column<string>(type: "NVARCHAR2(40)", maxLength: 40, nullable: false),
                    ContentHash = table.Column<string>(type: "NVARCHAR2(1024)", maxLength: 1024, nullable: true),
                    ArchivingState = table.Column<short>(type: "NUMBER(5)", nullable: false),
                    ArchivingDate = table.Column<DateTimeOffset>(type: "TIMESTAMP(7) WITH TIME ZONE", nullable: true),
                    LastChanged = table.Column<DateTimeOffset>(type: "TIMESTAMP(7) WITH TIME ZONE", nullable: false, defaultValueSql: "(CURRENT_TIMESTAMP)"),
                    RetryCount = table.Column<short>(type: "NUMBER(5)", nullable: true),
                    LastMessage = table.Column<string>(type: "NVARCHAR2(1024)", maxLength: 1024, nullable: true),
                    BundleId = table.Column<Guid>(type: "RAW(16)", nullable: true),
                    CustomData = table.Column<string>(type: "NVARCHAR2(1024)", maxLength: 1024, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ABR_EXP_BUFFER", x => x.Identifier);
                    table.ForeignKey(
                        name: "FK_ExportBuffer_Bundles",
                        column: x => x.BundleId,
                        principalTable: "ABR_EXP_BUNDLE",
                        principalColumn: "Identifier");
                });

            migrationBuilder.CreateTable(
                name: "ABR_EXP_TRANSACTIONS",
                columns: table => new
                {
                    ExportItemId = table.Column<Guid>(type: "RAW(16)", nullable: false),
                    CreatedDate = table.Column<DateTimeOffset>(type: "TIMESTAMP(7) WITH TIME ZONE", nullable: false, defaultValueSql: "(CURRENT_TIMESTAMP)"),
                    InstanceId = table.Column<string>(type: "NVARCHAR2(80)", maxLength: 80, nullable: true)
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

            migrationBuilder.CreateIndex(
                name: "IX_ABR_EXP_BUFFER_BundleId",
                table: "ABR_EXP_BUFFER",
                column: "BundleId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ABR_EXP_TRANSACTIONS");

            migrationBuilder.DropTable(
                name: "ABR_EXP_BUFFER");

            migrationBuilder.DropTable(
                name: "ABR_EXP_BUNDLE");
        }
    }
}
