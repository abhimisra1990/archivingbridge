using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace ArchivingBridge.IntegrationTests
{
  public class IntegrationTestBase
  {
    #region members
    protected HttpClient HttpClient { get; private set; }
    #endregion

    #region constructor
    /// <summary>
    /// constructor
    /// </summary>
    public IntegrationTestBase()
    {

    }
    #endregion

    #region methods

    public void LoadConfiguration()
    {
      HttpClient = GetWebFactory().CreateClient();
    }

    /// <summary>
    /// WebApplication factory
    /// </summary>
    /// <returns></returns>
    internal static WebApplicationFactory<Program> GetWebFactory()
    {
      var webFactory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
      {
        var configBuilder =
          new ConfigurationBuilder();
        builder.UseConfiguration(configBuilder.Build());
        builder.UseEnvironment("Integration");
        builder.ConfigureServices((services, conf) =>
        {
          //conf.AddDefaultTenantConfig(services.Configuration);
          //conf.AddTenantManagement();
        });
      });
      return webFactory;
    }

    /// <summary>
    /// Cleanup integration database
    /// </summary>
    public void CleanUpIntegrationDatabase()
    {
      var testManager = new TestManager();
      testManager.CleanUpIntegrationDatabase(GetWebFactory().Services);
    }
    #endregion
  }
}
