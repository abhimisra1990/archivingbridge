// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.
#if DEBUG

using Bosch.Foundation.Abstractions;
using Bosch.Foundation.Logging.Extensions;
using Bosch.Foundation.OpenId.Common;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Commands.Configuration;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.WebApi;

[ApiVersion("1.0")]
[ApiController]
[Route("archiving-api/v{version:apiVersion}/{tenantId}/export")]
[Authorize]
public class DataExportController1 : BaseController
{
  protected const string AUTHORIZATION_RESOURCE_ID = "ArchivingBridgeExport";
  protected const string AUTHORIZATION_RESOURCE_TYPE = "urn:bosch:nexeed:archivingbridge:export";

  private readonly IExportManager _exportManager;
  private readonly ICorrelationIdAccessor _correlationIdAccessor;

  /// <inheritdoc />
  public DataExportController1(ILogger<DataExportController1> logger, IExportManager exportManager, IMediator mediator, ITenantAccessor tenantAccessor, ICorrelationIdAccessor correlationIdAccessor, IAuthorizationService authorizationService) : base(logger, mediator, tenantAccessor, authorizationService)
  {
    _exportManager = exportManager;
    _correlationIdAccessor = correlationIdAccessor;
  }

  [HttpPost]
  [Route("{moduleId}")]
  [ProducesResponseType(StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  public async Task<ActionResult> Process([FromRoute] string moduleId, [FromBody] List<Guid> bufferItems)
  {
    if (!await IsAuthorized(Privilege.Execute, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE))
    {
      return Forbid();
    }

    if (moduleId == null)
    {
      _logger.LogSecurityWarning(SecurityLogExtensions.SecurityEvents.INPUT_VALIDATION_FAILED, "Input Validation Failed.", "moduleId is null");
      return BadRequest("moduleId is not valid.");
    }

    if (bufferItems == null)
    {
      _logger.LogSecurityWarning(SecurityLogExtensions.SecurityEvents.INPUT_VALIDATION_FAILED, "Input Validation Failed.", "bufferItems is null");
      return BadRequest("bufferItems is not valid.");
    }

    EvalCorrelationId();

    var cfg = await _mediator.Send(new ModuleConfigRequest()
    {
      ModuleId = moduleId,
      TenantId = _tenantAccessors.TenantId
    });

    foreach (var bufferItem in bufferItems)
    {
      _exportManager.Process(new ExportNotification()
      {
        Identifier = bufferItem,
        ConfigKey = cfg.Identifier

      });
    }

    return Ok();
  }

  [HttpGet]
  [Route("bundles")]
  [ProducesResponseType(typeof(ExportDataBundle), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  public async Task<ActionResult<ExportDataBundle>> GetBundles()
  {
    if (!await IsAuthorized(Privilege.Read, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE))
    {
      return Forbid();
    }

    EvalCorrelationId();

    var bundles = await _mediator.Send(new ExportBundleRequest());

    return Ok(bundles);
  }

  [HttpDelete]
  [Route("bundles/{identifier}")]
  [ProducesResponseType(typeof(ExportDataBundle), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  public async Task<ActionResult> DeleteBundle([FromRoute] Guid identifier)
  {
    if (!await IsAuthorized(Privilege.Delete, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE))
    {
      return Forbid();
    }

    EvalCorrelationId();

    var res = await _mediator.Send(new ExportBundleDelete()
    {
      Identifier = identifier
    });

    if (res)
      return Ok();

    return new BadRequestObjectResult("Failed to delete bundle.");
  }

  private void EvalCorrelationId()
  {
    if (string.IsNullOrWhiteSpace(_correlationIdAccessor.CorrelationId)) _correlationIdAccessor.CorrelationId = Guid.NewGuid().ToString();
  }
}

#endif
