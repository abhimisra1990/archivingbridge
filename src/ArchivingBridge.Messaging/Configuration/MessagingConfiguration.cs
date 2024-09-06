using Bosch.Foundation.Messaging.RabbitMQ.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

namespace Bosch.Nexeed.ArchivingBridge.Messaging.Configuration
{
  public class MessagingConfiguration
  {
    public RabbitMqConfiguration Connector { get; set; }

    public RabbitMqPublisherConfiguration Publisher { get; set; }

    public RabbitMqSubscriberConfiguration Subscriber { get; set; }

    public MessageProviderConfiguration MessageProvider { get; set; }

    public CustomParametersConfiguration CustomParameters { get; set; }

    public IEnumerable<Exchange> Exchanges { get; set; }

    public IEnumerable<Queue> Queues { get; set; }

  }
}
