using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Bosch.Nexeed.ArchivingBridge.DataExport.Commands;
using Bosch.Nexeed.ArchivingBridge.Model;
using Microsoft.Extensions.Logging;
using Moq;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Test.Commands
{
  [TestClass]
  public class ExportMessageProcessingRequestHandlerTests
  {
    private Mock<ILogger<ExportMessageProcessingRequestHandler>> _loggerMock = null!;
    private Mock<IExportMessageProcessor> _exportMessageProcessorMock = null!;
    private ExportMessageProcessingRequestHandler _handler = null!;
    private ExportMessageProcessingRequest _testRequest = null!;

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger<ExportMessageProcessingRequestHandler>>();
      _exportMessageProcessorMock = new Mock<IExportMessageProcessor>();
      _handler = new ExportMessageProcessingRequestHandler(_loggerMock.Object, _exportMessageProcessorMock.Object);

      _testRequest = new ExportMessageProcessingRequest { Source = new WorkItem<ArchivingExportRequest>(new ArchivingExportRequest()) };
    }

    [TestMethod]
    public void Constructor_ShouldInitialize_WhenParametersAreValid()
    {
      // Act
      var handler = new ExportMessageProcessingRequestHandler(_loggerMock.Object, _exportMessageProcessorMock.Object);

      // Assert
      Assert.IsNotNull(handler);
    }

    [TestMethod]
    public async Task Handle_ShouldReturnProcResult_WhenRequestIsValid()
    {
      // Arrange
      var expectedResult = new ProcResult();
      _exportMessageProcessorMock.Setup(processor => processor.ProcessRequestAsync(_testRequest.Source!)).ReturnsAsync(expectedResult);

      // Act
      var result = await _handler.Handle(_testRequest, CancellationToken.None);

      // Assert
      Assert.AreEqual(expectedResult, result);
    }

    [TestMethod]
    public async Task Handle_ShouldLogErrorAndReturnProcResultWithError_WhenExceptionIsThrown()
    {
      // Arrange
      _exportMessageProcessorMock.Setup(processor => processor.ProcessRequestAsync(_testRequest.Source!)).ThrowsAsync(new Exception("Test exception"));

      // Act
      var result = await _handler.Handle(_testRequest, CancellationToken.None);

      // Assert
      //Assert.AreEqual(ResponseCodes.InternalError, result.Code);
      Assert.AreEqual("There was an internal processing error. Please check the appropriate log for detailed information.", result.Message);
    }
  }
}
