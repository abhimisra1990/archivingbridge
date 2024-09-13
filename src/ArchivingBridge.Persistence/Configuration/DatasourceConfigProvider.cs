// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Database.EfHelpers;
using Bosch.Foundation.Database.EfHelpers.Configuration;
using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Configuration;

public class DatasourceConfigProvider : IDatasourceConfig
{
  private readonly ILogger<DatasourceConfigProvider> _logger;
  private readonly IConfiguration _configuration;

  public DatasourceConfigProvider(ILogger<DatasourceConfigProvider> logger, IConfiguration configuration)
  {
    _logger = logger;
    _configuration = configuration;
  }

  /// <inheritdoc />
  public string GetConnectionString(string key)
  {
    try
    {
      var section = _configuration.GetDatasourceSection().GetSection(key);
      var res = section.Get<ConfigurationDbSettings>();

      return res!.ConnectionString;
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error occurred while getting connection string for key: {Key}", key);
      throw;
    }
  }
}
