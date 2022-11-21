// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.WebApi;

public abstract class BaseController : Microsoft.AspNetCore.Mvc.Controller
{
  protected readonly ILogger _logger;
  protected readonly IMediator _mediator;
  protected readonly ITenantAccessor _tenantAccessor;

  /// <inheritdoc />
  public string TenantId { get; set; }

  protected BaseController(ILogger logger, IMediator mediator, ITenantAccessor tenantAccessor)
  {
    _logger = logger;
    _mediator = mediator;
    _tenantAccessor = tenantAccessor;
  }
 
}
