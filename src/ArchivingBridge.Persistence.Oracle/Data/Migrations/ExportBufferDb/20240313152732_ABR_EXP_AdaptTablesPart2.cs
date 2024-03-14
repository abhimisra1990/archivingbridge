using System.Reflection;
using Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Config;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Migrations.ExportBufferDb
{
    /// <inheritdoc />
    public partial class ABR_EXP_AdaptTablesPart2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
          if (DatabaseCreationContext.MoveData)
          {
            // 2. Create new tables
            InitialOracleExportBufferDbMigration.CreateNewStructure(migrationBuilder);

            // 3. Move data
            var sqlScript = LoadSqlScripts();
            sqlScript.ForEach(script => migrationBuilder.Sql(script));
          }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }

        public static List<string> LoadSqlScripts()
        {
          // Read from assemby.
          var assembly = Assembly.GetExecutingAssembly();
          var files = assembly.GetManifestResourceNames().Where(t =>
              t.StartsWith(
                "Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Migrations.Sql.AdaptTables."))
            .OrderBy(t => t).ToList();

          return files.Select(s =>
          {
            var stream = assembly.GetManifestResourceStream(s);
            using (StreamReader reader = new StreamReader(stream))
            {
              return reader.ReadToEnd();
            }
          }).ToList();
        }
  }
}
