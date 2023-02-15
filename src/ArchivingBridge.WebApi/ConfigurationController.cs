// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json;
using Bosch.Foundation.Abstractions;
using Bosch.Foundation.OpenId.Authorization.Attributes;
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
  protected const string AUTHORIZATION_RESOURCE_ID = "ea4bc6ec-66ab-4c7f-8391-b794c0dbe2f7";
  protected const string AUTHORIZATION_RESOURCE_TYPE = "urn:bosch:nexeed:archivingbridge:config";

  private readonly IConfigDataRepo _configStore;

  /// <inheritdoc />
  public ConfigurationController(ILogger<ConfigurationController> logger, IConfigDataRepo configStore, IMediator mediator, ITenantAccessor tenantAccessor) : base(logger, mediator, tenantAccessor)
  {
    _configStore = configStore;
  }

  [HttpPost]
  [AuthorizeResource(AuthorizeResourceAttribute.Access.Add, AUTHORIZATION_RESOURCE_ID, ResourceType = AUTHORIZATION_RESOURCE_TYPE)]
  public async Task<ActionResult<Guid>> Create([FromBody] ModuleConfig settings)
  {
      var res = await _configStore.Create(settings, TenantId);
      if (res == Guid.Empty)
        return Conflict($"Configuration for module [ {settings.ModuleId} ] already exists.");

      // TODO: Create extension method
      return Created(new Uri($"{Request.Scheme}://{Request.Host}{Request.Path}/"), res);
  }

  [HttpPut("{identifier}")]
  [AuthorizeResource(AuthorizeResourceAttribute.Access.Modify, AUTHORIZATION_RESOURCE_ID, ResourceType = AUTHORIZATION_RESOURCE_TYPE)]
  public async Task<ActionResult<Guid>> CreateOrUpdate([FromRoute] Guid identifier, [FromBody] ModuleConfig settings)
  {
    settings.Identifier = identifier;

    var cfg = await _configStore.Read(identifier);

    if (cfg == null)
      return await Create(settings);

    await _configStore.Update(settings, TenantId);

    return Ok(settings.Identifier);
  }

  [HttpPut("{identifier}/{section}")]
  [AuthorizeResource(AuthorizeResourceAttribute.Access.Modify, AUTHORIZATION_RESOURCE_ID, ResourceType = AUTHORIZATION_RESOURCE_TYPE)]
  public async Task<ActionResult> UpdateSection([FromRoute] Guid identifier, [FromRoute] string section, [FromBody] JsonDocument content)
  {
    // TODO: validate section!!

    var res = await _configStore.UpdateSetting(identifier, section, content);
    if (res)
      return Ok();

    return BadRequest();
  }

  [HttpGet("{identifier}")]
  [AuthorizeResource(AuthorizeResourceAttribute.Access.Read, AUTHORIZATION_RESOURCE_ID, ResourceType = AUTHORIZATION_RESOURCE_TYPE)]
  public async Task<ActionResult> Read([FromRoute] Guid identifier)
  {
    var res = await _configStore.Read(identifier);
    if (res != null)
      return Ok(res);

    return NotFound(identifier);
  }

  [HttpGet("{identifier}/{section}")]
  [AuthorizeResource(AuthorizeResourceAttribute.Access.Read, AUTHORIZATION_RESOURCE_ID, ResourceType = AUTHORIZATION_RESOURCE_TYPE)]
  public async Task<ActionResult> Read([FromRoute] Guid identifier, [FromRoute] string section)
  {
    // TODO: validate section!!
    var res = await _configStore.ReadSection(identifier, section);
    if (res != null)
      return Ok(res);

    return NotFound(identifier);
  }

  [HttpDelete("{identifier}")]
  [AuthorizeResource(AuthorizeResourceAttribute.Access.Delete, AUTHORIZATION_RESOURCE_ID, ResourceType = AUTHORIZATION_RESOURCE_TYPE)]
  public async Task<ActionResult> Delete([FromRoute] Guid identifier)
  {
    var res = await _configStore.Delete(identifier);
    if (res)
      return Ok(res);

    return NotFound(identifier);
  }

}
