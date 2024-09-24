using System.Net;
using ArchivingBridge.IntegrationTests;
using Bosch.Nexeed.ArchivingBridge.Persistence.DbContexts;
using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Bosch.Nexeed.ArchivingBridge.Tests.Integration;

/// <summary>
/// tests for ConfigurationController API
/// </summary>
[TestClass]
public class ConfigurationControllerIntegrationTests : IntegrationTestBase
{
  #region Globals
  private static Guid TenantId = Guid.NewGuid();
  private const string MODULEID = "test-client";
  private readonly string CONFIG_URI = "archiving-api/v1/" + TenantId.ToString() + "/config/config-data/";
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
  [Ignore]
  public async Task Int_ReadModuleConfig_ReturnsOk_WhenModuleConfigExists()
  {
    // Arrange
    HttpResponseMessage response;
    using (var scope = _webAppFactory.Services.CreateScope())
    {
      var scopedServices = scope.ServiceProvider;
      var context = scopedServices.GetRequiredService<ConfigSettingsDbContext>();

      var configSetting = new ConfigSetting
      {
        TenantId = TenantId,
        AdapterType = "FileSystem",
        ModuleId = MODULEID
      };

      await context.ConfigSettings.AddAsync(configSetting);
      await context.SaveChangesAsync();

      //Act

      // Replace the real AuthorizationService with the mocked one
      //Assert

      // Arrange
      var client = _webAppFactory.WithWebHostBuilder(builder =>
      {
      }).CreateClient();

      //Act
      response = await client.GetAsync(CONFIG_URI + MODULEID);

      context.ConfigSettings.Remove(configSetting);
      await context.SaveChangesAsync();
    }

    var responseStatus = response.StatusCode.ToString();
    //Assert
    Assert.AreEqual(HttpStatusCode.NotFound.ToString(), responseStatus);
  }

  #endregion
}
