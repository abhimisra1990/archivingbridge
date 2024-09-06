using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Bosch.Nexeed.ArchivingBridge.Messaging.Commands;
using Bosch.Nexeed.ArchivingBridge.Model;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace ArchivingBridge.Messaging.Test
{
  [TestClass]
  public class ExportRequestAckHandlerTests
  {
    private Mock<ILogger<ExportRequestAckHandler>> _loggerMock = null!;
    private Mock<IMessageSubscriber> _messageSubscriberMock = null!;
    private ExportRequestAckHandler _handler = null!;

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger<ExportRequestAckHandler>>();
      _messageSubscriberMock = new Mock<IMessageSubscriber>();
      _handler = new ExportRequestAckHandler(_loggerMock.Object, _messageSubscriberMock.Object);
    }

    [TestMethod]
    public async Task Handle_ShouldReturnTrue_WhenAcknowledgeExportRequestSucceeds()
    {
      var request = new ExportMessageAck { Request = new WorkItem<ArchivingExportRequest>(new ArchivingExportRequest(), "transaction-id") };
      _messageSubscriberMock.Setup(m => m.AcknowledgeExportRequest(request.Request)).ReturnsAsync(true);

      var result = await _handler.Handle(request, CancellationToken.None);

      Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task Handle_ShouldReturnFalse_WhenAcknowledgeExportRequestFails()
    {
      var request = new ExportMessageAck { Request = new WorkItem<ArchivingExportRequest>(new ArchivingExportRequest(), "transaction-id") };
      _messageSubscriberMock.Setup(m => m.AcknowledgeExportRequest(request.Request)).ReturnsAsync(false);

      var result = await _handler.Handle(request, CancellationToken.None);

      Assert.IsFalse(result);
    }

    [TestMethod]
    public async Task Handle_ShouldLogErrorAndReturnFalse_WhenExceptionIsThrown()
    {
      var request = new ExportMessageAck { Request = new WorkItem<ArchivingExportRequest>(new ArchivingExportRequest(), "transaction-id") };
      _messageSubscriberMock.Setup(m => m.AcknowledgeExportRequest(request.Request)).ThrowsAsync(new Exception("Test exception"));

      var result = await _handler.Handle(request, CancellationToken.None);

      Assert.IsFalse(result);
    }
  }
}
