using Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem.Extensions;
using Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem.Shared.Configuration;

namespace ArchivingBridge.Adapter.FileSystem.Test
{
  [TestClass]
  public class FileSystemExtensionsTest
  {
    private static FileSystemConfig _fileSystemConfigCorrect = new FileSystemConfig
    {
      ArchiveRootPath = "/mnt/nas1",
      TempDataPath = "/mnt/temp_data",
      ExportWorkers = 1,
      Name = "filesystem",
      PathPattern = "{year(progress_date)}/{month(progress_date)}/{day(progress_date)}/{hour(progress_date)}",
      UniqueIdentifierPropertyName = "uniquepart_id",
      UniqueDatePropertyName = "progress_date"
    };

    [ClassInitialize]
    public static void ClassInitialize(TestContext context)
    { }

    [TestMethod]
    public void GetJsonAttributeNamePositiveTest1()
    {
      // Arrange
      var fileSystemConfig = _fileSystemConfigCorrect;

      // Act
      var jsonAttributeName = fileSystemConfig.GetType().GetJsonAttributeName(nameof(fileSystemConfig.UniqueIdentifierPropertyName));

      // Assert
      Assert.AreEqual(jsonAttributeName, "uniqueIdentifierPropertyName");
    }

    [TestMethod]
    public void GetJsonAttributeNamePositiveTest2()
    {
      // Arrange
      var fileSystemConfig = _fileSystemConfigCorrect;

      // Act
      var jsonAttributeName = fileSystemConfig.GetType().GetJsonAttributeName(nameof(fileSystemConfig.PathPattern));

      // Assert
      Assert.AreEqual(jsonAttributeName, "pathPattern");
    }

    [TestMethod]
    public void GetJsonAttributeNameNegativeTest1()
    {
      // Arrange
      var fileSystemConfig = _fileSystemConfigCorrect;

      // Act
      var jsonAttributeName = fileSystemConfig.GetType().GetJsonAttributeName("NonExistent");

      // Assert
      Assert.AreEqual(jsonAttributeName, null);
    }
  }
}
