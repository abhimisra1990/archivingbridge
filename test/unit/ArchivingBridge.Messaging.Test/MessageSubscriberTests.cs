using Bosch.Foundation.Abstractions;
using Bosch.Foundation.Messaging.Shared.Abstractions;
using Bosch.Foundation.Messaging.Shared.Model;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Bosch.Nexeed.ArchivingBridge.Messaging;
using Bosch.Nexeed.ArchivingBridge.Messaging.Configuration;
using Bosch.Nexeed.ArchivingBridge.Model;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Threading.Tasks;

namespace ArchivingBridge.Messaging.Test
{
  [TestClass]
  public class MessageSubscriberTests
  {
    private Mock<ILogger<MessageSubscriber>> _loggerMock;
    private Mock<IConnector> _connectorMock;
    private Mock<ISubscriber<ArchivingExportRequest>> _exportRequestSubscriberMock;
    private Mock<ISubscriber<ImportCompleteNotification>> _importCompleteSubscriberMock;
    private Mock<IMessagePublisher> _publisherMock;
    private Mock<IMediator> _mediatorMock;
    private Mock<ICorrelationIdAccessor> _correlationIdAccessorMock;
    private Mock<IOptions<MessageTopicConfig>> _optionsMock;
    private MessageSubscriber _messageSubscriber;

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger<MessageSubscriber>>();
      _connectorMock = new Mock<IConnector>();
      _exportRequestSubscriberMock = new Mock<ISubscriber<ArchivingExportRequest>>();
      _importCompleteSubscriberMock = new Mock<ISubscriber<ImportCompleteNotification>>();
      _publisherMock = new Mock<IMessagePublisher>();
      _mediatorMock = new Mock<IMediator>();
      _correlationIdAccessorMock = new Mock<ICorrelationIdAccessor>();
      _optionsMock = new Mock<IOptions<MessageTopicConfig>>();
      _optionsMock.Setup(o => o.Value).Returns(new MessageTopicConfig());
      _messageSubscriber = new MessageSubscriber(_loggerMock.Object, _connectorMock.Object, _exportRequestSubscriberMock.Object, _importCompleteSubscriberMock.Object, _publisherMock.Object, _mediatorMock.Object, _correlationIdAccessorMock.Object, _optionsMock.Object);
    }

    [TestMethod]
    public async Task StartAsync_ShouldSubscribeToMessageReceivedEvents()
    {
      await _messageSubscriber.StartAsync();

      _exportRequestSubscriberMock.Verify(s => s.ConnectAsync(), Times.Once);
      _exportRequestSubscriberMock.Verify(s => s.SubscribeAsync(It.IsAny<string>()), Times.Once);
    }

    [TestMethod]
    public async Task StopAsync_ShouldUnsubscribeFromMessageReceivedEvents()
    {
      await _messageSubscriber.StopAsync();

      _exportRequestSubscriberMock.Verify(s => s.UnsubscribeAsync(It.IsAny<string>()), Times.Once);
    }
  }
}
