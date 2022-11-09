using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bosch.Nexeed.ArchivingBridge.Persistence.SqlServer.Data.Migrations.ImportBufferDb
{
    public partial class InitialSqlServerImportBufferDbMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ABR_IMP_ORDERS",
                columns: table => new
                {
                    Identifier = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    OrderState = table.Column<short>(type: "smallint", nullable: false),
                    LastChanged = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ABR_IMP_ORDERS", x => x.Identifier);
                });

            migrationBuilder.CreateTable(
                name: "ABR_IMP_BUFFER",
                columns: table => new
                {
                    Identifier = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RecordId = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    ContentData = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    ContentHash = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true),
                    ImportState = table.Column<short>(type: "smallint", nullable: false),
                    ImportDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LastChanged = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "(getdate())"),
                    LastMessage = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ABR_IMP_BUFFER", x => x.Identifier);
                    table.ForeignKey(
                        name: "FK_ImportBuffer_ImportOrders",
                        column: x => x.OrderId,
                        principalTable: "ABR_IMP_ORDERS",
                        principalColumn: "Identifier");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ABR_IMP_BUFFER_OrderId",
                table: "ABR_IMP_BUFFER",
                column: "OrderId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ABR_IMP_BUFFER");

            migrationBuilder.DropTable(
                name: "ABR_IMP_ORDERS");
        }
    }
}
