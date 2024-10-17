using System.IO.Compression;
using System.Text;
using Bosch.Nexeed.ArchivingBridge.Adapter.ZipFileHandler.Model;
using Microsoft.Extensions.Logging;
using Moq;

namespace ArchivingBridge.Adapter.ZipFileHandler.Test
{
  [TestClass]
  public class ZipMetadataTests
  {
    private Mock<ILogger> _loggerMock = null!;

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger>();
    }

    [TestMethod]
    public void Constructor_ShouldInitializePropertiesCorrectly()
    {
      var archiveName = "test.zip";
      var zipData = CreateZipArchive(new[] { "test.xml" });

      var zipMetadata = new ZipMetadata(_loggerMock.Object, archiveName, zipData);

      Assert.IsNotNull(zipMetadata.ZipArchive);
      Assert.IsNotNull(zipMetadata.XmlFileEntry);
      Assert.AreEqual(archiveName, zipMetadata.ArchiveName);
      Assert.AreEqual(zipData, zipMetadata.ZipData);
    }

    [TestMethod]
    public void IsSuccessfullyCreated_ShouldReturnTrue_WhenZipArchiveAndXmlFileEntryAreNotNull()
    {
      var archiveName = "test.zip";
      var zipData = CreateZipArchive(new[] { "test.xml" });

      var zipMetadata = new ZipMetadata(_loggerMock.Object, archiveName, zipData);

      Assert.IsTrue(zipMetadata.IsSuccessfullyCreated());
    }

    [TestMethod]
    public void IsSuccessfullyCreated_ShouldReturnFalse_WhenXmlFileEntryIsNull()
    {
      var archiveName = "test.zip";
      var zipData = CreateZipArchive(new[] { "test.txt" });

      var zipMetadata = new ZipMetadata(_loggerMock.Object, archiveName, zipData);

      Assert.IsFalse(zipMetadata.IsSuccessfullyCreated());
    }

    private byte[] CreateZipArchive(string[] fileNames)
    {
      using (var memoryStream = new MemoryStream())
      {
        using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
        {
          foreach (var fileName in fileNames)
          {
            var entry = archive.CreateEntry(fileName);
            using (var entryStream = entry.Open())
            using (var streamWriter = new StreamWriter(entryStream, Encoding.UTF8))
            {
              streamWriter.Write("Test content");
            }
          }
        }
        return memoryStream.ToArray();
      }
    }
  }
}
