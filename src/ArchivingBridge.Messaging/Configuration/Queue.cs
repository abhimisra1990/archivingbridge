using Bosch.Foundation.Messaging.RabbitMQ.Configuration;

namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

public class Queue
{
  public string Name { get; set; }

  public bool IsDurable { get; set; } = true;

  public bool AutoDelete { get; set; } = false;

  public bool IsExclusive { get; set; } = false;

  public List<ExchangeBinding> BindToExchanges { get; set; }
}
