using System.Reflection;
using Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem;
using Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem.Shared.Configuration;
using Bosch.Nexeed.ArchivingBridge.Commands.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using Bosch.Nexeed.ArchivingBridge.Settings;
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

    [TestMethod]
    public void ProcessRecords_ShouldProcessRecords_WhenRecordExists()
    {
      // Arrange
      Type type = typeof(FileSystemAdapter);
      MethodInfo? method = type.GetMethod("ProcessRecords", BindingFlags.NonPublic | BindingFlags.Instance);
      IEnumerable<ExportDataRecord> testRecords = [new()];

      // Act
      method?.Invoke(_fileSystemAdapter, [testRecords]);
    }

    [TestMethod]
    public void ProcessRecords_ShouldReturn_WhenNoRecordExists()
    {
      // Arrange
      Type type = typeof(FileSystemAdapter);
      MethodInfo? method = type.GetMethod("ProcessRecords", BindingFlags.NonPublic | BindingFlags.Instance);
      IEnumerable<ExportDataRecord> testRecords = [];

      // Act
      method?.Invoke(_fileSystemAdapter, [testRecords]);
    }

    [TestMethod]
    public void SetExportDataItemsToPending_ShouldSetRecordToPending_WhenRecordExists()
    {
      // Arrange
      Type type = typeof(FileSystemAdapter);
      MethodInfo? method = type.GetMethod("SetExportDataItemsToPending", BindingFlags.NonPublic | BindingFlags.Instance);
      IEnumerable<ExportDataRecord> testRecords = [new()];

      // Act
      method?.Invoke(_fileSystemAdapter, [testRecords]);
    }

    [TestMethod]
    public void WorkOffQueue_ShouldNotRun_WhenRunningIsStopped()
    {
      // Arrange
      Type type = typeof(FileSystemAdapter);
      MethodInfo? method = type.GetMethod("WorkOffQueue", BindingFlags.NonPublic | BindingFlags.Instance);

      // Act
      method?.Invoke(_fileSystemAdapter, []);
    }

    [TestMethod]
    public void WorkOffQueue_ShouldRun_WhenRunningIsEnabled()
    {
      // Arrange
      Type type = typeof(FileSystemAdapter);
      FileSystemAdapter fileSystemAdapterWithRunningSetToTrue = new FileSystemAdapter(_loggerMock.Object, _mediatorMock.Object, _delayProviderMock.Object);
      MethodInfo? method = type.GetMethod("WorkOffQueue", BindingFlags.NonPublic | BindingFlags.Instance);
      typeof(FileSystemAdapter)?.GetField("_running", BindingFlags.NonPublic | BindingFlags.Instance)?.SetValue(fileSystemAdapterWithRunningSetToTrue, true);
       fileSystemAdapterWithRunningSetToTrue.ProcessRequest(new ExportNotification()).GetAwaiter().GetResult();
      
      // Arranging _running to end after some time.
      Task.Run(() =>
      {
        Thread.Sleep(80000);
        typeof(FileSystemAdapter)?.GetField("_running", BindingFlags.NonPublic | BindingFlags.Instance)?.SetValue(fileSystemAdapterWithRunningSetToTrue, false);
      });
      
      // Act
      method?.Invoke(fileSystemAdapterWithRunningSetToTrue, []);
    }
  }
}
