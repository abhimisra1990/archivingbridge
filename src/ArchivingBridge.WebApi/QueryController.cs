// Copyright (C) 2023 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json.Serialization;
using Bosch.Foundation.Abstractions;
using Bosch.Foundation.OpenId.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.WebApi;

[ApiVersion("1.0")]
[ApiController]
[Produces("application/json")]
[Route("archiving-api/v{version:apiVersion}/{tenantId}/query")]
[Authorize]
public class QueryController : BaseController
{
  protected const string AUTHORIZATION_RESOURCE_ID = "ArchivingBridgeQuery";
  protected const string AUTHORIZATION_RESOURCE_TYPE = "urn:bosch:nexeed:archivingbridge:query";
  /// <inheritdoc />
  public QueryController(ILogger<QueryController> logger, IMediator mediator, ITenantAccessor tenantAccessor, IAuthorizationService authorizationService) : base(logger, mediator, tenantAccessor, authorizationService) { }

  [HttpPost("{moduleId}")]
  [Consumes("application/json")]
  [ProducesResponseType(typeof(QueryResponse), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  public async Task<ActionResult<QueryResponse>> Execute([FromRoute] string moduleId, [FromBody] QueryDefinition queryDef)
  {
    if (!await IsAuthorized(Privilege.Execute, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE))
    {
      return Forbid();
    }

    return Ok(new QueryResponse());
  }

  [HttpGet("{moduleId}/{queryId}")]
  [Consumes("application/json")]
  [ProducesResponseType(typeof(QueryResponse), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  public async Task<ActionResult<QueryResponse>> GetResult([FromRoute] string moduleId, [FromRoute] Guid queryId)
  {
    if (!await IsAuthorized(Privilege.Execute, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE))
    {
      return Forbid();
    }
    return Ok(new QueryResponse());
  }

}

public class QueryDefinition
{
  [JsonPropertyName("identifier")]
  public Guid Identifier { get; set; }

  [JsonPropertyName("runAsync")]
  public bool RunAsync { get; set; }

  [JsonPropertyName("conditions")]
  public List<QueryCondition>? Conditions { get; set; }
}

public class QueryCondition
{
  [JsonPropertyName("id")]
  public string Id { get; set; } = string.Empty;

  [JsonPropertyName("field")]
  public string Field { get; set; } = string.Empty;

  [JsonPropertyName("comparer")]
  public string? Comparer { get; set; }

  [JsonPropertyName("value")]
  public string? Value { get; set; }

  [JsonPropertyName("values")]
  public List<string>? Values { get; set; }

  [JsonPropertyName("combintor")]
  public string Combinator { get; set; } = string.Empty;

  [JsonPropertyName("cRef")]
  public string? ConditionRefeference { get; set; }

  [JsonPropertyName("conditions")]
  public List<QueryCondition>? Conditions { get; set; }
}

public class QueryResponse
{
  [JsonPropertyName("identifier")]
  public Guid Identifier { get; set; }

  [JsonPropertyName("queryState")]
  public int ExecutionState { get; set; }

  [JsonPropertyName("results")]
  public List<ArchiveItem>? Results { get; set; }
}

public class ArchiveItem
{
  [JsonPropertyName("itemId")]
  public string ItemId { get; set; } = string.Empty;

  [JsonPropertyName("metaInfos")]
  public Dictionary<string, string>? MetaInfos { get; set; }
}
