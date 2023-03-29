// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json;
using Bosch.Foundation.Abstractions;
using Bosch.Foundation.OpenId.Authorization.Attributes;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.WebApi;

[ApiVersion("1.0")]
[ApiController]
[Produces("application/json")]
[Route("archiving-api/v{version:apiVersion}/{tenantId}/config")]
public class ConfigurationController : BaseController
{
  protected const string AUTHORIZATION_RESOURCE_ID = "ArchivingBridgeConfiguration";
  protected const string AUTHORIZATION_RESOURCE_TYPE = "urn:bosch:nexeed:archivingbridge:config";

  private readonly IConfigDataRepo _configStore;

  /// <inheritdoc />
  public ConfigurationController(ILogger<ConfigurationController> logger, IConfigDataRepo configStore, IMediator mediator, ITenantAccessor tenantAccessor) : base(logger, mediator, tenantAccessor)
  {
    _configStore = configStore;
  }

  [HttpPost]
  [Consumes("application/json")]
  [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
  [ProducesResponseType(StatusCodes.Status409Conflict)]
  [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  [AuthorizeResource(AuthorizeResourceAttribute.Access.Add, AUTHORIZATION_RESOURCE_ID, ResourceType = AUTHORIZATION_RESOURCE_TYPE)]
  public async Task<ActionResult<Guid>> Create([FromBody] ModuleConfig settings)
  {
    try
    {
      var res = await _configStore.Create(settings, TenantId);
      if (res == Guid.Empty)
        return Conflict($"Configuration for module [ {settings.ModuleId} ] already exists.");

      // TODO: Create extension method
      return Created(new Uri($"{Request.Scheme}://{Request.Host}{Request.Path}/"), res);
    }
    catch (Exception exc)
    {
      return StatusCode(StatusCodes.Status500InternalServerError, new { errorMessage = exc.Message });
    }
  }

  [HttpPut("{identifier}")]
  [Consumes("application/json")]
  [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
  [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  [AuthorizeResource(AuthorizeResourceAttribute.Access.Modify, AUTHORIZATION_RESOURCE_ID, ResourceType = AUTHORIZATION_RESOURCE_TYPE)]
  public async Task<ActionResult<Guid>> CreateOrUpdate([FromRoute] Guid identifier, [FromBody] ModuleConfig settings)
  {
    try
    {
      if (identifier == Guid.Empty)
      {
        return BadRequest("Wrong identifier value - value cannot be empty.");
      }

      settings.Identifier = identifier;

      var cfg = await _configStore.Read(identifier);

      if (cfg == null)
        return await Create(settings);

      await _configStore.Update(settings, TenantId);

      return Ok(settings.Identifier);
    }
    catch (Exception exc)
    {
      return StatusCode(StatusCodes.Status500InternalServerError, new { errorMessage = exc.Message });
    }
  }

  [HttpPut("{identifier}/{section}")]
  [Consumes("application/json")]
  [ProducesResponseType(StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
  [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  [AuthorizeResource(AuthorizeResourceAttribute.Access.Modify, AUTHORIZATION_RESOURCE_ID, ResourceType = AUTHORIZATION_RESOURCE_TYPE)]
  public async Task<ActionResult> UpdateSection([FromRoute] Guid identifier, [FromRoute] string section, [FromBody] JsonDocument content)
  {
    try
    {
      if (identifier == Guid.Empty)
      {
        return BadRequest("Wrong identifier value - value cannot be empty.");
      }

      // TODO: validate section!!
      var res = await _configStore.UpdateSetting(identifier, section, content);
      if (res)
        return Ok();

      return BadRequest();
    }
    catch (Exception exc)
    {
      return StatusCode(StatusCodes.Status500InternalServerError, new { errorMessage = exc.Message });
    }
  }

  [HttpGet("{identifier}")]
  [ProducesResponseType(typeof(ModuleConfig), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(typeof(Guid), StatusCodes.Status404NotFound)]
  [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
  [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  [AuthorizeResource(AuthorizeResourceAttribute.Access.Read, AUTHORIZATION_RESOURCE_ID, ResourceType = AUTHORIZATION_RESOURCE_TYPE)]
  public async Task<ActionResult> Read([FromRoute] Guid identifier)
  {
    try
    {
      if (identifier == Guid.Empty)
      {
        return BadRequest("Wrong identifier value - value cannot be empty.");
      }

      var res = await _configStore.Read(identifier);
      if (res != null)
        return Ok(res);

      return NotFound(identifier);
    }
    catch (Exception exc)
    {
      return StatusCode(StatusCodes.Status500InternalServerError, new { errorMessage = exc.Message });
    }
  }

  [HttpGet("{identifier}/{section}")]
  [ProducesResponseType(typeof(JsonDocument), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(typeof(Guid), StatusCodes.Status404NotFound)]
  [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
  [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  [AuthorizeResource(AuthorizeResourceAttribute.Access.Read, AUTHORIZATION_RESOURCE_ID, ResourceType = AUTHORIZATION_RESOURCE_TYPE)]
  public async Task<ActionResult> Read([FromRoute] Guid identifier, [FromRoute] string section)
  {
    try
    {
      if (identifier == Guid.Empty)
      {
        return BadRequest("Wrong identifier value - value cannot be empty.");
      }

      // TODO: validate section!!
      var res = await _configStore.ReadSection(identifier, section);
      if (res != null)
        return Ok(res);

      return NotFound(identifier);
    }
    catch (Exception exc)
    {
      return StatusCode(StatusCodes.Status500InternalServerError, new { errorMessage = exc.Message });
    }
  }

  [HttpDelete("{identifier}")]
  [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(typeof(Guid), StatusCodes.Status404NotFound)]
  [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
  [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  [AuthorizeResource(AuthorizeResourceAttribute.Access.Delete, AUTHORIZATION_RESOURCE_ID, ResourceType = AUTHORIZATION_RESOURCE_TYPE)]
  public async Task<ActionResult> Delete([FromRoute] Guid identifier)
  {
    try
    {
      if (identifier == Guid.Empty)
      {
        return BadRequest("Wrong identifier value - value cannot be empty.");
      }

      var res = await _configStore.Delete(identifier);
      if (res)
        return Ok(res);

      return NotFound(identifier);
    }
    catch (Exception exc)
    {
      return StatusCode(StatusCodes.Status500InternalServerError, new { errorMessage = exc.Message });
    }
  }

}
