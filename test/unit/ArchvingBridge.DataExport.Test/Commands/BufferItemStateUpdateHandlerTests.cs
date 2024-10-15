using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.DataExport.Commands;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Test.Commands
{
  [TestClass]
  public class BufferItemStateUpdateHandlerTests
  {
    private Mock<ILogger<BufferItemStateUpdateHandler>> _loggerMock = null!;
    private Mock<IServiceScopeFactory> _serviceScopeFactoryMock = null!;
    private Mock<IServiceScope> _serviceScopeMock = null!;
    private Mock<IServiceProvider> _serviceProviderMock = null!;
    private Mock<IExportBufferRepo> _exportBufferRepoMock = null!;
    private BufferItemStateUpdateHandler _handler = null!;
    private BufferItemStateUpdate _testRequest = null!;

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger<BufferItemStateUpdateHandler>>();
      _serviceScopeFactoryMock = new Mock<IServiceScopeFactory>();
      _serviceScopeMock = new Mock<IServiceScope>();
      _serviceProviderMock = new Mock<IServiceProvider>();
      _exportBufferRepoMock = new Mock<IExportBufferRepo>();

      _serviceScopeFactoryMock.Setup(f => f.CreateScope()).Returns(_serviceScopeMock.Object);
      _serviceScopeMock.Setup(s => s.ServiceProvider).Returns(_serviceProviderMock.Object);
      _serviceProviderMock.Setup(p => p.GetService(typeof(IExportBufferRepo))).Returns(_exportBufferRepoMock.Object);

      _handler = new BufferItemStateUpdateHandler(_loggerMock.Object, _serviceScopeFactoryMock.Object);

      _testRequest = new BufferItemStateUpdate
      {
        Identifier = Guid.NewGuid(),
        ArchivingState = Model.Export.ExportState.Committed,
        Message = "Test message",
        CustomData = "Test data",
        BundleId = Guid.NewGuid()
      };
    }

    [TestMethod]
    public void Constructor_ShouldInitialize_WhenParametersAreValid()
    {
      // Act
      var handler = new BufferItemStateUpdateHandler(_loggerMock.Object, _serviceScopeFactoryMock.Object);

      // Assert
      Assert.IsNotNull(handler);
    }

    [TestMethod]
    public async Task Handle_ShouldReturnTrue_WhenRequestIsValid()
    {
      // Arrange
      _exportBufferRepoMock.Setup(repo => repo.UpdateState(_testRequest.Identifier, _testRequest.ArchivingState, _testRequest.Message, _testRequest.CustomData, _testRequest.BundleId)).ReturnsAsync(true);

      // Act
      var result = await _handler.Handle(_testRequest, CancellationToken.None);

      // Assert
      Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task Handle_ShouldReturnFalse_WhenRequestIsInvalid()
    {
      // Arrange
      _exportBufferRepoMock.Setup(repo => repo.UpdateState(_testRequest.Identifier, _testRequest.ArchivingState, _testRequest.Message, _testRequest.CustomData, _testRequest.BundleId)).ReturnsAsync(false);

      // Act
      var result = await _handler.Handle(_testRequest, CancellationToken.None);

      // Assert
      Assert.IsFalse(result);
    }

    [TestMethod]
    public async Task Handle_ShouldLogErrorAndReturnFalse_WhenExceptionIsThrown()
    {
      // Arrange
      _exportBufferRepoMock.Setup(repo => repo.UpdateState(_testRequest.Identifier, _testRequest.ArchivingState, _testRequest.Message, _testRequest.CustomData, _testRequest.BundleId)).ThrowsAsync(new Exception("Test exception"));

      // Act
      var result = await _handler.Handle(_testRequest, CancellationToken.None);

      // Assert
      Assert.IsFalse(result);
    }
  }
}
