// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.WebApi;

[ApiVersion("1.0")]
[ApiController]
[Route("archiving-api/v{version:apiVersion}/{tenantId}/config")]
public class ConfigurationController : BaseController
{
  private readonly IConfigDataRepo _configStore;

  /// <inheritdoc />
  public ConfigurationController(ILogger<ConfigurationController> logger, IConfigDataRepo configStore, IMediator mediator, ITenantAccessor tenantAccessor) : base(logger, mediator, tenantAccessor)
  {
    _configStore = configStore;
  }

  [HttpPost]
  public async Task<ActionResult<Guid>> Create([FromBody] ModuleConfig settings)
  {
    var res = await _configStore.Create(settings);

    return Ok(res);
  }

  [HttpPut]
  public async Task<ActionResult<Guid>> CreateOrUpdate([FromBody] ModuleConfig settings)
  {
    var cfg = await _configStore.Read(settings.ModuleId, TenantId);
    if (cfg == null)
      return await Create(settings);

    await _configStore.Update(settings);

    return Ok();
  }
}
