using System;
using System.Diagnostics.Metrics;
using System.Text;
using Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Config;
using Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Extensions;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Migrations.ExportBufferDb
{
  public partial class InitialOracleExportBufferDbMigration : Migration
  {
    private const string TableNameBundle = "ABR_EXP_BUNDLE";
    private const string TableNameBuffer = "ABR_EXP_BUFFER";
    private const string TableNameTransaction = "ABR_EXP_TRANSACTIONS";

    protected override void Up(MigrationBuilder migrationBuilder)
    {
      // ABR_EXP_BUNDLE Table
      migrationBuilder.Sql(CreateBundleTable());

      //  ABR_EXP_BUNDLE PK
      StringBuilder pkBundleBuilder = new StringBuilder();
      pkBundleBuilder.Append("ALTER TABLE " + TableNameBundle + "\r\n\r\n" +
                                  "  ADD CONSTRAINT " + TableNameBundle + "_PK PRIMARY KEY (IDENTIFIER)\r\n\r\n" +
                                  "  USING INDEX \r\n\r\n");
      pkBundleBuilder.AppendTableSpace(DatabaseCreationContext.TableSpaceName);
      migrationBuilder.Sql(pkBundleBuilder.ToString());


      // ABR_EXP_BUFFER Table
      migrationBuilder.Sql(CreateBufferTable());

      // ABR_EXP_BUFFER PK
      StringBuilder pkBufferBuilder = new StringBuilder();
      pkBufferBuilder.Append("ALTER TABLE " + TableNameBuffer + "\r\n\r\n" +
                             "  ADD CONSTRAINT " + TableNameBuffer + "_PK PRIMARY KEY (IDENTIFIER)\r\n\r\n" +
                             "  USING INDEX \r\n\r\n");
      pkBufferBuilder.AppendTableSpace(DatabaseCreationContext.TableSpaceName);
      migrationBuilder.Sql(pkBufferBuilder.ToString());
      // TODO MAX Extend

      // ABR_EXP_BUFFER FK
      StringBuilder fkBufferBuilder = new StringBuilder();
      fkBufferBuilder.Append("ALTER TABLE " + TableNameBuffer + "\r\n\r\n" +
                             "  ADD CONSTRAINT " + TableNameBuffer + "_FK01 FOREIGN KEY (BUNDLEID)\r\n\r\n" +
                             "  REFERENCES " + TableNameBundle + "(IDENTIFIER)\r\n\r\n");
      fkBufferBuilder.AppendTableSpace(DatabaseCreationContext.TableSpaceName);
      migrationBuilder.Sql(fkBufferBuilder.ToString());
      // TODO 	on delete cascade'; ?

      // ABR_EXP_BUFFER Additional Index
      StringBuilder ixBufferBuilder = new StringBuilder();
      ixBufferBuilder.Append("CREATE INDEX " + TableNameBuffer + "_I01 ");
      ixBufferBuilder.Append("ON " + TableNameBuffer + "(BUNDLEID)");
      ixBufferBuilder.AppendDefaultBlockStorageParameter();
      migrationBuilder.Sql(ixBufferBuilder.ToString());


      // ABR_EXP_TRANSACTIONS Table
      migrationBuilder.Sql(CreateTransactionTable());

      // ABR_EXP_TRANSACTIONS PK
      StringBuilder pkTransactionBuilder = new StringBuilder();
      pkTransactionBuilder.Append("ALTER TABLE " + TableNameTransaction + "\r\n\r\n" +
                                  "  ADD CONSTRAINT " + TableNameTransaction + "_PK PRIMARY KEY (EXPORTITEMID)\r\n\r\n" +
                                  "  USING INDEX \r\n\r\n");
      pkTransactionBuilder.AppendDefaultBlockStorageParameter();
      pkTransactionBuilder.AppendTableSpace(DatabaseCreationContext.TableSpaceName);
      migrationBuilder.Sql(pkTransactionBuilder.ToString());

      // ABR_EXP_TRANSACTIONS FK
      StringBuilder fkTransactionBuilder = new StringBuilder();
      fkTransactionBuilder.Append("ALTER TABLE " + TableNameTransaction + "\r\n\r\n" +
                                  "  ADD CONSTRAINT " + TableNameTransaction + "_FK01 FOREIGN KEY (EXPORTITEMID)\r\n\r\n" +
                                  "  REFERENCES " + TableNameBuffer + "(IDENTIFIER)\r\n\r\n");
      fkTransactionBuilder.AppendTableSpace(DatabaseCreationContext.TableSpaceName);
      migrationBuilder.Sql(fkTransactionBuilder.ToString());
      // TODO 	on delete cascade'; ?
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

    private string CreateBundleTable()
    {
      
      StringBuilder bundleTableBuilder = new StringBuilder();
      bundleTableBuilder.Append("Create table " + TableNameBundle + " (\r\n" +
                                  " IDENTIFIER             RAW(16) NOT NULL,\r\n" +
                                  " CONFIGKEY              RAW(16) NOT NULL,\r\n" +
                                  " PROCSTATE              NUMBER(5) NOT NULL,\r\n" +
                                  " CUSTOMDATA             NVARCHAR2(1024),\r\n" +
                                  " LASTCHANGED            TIMESTAMP(7) WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL,\r\n " +
                                  " DATACREATED            TIMESTAMP(7) WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL\r\n ");
      bundleTableBuilder.Append(")");

      bundleTableBuilder.AppendTableSpace(DatabaseCreationContext.TableSpaceName);
      
      return bundleTableBuilder.ToString();
    }

    private string CreateBufferTable()
    {

      StringBuilder bufferTableBuilder = new StringBuilder();
      bufferTableBuilder.Append("Create table " + TableNameBuffer + " (\r\n" +
                                  " IDENTIFIER             RAW(16) DEFAULT SYS_GUID() NOT NULL,\r\n" +
                                  " CONFIGKEY              RAW(16) NOT NULL,\r\n" +
                                  " CONTENTID              NVARCHAR2(80) NOT NULL,\r\n" +
                                  " CONTENTDATA            BLOB,\r\n" +
                                  " CONTENTMETAINFO        CLOB,\r\n" +
                                  " CONTENTTYPE            NVARCHAR2(40) NOT NULL,\r\n" +
                                  " CONTENTHASH            NVARCHAR2(1024),\r\n" +
                                  " ARCHIVINGSTATE         NUMBER(5) NOT NULL,\r\n" +
                                  " ARCHIVINGDATE          TIMESTAMP(7) WITH TIME ZONE,\r\n" +
                                  " LASTCHANGED            TIMESTAMP(7) WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL,\r\n " +
                                  " RETRYCOUNT             NUMBER(5),\r\n " +
                                  " LASTMESSAGE            NVARCHAR2(1024),\r\n " +
                                  " BUNDLEID               RAW(16),\r\n " +
                                  " CUSTOMDATA             NVARCHAR2(1024)\r\n ");
      bufferTableBuilder.Append(")");

      bufferTableBuilder.AppendTableSpace(DatabaseCreationContext.TableSpaceName);

      return bufferTableBuilder.ToString();
    }

    private string CreateTransactionTable()
    {
      StringBuilder transactionTableBuilder = new StringBuilder();
      transactionTableBuilder.Append("Create table " + TableNameTransaction + " (\r\n" +
                                  " EXPORTITEMID             RAW(16) NOT NULL,\r\n" +
                                  " INSTANCEID               NVARCHAR2(80),\r\n" +
                                  " CREATEDDATE              TIMESTAMP(7) WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP NOT NULL\r\n ");
      transactionTableBuilder.Append(")");

      transactionTableBuilder.AppendTableSpace(DatabaseCreationContext.TableSpaceName);

      return transactionTableBuilder.ToString();
    }
  }
}
