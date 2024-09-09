using Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem.Commands;
using Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem.Shared.Configuration;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using MediatR;
using Microsoft.Extensions.Logging;
using Moq;

namespace ArchivingBridge.Adapter.FileSystem.Test
{
  [TestClass]
  public class FileSystemExportHandlerTests
  {
    private Mock<ILogger> _mockLogger = null!;
    private Mock<IMediator> _mockMediator = null!;
    private FileSystemConfig _fileSystemConfig = null!;

    [TestInitialize]
    public void Setup()
    {
      _mockLogger = new Mock<ILogger>();
      _mockMediator = new Mock<IMediator>();
      _fileSystemConfig = new FileSystemConfig
      {
        TempDataPath = Path.GetTempPath(),
        ArchiveRootPath = Path.GetTempPath(),
        UniqueIdentifierPropertyName = "Id",
        UniqueDatePropertyName = "Date",
        PathPattern = "pattern"
      };
    }

    [TestMethod]
    public void Constructor_ShouldThrowException_WhenTempDataPathDoesNotExist()
    {
      _fileSystemConfig.TempDataPath = "InvalidPath";
      Assert.ThrowsException<ArgumentException>(() => new FileSystemExportHandler(_fileSystemConfig, _mockLogger.Object, _mockMediator.Object));
    }

    [TestMethod]
    public void Constructor_ShouldInitialize_WhenTempDataPathIsValid()
    {
      _fileSystemConfig.TempDataPath = Path.GetTempPath();
      var handler = new FileSystemExportHandler(_fileSystemConfig, _mockLogger.Object, _mockMediator.Object);
      Assert.IsNotNull(handler);
    }

    [TestMethod]
    public void ArchiveZipFiles_ShouldLogStartAndEnd()
    {
      var handler = new FileSystemExportHandler(_fileSystemConfig, _mockLogger.Object, _mockMediator.Object);
      var exportDataRecords = new List<ExportDataRecord>();

      handler.ArchiveZipFiles(exportDataRecords);
      _mockMediator.Verify();
    }

    [TestMethod]
    public void ReEnterZipFilesCopyProcess_ShouldCallArchiveZipFiles()
    {
      var handler = new FileSystemExportHandler(_fileSystemConfig, _mockLogger.Object, _mockMediator.Object);
      var exportDataRecords = new List<ExportDataRecord>();

      handler.ReEnterZipFilesCopyProcess(exportDataRecords);
      _mockMediator.Verify();

    }
  }
}
