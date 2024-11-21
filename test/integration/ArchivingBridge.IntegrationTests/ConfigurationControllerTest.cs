using System.Net;
using System.Security.Claims;
using ArchivingBridge.IntegrationTests;
using Bosch.Foundation.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Persistence.DbContexts;
using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Moq;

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
  private readonly string CONFIG_URI = "v1/" + TenantId.ToString() + "/config/config-data/";
  private readonly WebApplicationFactory<StartUp> _webAppFactory;
  private readonly Mock<IAuthorizationService> _mockAuthorizationService;
  private readonly Mock<ITenantAccessor> _tenantAccessorMock;
  #endregion

  #region Constructor
  public ConfigurationControllerIntegrationTests()
  {
    LoadConfiguration();

    _tenantAccessorMock = new Mock<ITenantAccessor>();
    _mockAuthorizationService = new Mock<IAuthorizationService>();

    _tenantAccessorMock.Setup(t => t.TenantId).Returns(TenantId.ToString());

    _webAppFactory = new IntegrationTestFactory().WithWebHostBuilder(builder =>
    {
      builder
          .ConfigureServices(collection =>
          {
            collection.AddSingleton(_mockAuthorizationService.Object);
            collection.AddSingleton(_tenantAccessorMock.Object);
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

      var configSetting = new ConfigSetting
      {
        TenantId = TenantId,
        AdapterType = "FileSystem",
        ModuleId = MODULEID
      };

      await context.ConfigSettings.AddAsync(configSetting);
      await context.SaveChangesAsync();

      // Mock the IAuthorizationService to always return success
      var mockAuthorizationService = new Mock<IAuthorizationService>();
      mockAuthorizationService
          .Setup(auth => auth.AuthorizeAsync(It.IsAny<ClaimsPrincipal>(), It.IsAny<object>(), It.IsAny<IEnumerable<IAuthorizationRequirement>>()))
          .ReturnsAsync(AuthorizationResult.Success);

      // Replace the real AuthorizationService with the mocked one
      var client = _webAppFactory.WithWebHostBuilder(builder =>
      {
        builder.ConfigureTestServices(services =>
        {
          services.AddSingleton<IAuthorizationService>(mockAuthorizationService.Object);
          services.AddSingleton<ITenantAccessor>(_tenantAccessorMock.Object);
        });
      }).CreateClient();

      // Act
      response = await client.GetAsync(CONFIG_URI + MODULEID);

      context.ConfigSettings.Remove(configSetting);
      await context.SaveChangesAsync();
    }

    var responseStatus = response.StatusCode.ToString();
    // Assert
    Assert.AreEqual(HttpStatusCode.OK.ToString(), responseStatus);
  }

  [TestMethod]
  public async Task Int_ReadModuleConfig_ReturnsForbidden_WhenModuleConfigExists()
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
      // Mock the IAuthorizationService to always return success
      var mockAuthorizationService = new Mock<IAuthorizationService>();
      mockAuthorizationService
          .Setup(auth => auth.AuthorizeAsync(It.IsAny<ClaimsPrincipal>(), It.IsAny<object>(), It.IsAny<IEnumerable<IAuthorizationRequirement>>()))
          .ReturnsAsync(AuthorizationResult.Failed);

      var client = _webAppFactory.WithWebHostBuilder(builder =>
      {
        builder.ConfigureTestServices(services =>
        {
          services.AddSingleton<IAuthorizationService>(mockAuthorizationService.Object);
          services.AddSingleton<ITenantAccessor>(_tenantAccessorMock.Object);
        });
      }).CreateClient();

      //Act
      response = await client.GetAsync(CONFIG_URI + MODULEID);

      context.ConfigSettings.Remove(configSetting);
      await context.SaveChangesAsync();
    }

    var responseStatus = response.StatusCode.ToString();
    //Assert
    Assert.AreEqual(HttpStatusCode.Forbidden.ToString(), responseStatus);
  }

  #endregion
}
