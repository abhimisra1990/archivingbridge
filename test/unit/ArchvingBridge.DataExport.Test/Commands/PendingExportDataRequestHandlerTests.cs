using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.DataExport.Commands;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Test.Commands
{
  [TestClass]
  public class PendingExportDataRequestHandlerTests
  {
    private Mock<ILogger<PendingExportDataRequestHandler>> _loggerMock = null!;
    private Mock<IServiceScopeFactory> _serviceScopeFactoryMock = null!;
    private Mock<IServiceScope> _serviceScopeMock = null!;
    private Mock<IServiceProvider> _serviceProviderMock = null!;
    private Mock<IExportBufferRepo> _exportBufferRepoMock = null!;
    private PendingExportDataRequestHandler _handler = null!;
    private PendingExportDataRequest _testRequest = null!;

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger<PendingExportDataRequestHandler>>();
      _serviceScopeFactoryMock = new Mock<IServiceScopeFactory>();
      _serviceScopeMock = new Mock<IServiceScope>();
      _serviceProviderMock = new Mock<IServiceProvider>();
      _exportBufferRepoMock = new Mock<IExportBufferRepo>();

      _serviceScopeFactoryMock.Setup(f => f.CreateScope()).Returns(_serviceScopeMock.Object);
      _serviceScopeMock.Setup(s => s.ServiceProvider).Returns(_serviceProviderMock.Object);
      _serviceProviderMock.Setup(p => p.GetService(typeof(IExportBufferRepo))).Returns(_exportBufferRepoMock.Object);

      _handler = new PendingExportDataRequestHandler(_loggerMock.Object, _serviceScopeFactoryMock.Object);

      _testRequest = new PendingExportDataRequest { ConfigKey = new Guid(), MinAge = 1 };
    }

    [TestMethod]
    public void Constructor_ShouldInitialize_WhenParametersAreValid()
    {
      // Act
      var handler = new PendingExportDataRequestHandler(_loggerMock.Object, _serviceScopeFactoryMock.Object);

      // Assert
      Assert.IsNotNull(handler);
    }

    [TestMethod]
    public async Task Handle_ShouldReturnExportDataRecords_WhenRequestIsValid()
    {
      // Arrange
      var expectedRecords = new List<ExportDataRecord> { new ExportDataRecord() };
      _exportBufferRepoMock.Setup(repo => repo.GetPendingBufferItems(_testRequest.ConfigKey, _testRequest.MinAge)).ReturnsAsync(expectedRecords);

      // Act
      var result = await _handler.Handle(_testRequest, CancellationToken.None);

      // Assert
      Assert.AreEqual(expectedRecords, result);
    }

    [TestMethod]
    public async Task Handle_ShouldLogErrorAndReturnNull_WhenExceptionIsThrown()
    {
      // Arrange
      _exportBufferRepoMock.Setup(repo => repo.GetPendingBufferItems(_testRequest.ConfigKey, _testRequest.MinAge)).ThrowsAsync(new Exception("Test exception"));

      // Act
      var result = await _handler.Handle(_testRequest, CancellationToken.None);

      // Assert
      Assert.IsNull(result);
    }
  }
}
