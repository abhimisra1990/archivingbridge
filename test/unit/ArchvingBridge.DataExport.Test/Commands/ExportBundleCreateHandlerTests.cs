using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.DataExport.Commands;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Test.Commands
{
  [TestClass]
  public class ExportBundleCreateHandlerTests
  {
    private Mock<ILogger<ExportBundleCreateHandler>> _loggerMock = null!;
    private Mock<IServiceScopeFactory> _serviceScopeFactoryMock = null!;
    private Mock<IServiceScope> _serviceScopeMock = null!;
    private Mock<IServiceProvider> _serviceProviderMock = null!;
    private Mock<IExportBufferRepo> _exportBufferRepoMock = null!;
    private ExportBundleCreateHandler _handler = null!;
    private ExportBundleCreate _testRequest = null!;

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger<ExportBundleCreateHandler>>();
      _serviceScopeFactoryMock = new Mock<IServiceScopeFactory>();
      _serviceScopeMock = new Mock<IServiceScope>();
      _serviceProviderMock = new Mock<IServiceProvider>();
      _exportBufferRepoMock = new Mock<IExportBufferRepo>();

      _serviceScopeFactoryMock.Setup(f => f.CreateScope()).Returns(_serviceScopeMock.Object);
      _serviceScopeMock.Setup(s => s.ServiceProvider).Returns(_serviceProviderMock.Object);
      _serviceProviderMock.Setup(p => p.GetService(typeof(IExportBufferRepo))).Returns(_exportBufferRepoMock.Object);

      _handler = new ExportBundleCreateHandler(_loggerMock.Object, _serviceScopeFactoryMock.Object);

      _testRequest = new ExportBundleCreate
      {
        Identifier = Guid.NewGuid(),
        ConfigKey = Guid.NewGuid(),
        State = Model.Export.ExportBundleState.Initial,
        BufferItems = new List<Guid> { Guid.NewGuid() },
        CustomData = "TestData"
      };
    }

    [TestMethod]
    public void Constructor_ShouldInitialize_WhenParametersAreValid()
    {
      // Act
      var handler = new ExportBundleCreateHandler(_loggerMock.Object, _serviceScopeFactoryMock.Object);

      // Assert
      Assert.IsNotNull(handler);
    }

    [TestMethod]
    public async Task Handle_ShouldReturnGuid_WhenRequestIsValid()
    {
      // Arrange
      var expectedGuid = Guid.NewGuid();
      _exportBufferRepoMock.Setup(repo => repo.CreateBundle(_testRequest.Identifier, _testRequest.ConfigKey, _testRequest.State, _testRequest.BufferItems, _testRequest.CustomData)).ReturnsAsync(expectedGuid);

      // Act
      var result = await _handler.Handle(_testRequest, CancellationToken.None);

      // Assert
      Assert.AreEqual(expectedGuid, result);
    }

    [TestMethod]
    public async Task Handle_ShouldLogErrorAndReturnEmptyGuid_WhenExceptionIsThrown()
    {
      // Arrange
      _exportBufferRepoMock.Setup(repo => repo.CreateBundle(_testRequest.Identifier, _testRequest.ConfigKey, _testRequest.State, _testRequest.BufferItems, _testRequest.CustomData)).ThrowsAsync(new Exception("Test exception"));

      // Act
      var result = await _handler.Handle(_testRequest, CancellationToken.None);

      // Assert
      Assert.AreEqual(Guid.Empty, result);
    }
  }
}
