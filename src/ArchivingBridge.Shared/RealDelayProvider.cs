namespace Bosch.Nexeed.ArchivingBridge.Shared;


// Interface for delay
public interface IDelayProvider
{
  void Sleep(int milliseconds);
}

public class RealDelayProvider : IDelayProvider
{
  public void Sleep(int milliseconds)
  {
    Thread.Sleep(milliseconds);
  }
}
