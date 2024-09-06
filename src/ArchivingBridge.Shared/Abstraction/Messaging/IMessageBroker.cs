using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using RabbitMQ.Client;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;

public interface IMessageBroker
{
  Task<MessagingResult> Init();

  Task<IConnection> GetConnection();
}
