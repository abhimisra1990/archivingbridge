namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;

public class MessageProviderConfiguration
{
  public string MessageSender { get; set; }

  public IEnumerable<MessagePayloadTypeConfiguration> MessagePayloadTypes { get; set; }
}
