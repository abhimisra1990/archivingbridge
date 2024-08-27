using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using MediatR;
using Microsoft.Extensions.Logging;
using Moq;

namespace ArchivingBridge.Adapter.ProductionArchive.Test
{
  [TestClass]
  public class ProductionArchiveAdapterTests
  {
    private Mock<ILogger<ProductionArchiveAdapter>> _loggerMock = null!;
    private Mock<IMediator> _mediatorMock = null!;
    private Mock<ILoggerFactory> _loggerFactoryMock = null!;
    private Mock<IDatasourceConfig> _dsConfigMock = null!;
    private ProductionArchiveAdapter _productionArchiveAdapter = null!;

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger<ProductionArchiveAdapter>>();
      _mediatorMock = new Mock<IMediator>();
      _loggerFactoryMock = new Mock<ILoggerFactory>();
      _dsConfigMock = new Mock<IDatasourceConfig>();
      _productionArchiveAdapter = new ProductionArchiveAdapter(_loggerMock.Object, _mediatorMock.Object, _loggerFactoryMock.Object, _dsConfigMock.Object);
    }

    [TestMethod]
    public void Constructor_ShouldInitialize_WhenParametersAreValid()
    {
      // Act
      var adapter = new ProductionArchiveAdapter(_loggerMock.Object, _mediatorMock.Object, _loggerFactoryMock.Object, _dsConfigMock.Object);

      // Assert
      Assert.IsNotNull(adapter);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Initialize_ShouldThrowArgumentException_WhenConfigIsNull()
    {
      // Act
      _productionArchiveAdapter.Initialize(null);
    }

    [TestMethod]
    public void ProcessRequest_ShouldEnqueueNotification()
    {
      // Arrange
      var notification = new ExportNotification { Identifier = Guid.NewGuid() };

      // Act
      var result = _productionArchiveAdapter.ProcessRequest(notification);

      // Assert
      Assert.IsTrue(result);
    }
  }
}
