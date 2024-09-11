using Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler;
using Moq;

namespace ArchivingBridge.Adapter.ProductionArchive.RestoreHandler.Test;

[TestClass]
public class RestoreHandlerTests
{
  private Mock<Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.RestoreHandler> mockRestoreHandler;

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

    mockRestoreHandler = new Mock<Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.RestoreHandler>(systemKey, restoreOptions, listDocId, ixarRestorePoint, ixarArchiveName) { CallBase = true };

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

  //[TestMethod]
  //public void GetFileFromUrl_XMLFileReturnsNull()
  //{
  //  string testDocId = "docId1";
  //  string compId = "file.xml";
  //  byte[] xmlFile = InvokeGetFileFromUrl(testDocId, compId); // Call the method directly using reflection

  //  Assert.IsNull(xmlFile);
  //}

  //private byte[]? InvokeGetFileFromUrl(string docId, string compId)
  //{
  //  var getFileMethod = typeof(Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.RestoreHandler)
  //      .GetMethod("GetFileFromUrl", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

  //  var parameters = new object[] { "http://example.com", "someArchive", docId, compId };
  //  return (byte[]?)getFileMethod?.Invoke(mockRestoreHandler.Object, parameters);
  //}

}
