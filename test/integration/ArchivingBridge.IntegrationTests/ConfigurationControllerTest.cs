using System.Net;
using ArchivingBridge.IntegrationTests;
using Bosch.Nexeed.ArchivingBridge.Persistence.DbContexts;
using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json.Linq;

namespace Bosch.Nexeed.ArchivingBridge.Tests.Integration
{
  /// <summary>
  /// tests for ConfigurationController API
  /// </summary>
  [TestClass]
  public class ConfigurationControllerIntegrationTests : IntegrationTestBase
  {
    #region Globals
    private static Guid TenantId = Guid.NewGuid();
    private const string MODULEID = "test-client";
    private readonly string CONFIG_URI = "archiving-api/v1/" + TenantId.ToString();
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

    #region TestMethods
    [TestMethod]
    public async Task Int_ReadModuleConfig_ReturnsOk_WhenModuleConfigExists()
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
          AdapterType = "FileSystem",
          ModuleId = MODULEID
        };

        await context.ConfigSettings.AddAsync(configSetting);
        await context.SaveChangesAsync();

        //Act
        response = await HttpClient.GetAsync(CONFIG_URI + "/config/module-config/" + MODULEID);

        context.ConfigSettings.Remove(configSetting);
        await context.SaveChangesAsync();
      }

      string responseStatus = response.StatusCode.ToString();
      //Assert
      Assert.AreEqual(HttpStatusCode.OK.ToString(), responseStatus);
    }

    [TestMethod]
    public async Task Int_ReadModuleConfig_ReturnsNotFound_WhenModuleConfigDoesNotExist()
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
          AdapterType = "FileSystem",
          ModuleId = moduleId
        };

        await context.ConfigSettings.AddAsync(configSetting);
        await context.SaveChangesAsync();

        //Act
        response = await HttpClient.GetAsync(CONFIG_URI + "/config/module-config/" + MODULEID);

        context.ConfigSettings.Remove(configSetting);
        await context.SaveChangesAsync();
      }

      string responseStatus = response.StatusCode.ToString();
      //Assert
      Assert.AreEqual(HttpStatusCode.NotFound.ToString(), responseStatus);
    }

    [TestMethod]
    public async Task ReadRouteParams_ReturnsNotFound_WhenModuleConfigDoesNotExist()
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
          AdapterType = "FileSystem",
          ModuleId = moduleId,
          RouteParams = JObject.FromObject(new { plant = "FeS", product = "ABS8" }).ToString()
        };

        await context.ConfigSettings.AddAsync(configSetting);
        await context.SaveChangesAsync();

        //Act
        response = await HttpClient.GetAsync(CONFIG_URI + "/config/route-params/" + MODULEID);

        context.ConfigSettings.Remove(configSetting);
        await context.SaveChangesAsync();
      }

      string responseStatus = response.StatusCode.ToString();
      //Assert
      Assert.AreEqual(HttpStatusCode.NotFound.ToString(), responseStatus);
    }

    [TestMethod]
    public async Task ReadRouteParams_ReturnsOk_ForModuleIdAndTenantIdExists()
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
          AdapterType = "FileSystem",
          ModuleId = MODULEID,
          RouteParams = JObject.FromObject(new { plant = "FeS", product = "ABS8" }).ToString()
        };

        await context.ConfigSettings.AddAsync(configSetting);
        await context.SaveChangesAsync();

        //Act
        response = await HttpClient.GetAsync(CONFIG_URI + "/config/route-params/" + MODULEID);

        context.ConfigSettings.Remove(configSetting);
        await context.SaveChangesAsync();
      }

      string responseStatus = response.StatusCode.ToString();
      //Assert
      Assert.AreEqual(HttpStatusCode.OK.ToString(), responseStatus);
    }
    #endregion
  }
}
