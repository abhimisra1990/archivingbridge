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
  public class ExportBundleRequestHandlerTests
  {
    private Mock<ILogger<ExportBundleRequestHandler>> _loggerMock = null!;
    private Mock<IServiceScopeFactory> _serviceScopeFactoryMock = null!;
    private Mock<IServiceScope> _serviceScopeMock = null!;
    private Mock<IServiceProvider> _serviceProviderMock = null!;
    private Mock<IExportBufferRepo> _exportBufferRepoMock = null!;
    private ExportBundleRequestHandler _handler = null!;
    private ExportBundleRequest _testRequest = null!;

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger<ExportBundleRequestHandler>>();
      _serviceScopeFactoryMock = new Mock<IServiceScopeFactory>();
      _serviceScopeMock = new Mock<IServiceScope>();
      _serviceProviderMock = new Mock<IServiceProvider>();
      _exportBufferRepoMock = new Mock<IExportBufferRepo>();

      _serviceScopeFactoryMock.Setup(f => f.CreateScope()).Returns(_serviceScopeMock.Object);
      _serviceScopeMock.Setup(s => s.ServiceProvider).Returns(_serviceProviderMock.Object);
      _serviceProviderMock.Setup(p => p.GetService(typeof(IExportBufferRepo))).Returns(_exportBufferRepoMock.Object);

      _handler = new ExportBundleRequestHandler(_loggerMock.Object, _serviceScopeFactoryMock.Object);

      _testRequest = new ExportBundleRequest { ConfigKey = new Guid(), State = ExportBundleState.Initial, MinAge = 2 };
    }

    [TestMethod]
    public void Constructor_ShouldInitialize_WhenParametersAreValid()
    {
      // Act
      var handler = new ExportBundleRequestHandler(_loggerMock.Object, _serviceScopeFactoryMock.Object);

      // Assert
      Assert.IsNotNull(handler);
    }

    [TestMethod]
    public async Task Handle_ShouldReturnBundles_WhenRequestIsValid()
    {
      // Arrange
      var expectedBundles = new List<ExportDataBundle> { new ExportDataBundle() };
      _exportBufferRepoMock.Setup(repo => repo.GetBundles(_testRequest.ConfigKey, _testRequest.State, _testRequest.MinAge)).ReturnsAsync(expectedBundles);

      // Act
      var result = await _handler.Handle(_testRequest, CancellationToken.None);

      // Assert
      Assert.AreEqual(expectedBundles, result);
    }

    [TestMethod]
    public async Task Handle_ShouldLogErrorAndReturnNull_WhenExceptionIsThrown()
    {
      // Arrange
      _exportBufferRepoMock.Setup(repo => repo.GetBundles(_testRequest.ConfigKey, _testRequest.State, _testRequest.MinAge)).ThrowsAsync(new Exception("Test exception"));

      // Act
      var result = await _handler.Handle(_testRequest, CancellationToken.None);

      // Assert
      Assert.IsNull(result);
    }
  }
}
