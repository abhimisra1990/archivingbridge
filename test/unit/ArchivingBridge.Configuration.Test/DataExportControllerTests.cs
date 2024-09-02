using Bosch.Foundation.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.WebApi;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace ArchivingBridge.Configuration.Tests
{
  [TestClass]
  public class DataExportControllerTests
  {
    private Mock<ILogger<DataExportController>> _loggerMock = null!;
    private Mock<IExportManager> _exportManagerMock = null!;
    private Mock<IMediator> _mediatorMock = null!;
    private Mock<ITenantAccessor> _tenantAccessorMock = null!;
    private Mock<ICorrelationIdAccessor> _correlationIdAccessorMock = null!;
    private DataExportController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger<DataExportController>>();
      _exportManagerMock = new Mock<IExportManager>();
      _mediatorMock = new Mock<IMediator>();
      _tenantAccessorMock = new Mock<ITenantAccessor>();
      _correlationIdAccessorMock = new Mock<ICorrelationIdAccessor>();
      _controller = new DataExportController(_loggerMock.Object, _exportManagerMock.Object, _mediatorMock.Object, _tenantAccessorMock.Object, _correlationIdAccessorMock.Object);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public async Task Process_ThrowsArgumentNullException_WhenModuleIdIsNull()
    {
      // Arrange
      string moduleId = null;
      var bufferItems = new List<Guid> { Guid.NewGuid() };

      // Act
      await _controller.Process(moduleId, bufferItems);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public async Task Process_ThrowsArgumentNullException_WhenBufferItemsIsNull()
    {
      // Arrange
      var moduleId = "testModule";
      List<Guid> bufferItems = null;

      // Act
      await _controller.Process(moduleId, bufferItems);
    }

    [TestMethod]
    public async Task DeleteBundle_ReturnsOk()
    {
      // Arrange
      var identifier = Guid.NewGuid();
      _mediatorMock.Setup(m => m.Send(It.IsAny<ExportBundleDelete>(), default)).ReturnsAsync(true);

      // Act
      var result = await _controller.DeleteBundle(identifier);

      // Assert
      Assert.IsInstanceOfType(result, typeof(OkResult));
    }

    [TestMethod]
    public async Task DeleteBundle_ReturnsBadRequest()
    {
      // Arrange
      var identifier = Guid.NewGuid();
      _mediatorMock.Setup(m => m.Send(It.IsAny<ExportBundleDelete>(), default)).ReturnsAsync(false);

      // Act
      var result = await _controller.DeleteBundle(identifier);

      // Assert
      Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));
    }
  }
}
