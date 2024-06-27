using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ArchivingBridge.IntegrationTests
{
  /// <summary>
  /// Extension methods for configuring Db services
  /// </summary>
  public static class Extensions
  {
    public static void ConfigureDbContext(this IServiceCollection collection)
    {
      collection.BuildServiceProvider().GetRequiredService<IConfiguration>();
    }
  }
}
