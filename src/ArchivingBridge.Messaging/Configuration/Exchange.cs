using Bosch.Foundation.Messaging.RabbitMQ.Configuration;

namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

public class Exchange
{
  public bool AutoDelete { get; set; } = false; public string Name { get; set; }

  public List<ExchangeBinding> BindToExchanges { get; set; }

  public string Type { get; set; } = "topic"; public bool IsDurable { get; set; } = true;

}
