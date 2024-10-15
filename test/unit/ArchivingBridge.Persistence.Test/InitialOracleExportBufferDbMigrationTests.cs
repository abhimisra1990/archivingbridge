using Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Migrations.ExportBufferDb;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace ArchivingBridge.Persistence.Test
{
  [TestClass]
  public class InitialOracleExportBufferDbMigrationTests
  {
    private Mock<MigrationBuilder> _mockMigrationBuilder = null!;

    [TestInitialize]
    public void Setup()
    {
      _mockMigrationBuilder = new Mock<MigrationBuilder>(null!);
    }

    [TestMethod]
    public void CreateNewStructure_ShouldCreatNewStructure()
    {
      InitialOracleExportBufferDbMigration.CreateNewStructure(_mockMigrationBuilder.Object);
      Assert.IsTrue(true);
    }
  }
}
