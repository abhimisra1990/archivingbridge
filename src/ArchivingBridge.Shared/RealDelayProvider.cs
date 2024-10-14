namespace Bosch.Nexeed.ArchivingBridge.Shared;


// Interface for delay
public interface IDelayProvider
{
    Task SleepAsync(int milliseconds);
}

public class RealDelayProvider : IDelayProvider
{
    public async Task SleepAsync(int milliseconds)
    {
        await Task.Delay(milliseconds);
    }
}
