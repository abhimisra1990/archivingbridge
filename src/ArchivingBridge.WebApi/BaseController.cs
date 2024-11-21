// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Abstractions;
using Bosch.Foundation.Logging.Extensions;
using Bosch.Foundation.OpenId.Common;
using Bosch.Foundation.OpenId.Macma.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.WebApi;

public abstract class BaseController : Microsoft.AspNetCore.Mvc.Controller
{
  protected readonly ILogger _logger;
  protected readonly IMediator _mediator;
  protected readonly ITenantAccessor _tenantAccessors;
  private readonly IAuthorizationService _authorizationService;

  public string TenantId => _tenantAccessors.TenantId;

  protected BaseController(ILogger logger, IMediator mediator, ITenantAccessor tenantAccessors, IAuthorizationService authorizationService)
  {
    _logger = logger;
    _mediator = mediator;
    _tenantAccessors = tenantAccessors;
    _authorizationService = authorizationService;
  }

  /// <summary>
  /// Method to check authorization for a given privilege on a resource.
  /// </summary>
  /// <param name="privilege"></param>
  /// <param name="ResourceId"></param>
  /// <param name="ResourceType"></param>
  /// <returns></returns>
  internal async Task<bool> IsAuthorized(Privilege privilege, string ResourceId, string ResourceType)
  {
    try
    {
      if (HttpContext?.User?.Identity == null)
      {
        _logger.LogSecurityWarning(SecurityLogExtensions.SecurityEvents.UNAUTHENTICATED_ACCESS, "Authentication failed for resource [{resourceId}].", ResourceId);
        return false;
      }

      _tenantAccessors.TenantId ??= Request.RouteValues["tenantId"]!.ToString();

      var requirement = new ResourceRequirement
      {
        Privilege = privilege,
        TenantId = _tenantAccessors.TenantId,
        ResourceId = ResourceId,
        ResourceType = ResourceType
      };

      var authorizationResult = await _authorizationService.AuthorizeAsync(HttpContext.User, default, new[] { requirement }).ConfigureAwait(false);

      if (!authorizationResult.Succeeded)
      {
        _logger.LogSecurityWarning(SecurityLogExtensions.SecurityEvents.UNAUTHORIZED_ACCESS, "Authorization failed for resource [{resourceId}].", ResourceId);

        foreach (var failureReason in authorizationResult.Failure?.FailureReasons ?? Enumerable.Empty<AuthorizationFailureReason>())
        {
          _logger.LogSecurityWarning(SecurityLogExtensions.SecurityEvents.UNAUTHORIZED_ACCESS, "Failure reason: [{Message}] ", failureReason.Message);
        }
      }
      return authorizationResult.Succeeded;
    }
    catch (Exception ex)
    {
      var message = $"Error in IsAuthorized: {ex.Message}";
      _logger.LogError(ex, message);
      return false;
    }
  }
}
