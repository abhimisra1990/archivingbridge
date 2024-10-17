using System.Net.Http.Headers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace ArchivingBridge.IntegrationTests;

/// <summary>
/// common class for all integration testClasses
/// </summary>
public class IntegrationTestBase
{
  #region members
  protected HttpClient HttpClient { get; private set; }
  #endregion

  #region methods

  public void LoadConfiguration()
  {
    HttpClient = GetWebFactory().CreateClient();
    HttpClient.DefaultRequestHeaders.Authorization =
      new AuthenticationHeaderValue(scheme: "TestScheme");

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
    });
    return webFactory;
  }
  #endregion
}
