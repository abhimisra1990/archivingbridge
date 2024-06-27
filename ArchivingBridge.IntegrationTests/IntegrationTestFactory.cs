using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Persistence;
using Bosch.Nexeed.ArchivingBridge.Persistence.Extensions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ArchivingBridge.IntegrationTests
{
  /// <summary>
  /// Common APi test Factory 
  /// </summary>
  public class IntegrationTestFactory : WebApplicationFactory<StartUp>
  {
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
      builder.ConfigureServices(services =>
      {
        ConfigureServices(services);
      });
    }

    /// <summary>
    /// Add Controller related dependencies into IOC
    /// </summary>
    /// <param name="services"></param>
    /// <param name="enableRabbitMq"></param>
    private void ConfigureServices(IServiceCollection services, bool enableRabbitMq = false)
    {
      var config = services.BuildServiceProvider().GetRequiredService<IConfiguration>();

      services.AddDatasources(config);

      services.AddTransient<IConfigDataRepo, ConfigDataRepo>();

      var sp = services.BuildServiceProvider();
    }
  }
}
