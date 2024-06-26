using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts;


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
          new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string>() { { "RunTimeSettings:ConnectionString", "Data Source=rb0orarac37.de.bosch.com:38000/BCIDEV_app.de.bosch.com; User Id=BCI_TRC_DEV_QLTYOLTP; Password=noPWgiven_so1ch00seone;" } });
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
