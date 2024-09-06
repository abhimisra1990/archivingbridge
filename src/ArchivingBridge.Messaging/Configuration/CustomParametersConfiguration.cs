namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;

public class CustomParametersConfiguration
{
  public int RetryLimit { get; set; }

  public TimeSpan RetryInterval { get; set; }
}
