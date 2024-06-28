using System.Net;
using ArchivingBridge.IntegrationTests;
using Bosch.Nexeed.ArchivingBridge.Persistence.DbContexts;
using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Bosch.Nexeed.ArchivingBridge.Tests.Integration
{
  /// <summary>
  /// tests for ConfigurationController api
  /// </summary>
  [TestClass]
  public class ConfigurationControllerIntegrationTests : IntegrationTestBase
  {
    #region Globals
    private static Guid TenantId = Guid.NewGuid();
    private const string MODULEID = "test-client";
    private readonly string CONFIG_URI = "archiving-api/v1/" + TenantId.ToString() + "/config/module-config/";
    private readonly WebApplicationFactory<StartUp> _webAppFactory;
    #endregion

    #region Constructor
    public ConfigurationControllerIntegrationTests()
    {
      LoadConfiguration();

      _webAppFactory = new IntegrationTestFactory().WithWebHostBuilder(builder =>
      {
        builder
            .ConfigureServices(collection =>
            {
              collection.ConfigureDbContext();
            });
      });

      _webAppFactory.RunMigrations();
    }
    #endregion

    [TestMethod]
    public async Task TestReadModuleConfigSuccess()
    {
      // Arrange
      HttpResponseMessage response;
      using (var scope = _webAppFactory.Services.CreateScope())
      {
        var scopedServices = scope.ServiceProvider;
        var context = scopedServices.GetRequiredService<ConfigSettingsDbContext>();

        ConfigSetting configSetting = new ConfigSetting
        {
          TenantId = TenantId,
          AdapterType = "filesystem",
          ModuleId = MODULEID
        };

        await context.ConfigSettings.AddAsync(configSetting);
        await context.SaveChangesAsync();

        //Act
        response = await HttpClient.GetAsync(CONFIG_URI + MODULEID);

        context.ConfigSettings.Remove(configSetting);
        await context.SaveChangesAsync();
      }

      string responseStatus = response.StatusCode.ToString();
      //Assert
      Assert.AreEqual(HttpStatusCode.OK.ToString(), responseStatus);
    }

    [TestMethod]
    public async Task TestReadModuleConfigNotFound()
    {
      // Arrange
      HttpResponseMessage response;
      const string moduleId = "test-client-dummy";
      using (var scope = _webAppFactory.Services.CreateScope())
      {
        var scopedServices = scope.ServiceProvider;
        var context = scopedServices.GetRequiredService<ConfigSettingsDbContext>();

        ConfigSetting configSetting = new ConfigSetting
        {
          TenantId = TenantId,
          AdapterType = "filesystem",
          ModuleId = moduleId
        };

        await context.ConfigSettings.AddAsync(configSetting);
        await context.SaveChangesAsync();

        //Act
        response = await HttpClient.GetAsync(CONFIG_URI + MODULEID);

        context.ConfigSettings.Remove(configSetting);
        await context.SaveChangesAsync();
      }

      string responseStatus = response.StatusCode.ToString();
      //Assert
      Assert.AreEqual(HttpStatusCode.NotFound.ToString(), responseStatus);
    }
  }
}
