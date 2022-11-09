// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Abstractions;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Persistence;

public class DataRepoBase<T> where T : class
{
  protected readonly ILogger _logger;
  protected readonly T _dbContext;
  protected readonly ITenantAccessor _tenantAccessor;

  public DataRepoBase(ILogger logger, T dbContext, ITenantAccessor tenantAccessor)
  {
    _logger = logger;
    _dbContext = dbContext;
    _tenantAccessor = tenantAccessor;
  }
}
