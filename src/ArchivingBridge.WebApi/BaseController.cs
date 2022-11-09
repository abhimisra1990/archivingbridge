// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.WebApi;

public abstract class BaseController : Microsoft.AspNetCore.Mvc.Controller
{
  protected readonly ILogger _logger;

  protected BaseController(ILogger logger)
  {
    _logger = logger;
  }
}
