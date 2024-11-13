// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Abstractions;
using Bosch.Foundation.OpenId.Common;
using Bosch.Foundation.OpenId.Macma.Attributes;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Configuration;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.WebApi;



[ApiVersion("1.0")]
[ApiController]
[Route("v{version:apiVersion}/{tenantId}/export")]
public class DataExportController : BaseController
{
  protected const string AUTHORIZATION_RESOURCE_ID = "ArchivingBridgeExport";
  protected const string AUTHORIZATION_RESOURCE_TYPE = "urn:bosch:nexeed:archivingbridge:export";

  private readonly IExportManager _exportManager;
  private readonly ICorrelationIdAccessor _correlationIdAccessor;

  /// <inheritdoc />
  public DataExportController(ILogger<DataExportController> logger, IExportManager exportManager, IMediator mediator, ITenantAccessor tenantAccessor, ICorrelationIdAccessor correlationIdAccessor) : base(logger, mediator, tenantAccessor)
  {
    _exportManager = exportManager;
    _correlationIdAccessor = correlationIdAccessor;
  }

  /// <summary>
  /// Retry archiving for files that previously failed.
  /// </summary>
  /// <remark>
  /// Retry archiving for files that previously failed.
  /// </remark>
  /// <returns></returns>
  [HttpPost]
  [Route("{moduleId}")]
  [ProducesResponseType(StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  [AuthorizeResource(Privilege.Execute, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE)]
  [PublicApi]
  public async Task<ActionResult> Process([FromRoute] string moduleId, [FromBody] List<Guid> bufferItems)
  {
    if (moduleId == null)
    {
      throw new ArgumentNullException(nameof(moduleId));
    }

    if (bufferItems == null)
    {
      throw new ArgumentNullException(nameof(bufferItems));
    }

    EvalCorrelationId();

    var cfg = await _mediator.Send(new ModuleConfigRequest()
    {
      ModuleId = moduleId,
      TenantId = _tenantAccessor.TenantId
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

  /// <summary>
  /// Retrieve all bundle details. 
  /// </summary>
  /// <remarks>
  /// Retrieve all bundle details.
  /// </remarks>
  /// <returns></returns>
  [HttpGet]
  [Route("bundles")]
  [ProducesResponseType(typeof(ExportDataBundle), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  [AuthorizeResource(Privilege.Read, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE)]
  [PublicApi]
  public async Task<ActionResult<ExportDataBundle>> GetBundles()
  {
    EvalCorrelationId();

    var bundles = await _mediator.Send(new ExportBundleRequest());

    return Ok(bundles);
  }

  /// <summary>
  /// Delete the bundle for the corresponding identifier.
  /// </summary>
  /// <remarks>
  /// Delete the bundle for the corresponding identifier.
  /// </remarks>
  /// <param name="identifier">Identifier acts as input parameter for deletion.</param>
  /// <returns></returns>
  [HttpDelete]
  [Route("bundles/{identifier}")]
  [ProducesResponseType(typeof(ExportDataBundle), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  [AuthorizeResource(Privilege.Delete, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE)]
  [PublicApi]
  public async Task<ActionResult> DeleteBundle([FromRoute] Guid identifier)
  {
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
