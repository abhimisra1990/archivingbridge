using Bosch.Nexeed.ArchivingBridge.Adapter.Shared.Model;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace ArchivingBridge.Adapter.Shared.Test
{
  [TestClass]
  public class ArchivingItemTests
  {
    [TestMethod]
    public void Constructor_ShouldInitializePropertiesCorrectly_WithIdentifierDocIdAndArchiveName()
    {
      var identifier = "test-identifier";
      var docId = "test-doc-id";
      var archiveName = "test-archive.zip";
      var uniqueDateName = "test-date";

      var item = new ArchivingItem(new Mock<ILogger>().Object, identifier, docId, archiveName, uniqueDateName);

      Assert.AreEqual(identifier, item.Identifier);
      Assert.AreEqual(docId, item.DocId);
      Assert.AreEqual(archiveName, item.ArchiveName);
      Assert.AreEqual(uniqueDateName, item.UniqueDateName);
    }
  }
}
