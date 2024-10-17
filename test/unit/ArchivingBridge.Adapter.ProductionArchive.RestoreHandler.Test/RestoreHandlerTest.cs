using Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler;
using Microsoft.Extensions.Logging;
using Moq;

namespace ArchivingBridge.Adapter.ProductionArchive.RestoreHandler.Test;

[TestClass]
public class RestoreHandlerTests
{
  private Mock<Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.RestoreHandler> mockRestoreHandler = null!;
  private Mock<ILogger> mockLogger = null!;

  [TestInitialize]

  public void Setup()
  {
    string systemKey = "systemKey";
    RestoreOptions restoreOptions = new RestoreOptions();
    restoreOptions.ProcessedPath = "import/path";
    restoreOptions.ImportPath = "import";

    List<string> listDocId = new List<string> { "docId1", "docId2" };
    string ixarRestorePoint = "http://example.com";
    string ixarArchiveName = "someArchive";
    mockLogger = new Mock<ILogger>();

    mockRestoreHandler = new Mock<Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.RestoreHandler>(mockLogger.Object, systemKey, restoreOptions, listDocId, ixarRestorePoint, ixarArchiveName) { CallBase = true };

  }

  [TestMethod]
  public void ExecuteProductionArchiveRestore_ShouldProcessXmlFile()
  {
    // Mocking the OnRestorePart event with the correct delegate signature
    mockRestoreHandler.Object.OnRestorePart += (sender, e) =>
    {
      // Assert the values in RestorePartDataEventArgs
      Assert.AreEqual("systemKey", e.SystemKey);
      Assert.AreEqual("file.xml", e.FileName);
      Assert.AreEqual("some mock content", e.InputStream); // Replace with expected input stream
    };

    // Act
    mockRestoreHandler.Object.ExecuteProductionArchiveRestore();

  }
}
