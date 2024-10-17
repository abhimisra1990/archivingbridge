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
  public class BufferItemCreateHandlerTests
  {
    private Mock<ILogger<BufferItemCreateHandler>> _loggerMock = null!;
    private Mock<IServiceScopeFactory> _serviceScopeFactoryMock = null!;
    private Mock<IServiceScope> _serviceScopeMock = null!;
    private Mock<IServiceProvider> _serviceProviderMock = null!;
    private Mock<IExportBufferRepo> _exportBufferRepoMock = null!;
    private BufferItemCreateHandler _handler = null!;

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger<BufferItemCreateHandler>>();
      _serviceScopeFactoryMock = new Mock<IServiceScopeFactory>();
      _serviceScopeMock = new Mock<IServiceScope>();
      _serviceProviderMock = new Mock<IServiceProvider>();
      _exportBufferRepoMock = new Mock<IExportBufferRepo>();

      _serviceScopeFactoryMock.Setup(f => f.CreateScope()).Returns(_serviceScopeMock.Object);
      _serviceScopeMock.Setup(s => s.ServiceProvider).Returns(_serviceProviderMock.Object);
      _serviceProviderMock.Setup(p => p.GetService(typeof(IExportBufferRepo))).Returns(_exportBufferRepoMock.Object);

      _handler = new BufferItemCreateHandler(_loggerMock.Object, _serviceScopeFactoryMock.Object);
    }

    [TestMethod]
    public void Constructor_ShouldInitialize_WhenParametersAreValid()
    {
      // Act
      var handler = new BufferItemCreateHandler(_loggerMock.Object, _serviceScopeFactoryMock.Object);

      // Assert
      Assert.IsNotNull(handler);
    }

    [TestMethod]
    public async Task Handle_ShouldReturnGuid_WhenRequestIsValid()
    {
      // Arrange
      var request = new BufferItemCreate { Item = new ExportDataRecord() };
      var expectedGuid = Guid.NewGuid();
      _exportBufferRepoMock.Setup(repo => repo.Create(request.Item)).ReturnsAsync(expectedGuid);

      // Act
      var result = await _handler.Handle(request, CancellationToken.None);

      // Assert
      Assert.AreEqual(expectedGuid, result);
    }

    [TestMethod]
    public async Task Handle_ShouldLogErrorAndReturnEmptyGuid_WhenExceptionIsThrown()
    {
      // Arrange
      var request = new BufferItemCreate { Item = new ExportDataRecord() };
      _exportBufferRepoMock.Setup(repo => repo.Create(request.Item)).ThrowsAsync(new Exception("Test exception"));

      // Act
      var result = await _handler.Handle(request, CancellationToken.None);

      // Assert
      Assert.AreEqual(Guid.Empty, result);
    }
  }
}
