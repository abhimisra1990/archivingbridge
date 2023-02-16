// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Commands.Configuration;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.WebApi;

[ApiVersion("1.0")]
[ApiController]
[Route("archiving-api/v{version:apiVersion}/{tenantId}/export")]
public class DataExportController: BaseController
{
  private readonly IExportManager _exportManager;

  /// <inheritdoc />
  public DataExportController(ILogger<DataExportController> logger, IExportManager exportManager, IMediator mediator, ITenantAccessor tenantAccessor) : base(logger, mediator, tenantAccessor)
  {
    _exportManager = exportManager;
  }


  [HttpPost]
  [Route("{moduleId}")]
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

    var cfg = await _mediator.Send(new ModuleConfigRequest()
    {
      ModuleId = moduleId,
      TenantId = _tenantAccessor.TenantId
    });

    //var cfg = new ModuleConfig { AdapterType = "prod-archive", Identifier = Guid.Parse("5EB316C9-6EDC-489E-B303-DCB346050155") };

    //var adapter = _adapterResolver.Invoke(cfg.AdapterType);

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
  public async Task<ActionResult<ExportDataBundle>> GetBundles()
  {
    var bundles = await _mediator.Send(new ExportBundleRequest());

    return Ok(bundles);
  }

  [HttpDelete]
  [Route("bundles/{identifier}")]
  public async Task<ActionResult> DeleteBundle([FromRoute] Guid identifier)
  {
    var res = await _mediator.Send(new ExportBundleDelete()
    {
      Identifier = identifier
    });

    if (res)
      return Ok();

    return new BadRequestObjectResult("Failed to delete bundle.");
  }

}