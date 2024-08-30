using System.Net;
using System.Security.Claims;
using System.Text;
using ArchivingBridge.IntegrationTests;
using Bosch.Nexeed.ArchivingBridge.Persistence.DbContexts;
using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Bosch.Nexeed.ArchivingBridge.Tests.Integration;

[TestClass]
public class ConfigurationControllerIntegrationTests : IntegrationTestBase
{
  #region Globals
  private static Guid TenantId = Guid.NewGuid();
  private const string MODULEID = "test-client";
  private readonly string CONFIG_URI = "archiving-api/v1/" + TenantId.ToString() + "/config/module-config/";
  private readonly WebApplicationFactory<StartUp> _webAppFactory;
  private readonly Mock<IAuthorizationService> _mockAuthorizationService;
  #endregion

  #region Constructor
  public ConfigurationControllerIntegrationTests()
  {
    LoadConfiguration();

    _mockAuthorizationService = new Mock<IAuthorizationService>();

    _webAppFactory = new IntegrationTestFactory().WithWebHostBuilder(builder =>
    {
      builder
          .ConfigureServices(collection =>
          {
            collection.AddSingleton(_mockAuthorizationService.Object);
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

      // Set up the ClaimsPrincipal with necessary claims
      var claims = new[]
      {
            new Claim(ClaimTypes.Name, "test user"),
            new Claim(ClaimTypes.Role, "Administrator"),
            new Claim("TenantId", TenantId.ToString())  // Example claim
        };
      var identity = new ClaimsIdentity(claims, "TestAuthType");
      var claimsPrincipal = new ClaimsPrincipal(identity);

      var httpContext = new DefaultHttpContext
      {
        User = claimsPrincipal
      };

      // Mock the IAuthorizationService to always return success
      var mockAuthorizationService = new Mock<IAuthorizationService>();
      mockAuthorizationService
          .Setup(auth => auth.AuthorizeAsync(claimsPrincipal, It.IsAny<object>(), It.IsAny<IEnumerable<IAuthorizationRequirement>>()))
          .ReturnsAsync(AuthorizationResult.Success);

      // Replace the real AuthorizationService with the mocked one
      var client = _webAppFactory.WithWebHostBuilder(builder =>
      {
        builder.ConfigureTestServices(services =>
        {
          services.AddSingleton<IAuthorizationService>(mockAuthorizationService.Object);

        });
      }).CreateClient();

      var byteArray = Encoding.ASCII.GetBytes("username:password1234");
      client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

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

      // Replace the real AuthorizationService with the mocked one
      var client = _webAppFactory.WithWebHostBuilder(builder =>
      {
        builder.ConfigureTestServices(services =>
        {
          services.AddSingleton<IAuthorizationService>(mockAuthorizationService.Object);
        });
      }).CreateClient();

      // Act
      response = await client.GetAsync(CONFIG_URI + MODULEID);

      context.ConfigSettings.Remove(configSetting);
      await context.SaveChangesAsync();
    }

    var responseStatus = response.StatusCode.ToString();
    // Assert
    Assert.AreEqual(HttpStatusCode.Forbidden.ToString(), responseStatus);
  }
  #endregion
}
