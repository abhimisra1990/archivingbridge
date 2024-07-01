using Bosch.Nexeed.ArchivingBridge.Persistence.DbContexts;
using Elastic.Apm.Api;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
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

    public static void RunMigrations(this WebApplicationFactory<StartUp> webApplicationFactory)
    {
      //Run EF migrations
      using (var serviceScope = webApplicationFactory.Services.GetRequiredService<IServiceScopeFactory>().CreateScope())
      {
        var context = serviceScope.ServiceProvider.GetService<ConfigSettingsDbContext>();
        if (context != null && context.Database.GetPendingMigrations().Any())
        {
          context.Database.Migrate();
        }
      }
    }
  }
}
