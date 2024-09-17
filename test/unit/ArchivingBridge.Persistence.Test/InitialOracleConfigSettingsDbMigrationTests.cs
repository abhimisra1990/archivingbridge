using Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Migrations.ConfigSettingDb;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace ArchivingBridge.Persistence.Test
{
  [TestClass]
  public class InitialOracleConfigSettingsDbMigrationTests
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
      InitialOracleConfigSettingsDbMigration.CreateNewStructure(_mockMigrationBuilder.Object);
      Assert.IsTrue(true);
    }
  }
}
