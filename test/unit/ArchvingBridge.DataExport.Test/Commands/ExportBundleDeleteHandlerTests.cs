using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Configuration;
using Bosch.Nexeed.ArchivingBridge.DataExport.Commands;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Test.Commands
{
  [TestClass]
  public class ExportBundleDeleteHandlerTests
  {
    private Mock<ILogger<ExportBundleDeleteHandler>> _loggerMock = null!;
    private Mock<IServiceScopeFactory> _serviceScopeFactoryMock = null!;
    private Mock<IServiceScope> _serviceScopeMock = null!;
    private Mock<IServiceProvider> _serviceProviderMock = null!;
    private Mock<IExportBufferRepo> _exportBufferRepoMock = null!;
    private Mock<IOptions<RuntimeConfig>> _optionsMock = null!;
    private ExportBundleDeleteHandler _handler = null!;
    private ExportBundleDelete _testRequest = null!;

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger<ExportBundleDeleteHandler>>();
      _serviceScopeFactoryMock = new Mock<IServiceScopeFactory>();
      _serviceScopeMock = new Mock<IServiceScope>();
      _serviceProviderMock = new Mock<IServiceProvider>();
      _exportBufferRepoMock = new Mock<IExportBufferRepo>();
      _optionsMock = new Mock<IOptions<RuntimeConfig>>();

      _serviceScopeFactoryMock.Setup(f => f.CreateScope()).Returns(_serviceScopeMock.Object);
      _serviceScopeMock.Setup(s => s.ServiceProvider).Returns(_serviceProviderMock.Object);
      _serviceProviderMock.Setup(p => p.GetService(typeof(IExportBufferRepo))).Returns(_exportBufferRepoMock.Object);

      _optionsMock.Setup(o => o.Value).Returns(new RuntimeConfig { DeleteBundleRefs = true });

      _handler = new ExportBundleDeleteHandler(_loggerMock.Object, _serviceScopeFactoryMock.Object, _optionsMock.Object);

      _testRequest = new ExportBundleDelete { Identifier = Guid.NewGuid() };
    }

    [TestMethod]
    public void Constructor_ShouldInitialize_WhenParametersAreValid()
    {
      // Act
      var handler = new ExportBundleDeleteHandler(_loggerMock.Object, _serviceScopeFactoryMock.Object, _optionsMock.Object);

      // Assert
      Assert.IsNotNull(handler);
    }

    [TestMethod]
    public async Task Handle_ShouldReturnTrue_WhenRequestIsValid()
    {
      // Arrange
      _exportBufferRepoMock.Setup(repo => repo.DeleteBundle(_testRequest.Identifier, true)).ReturnsAsync(true);

      // Act
      var result = await _handler.Handle(_testRequest, CancellationToken.None);

      // Assert
      Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task Handle_ShouldLogErrorAndReturnFalse_WhenExceptionIsThrown()
    {
      // Arrange
      _exportBufferRepoMock.Setup(repo => repo.DeleteBundle(_testRequest.Identifier, true)).ThrowsAsync(new Exception("Test exception"));

      // Act
      var result = await _handler.Handle(_testRequest, CancellationToken.None);

      // Assert
      Assert.IsFalse(result);
    }
  }
}
