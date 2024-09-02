using Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using Bosch.Nexeed.ArchivingBridge.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using Moq;

namespace ArchivingBridge.Adapter.FileSystem.Test
{
  [TestClass]
  public class FileSystemAdapterTests
  {
    private Mock<ILogger<FileSystemAdapter>> _loggerMock = null!;
    private Mock<IMediator> _mediatorMock = null!;
    private Mock<ILoggerFactory> _loggerFactoryMock = null!;
    private FileSystemAdapter _fileSystemAdapter = null!;
    private Mock<IDelayProvider> _delayProviderMock = null!;

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger<FileSystemAdapter>>();
      _mediatorMock = new Mock<IMediator>();
      _loggerFactoryMock = new Mock<ILoggerFactory>();
      _delayProviderMock = new Mock<IDelayProvider>();
      _fileSystemAdapter = new FileSystemAdapter(_loggerMock.Object, _mediatorMock.Object, _delayProviderMock.Object);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Initialize_ShouldThrowArgumentException_WhenConfigIsNull()
    {
      // Act
      _fileSystemAdapter.Initialize(null).GetAwaiter().GetResult();
    }

    [TestMethod]
    public void ProcessRequest_ShouldEnqueueNotification()
    {
      // Arrange
      var notification = new ExportNotification { Identifier = Guid.NewGuid() };

      // Act
      var result = _fileSystemAdapter.ProcessRequest(notification);

      // Assert
      Assert.IsTrue(result.Result);
    }
}
}
