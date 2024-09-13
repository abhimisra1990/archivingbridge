using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.DataExport.Commands;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Test.Commands
{
  [TestClass]
  public class ExportBundleUpdateHandlerTests
  {
    private Mock<ILogger<ExportBundleUpdateHandler>> _loggerMock = null!;
    private Mock<IServiceScopeFactory> _serviceScopeFactoryMock = null!;
    private Mock<IServiceScope> _serviceScopeMock = null!;
    private Mock<IServiceProvider> _serviceProviderMock = null!;
    private Mock<IExportBufferRepo> _exportBufferRepoMock = null!;
    private ExportBundleUpdateHandler _handler = null!;
    private ExportBundleUpdate _testRequest = null!;

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger<ExportBundleUpdateHandler>>();
      _serviceScopeFactoryMock = new Mock<IServiceScopeFactory>();
      _serviceScopeMock = new Mock<IServiceScope>();
      _serviceProviderMock = new Mock<IServiceProvider>();
      _exportBufferRepoMock = new Mock<IExportBufferRepo>();

      _serviceScopeFactoryMock.Setup(f => f.CreateScope()).Returns(_serviceScopeMock.Object);
      _serviceScopeMock.Setup(s => s.ServiceProvider).Returns(_serviceProviderMock.Object);
      _serviceProviderMock.Setup(p => p.GetService(typeof(IExportBufferRepo))).Returns(_exportBufferRepoMock.Object);

      _handler = new ExportBundleUpdateHandler(_loggerMock.Object, _serviceScopeFactoryMock.Object);

      _testRequest = new ExportBundleUpdate
      {
        Identifier = Guid.NewGuid(),
        State = Model.Export.ExportBundleState.Initial,
        BufferItems = new List<Guid> { Guid.NewGuid() },
        CustomData = "TestData"
      };
    }

    [TestMethod]
    public void Constructor_ShouldInitialize_WhenParametersAreValid()
    {
      // Act
      var handler = new ExportBundleUpdateHandler(_loggerMock.Object, _serviceScopeFactoryMock.Object);

      // Assert
      Assert.IsNotNull(handler);
    }

    [TestMethod]
    public async Task Handle_ShouldReturnTrue_WhenRequestIsValid()
    {
      // Arrange
      _exportBufferRepoMock.Setup(repo => repo.UpdateBundle(_testRequest.Identifier, _testRequest.State, _testRequest.BufferItems, _testRequest.CustomData)).ReturnsAsync(true);

      // Act
      var result = await _handler.Handle(_testRequest, CancellationToken.None);

      // Assert
      Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task Handle_ShouldLogErrorAndReturnFalse_WhenExceptionIsThrown()
    {
      // Arrange
      _exportBufferRepoMock.Setup(repo => repo.UpdateBundle(_testRequest.Identifier, _testRequest.State, _testRequest.BufferItems, _testRequest.CustomData)).ThrowsAsync(new Exception("Test exception"));

      // Act
      var result = await _handler.Handle(_testRequest, CancellationToken.None);

      // Assert
      Assert.IsFalse(result);
    }
  }
}
