using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bosch.Foundation.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Bosch.Nexeed.ArchivingBridge.Configuration;

using Microsoft.EntityFrameworkCore;
using Bosch.Nexeed.ArchivingBridge.Persistence.DbContexts;


namespace ArchivingBridge.IntegrationTests
{
  /// <summary>
  /// Test Manager to test all db operations
  /// </summary>
  public class TestManager
  {
    #region constructor
    public TestManager()
    {
    }
    #endregion

    #region Method

    /// <summary>
    /// Clean up integration database
    /// </summary>
    internal void CleanUpIntegrationDatabase(IServiceProvider serviceProvider)
    {

      //using (var scope = serviceProvider.CreateScope())
      //{
      //  using (var context = scope.ServiceProvider.GetService<ConfigSettingsDbContext>())
      //  {
      //    var conn = context.Database.GetDbConnection();
      //    var cmd = conn.CreateCommand();
      //    cmd.CommandType = CommandType.StoredProcedure;
      //    cmd.CommandText = "DeleteDataSetsFromTables_BuildAzure";
      //    conn.Open();
      //    cmd.ExecuteNonQuery();
      //    conn.Close();
      //  }
      //}
    }

    #endregion
  }
}
