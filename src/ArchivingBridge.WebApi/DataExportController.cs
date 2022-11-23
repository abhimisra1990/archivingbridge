// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Commands.Configuration;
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
    

    foreach (var bufferItem in bufferItems)
    {
      _exportManager.Process (new ExportNotification()
      {
        Identifier = bufferItem,
        ConfigKey = cfg.Identifier

      });
    }
    

    return Ok();
  }
}