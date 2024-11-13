// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json;
using Bosch.Foundation.Abstractions;
using Bosch.Foundation.OpenId.Common;
using Bosch.Foundation.OpenId.Macma.Attributes;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.Validation.ModuleConfigValidations;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.WebApi;

[ApiVersion("1.0")]
[ApiController]
[Produces("application/json")]
[Route("v{version:apiVersion}/{tenantId}/config")]
public class ConfigurationController : BaseController
{
  protected const string AUTHORIZATION_RESOURCE_ID = "ArchivingBridgeConfiguration";
  protected const string AUTHORIZATION_RESOURCE_TYPE = "urn:bosch:nexeed:archivingbridge:config";

  private readonly IConfigDataRepo _configStore;
  private readonly IExportManager _exportManager;
  private readonly IConfigValidator _configValidator;

  /// <inheritdoc />
  public ConfigurationController(ILogger<ConfigurationController> logger, IConfigDataRepo configStore, IMediator mediator, ITenantAccessor tenantAccessor, IExportManager exportManager, IConfigValidator configValidator) : base(logger, mediator, tenantAccessor)
  {
    _configStore = configStore;
    _exportManager = exportManager;
    _configValidator = configValidator;
  }

  /// <summary>
  /// Update Configuration details
  /// </summary>
  /// <remark>
  /// Update Configuration details.  
  /// Update the respective configuration details based on the Identifier.
  /// </remark>
  /// <param name="identifier">The configuration is updated using the identifier parameter.</param>
  /// <returns>HttpStatusCode that represents the result of the operation.</returns>
  [HttpPut("{identifier}/activate")]
  [Consumes("application/json")]
  [ProducesResponseType(typeof(ModuleConfig), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  
  [AuthorizeResource(Privilege.Execute, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE)]
  public async Task<ActionResult> ReloadConfig([FromRoute] Guid identifier)
  {
    try
    {
      #region Input Validations.
      Dictionary<string, object> validationParams = new Dictionary<string, object>() { { nameof(identifier), identifier } };
      List<string?> errors = _configValidator.ValidateParameters(validationParams);
      if (errors.Count > 0)
        return BadRequest(errors);

      #endregion
      var cfg = await _configStore.Read(identifier);

      if (cfg == null) return NotFound(identifier);

      //var res = await _exportManager.Initialize(identifier);

      //if (!res)
        return StatusCode(StatusCodes.Status500InternalServerError, new { errorMessage = "Client module initialization failed." });
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"Error occurred on ConfigurationController: ReloadConfig : {ex.Message}");

      return StatusCode(StatusCodes.Status500InternalServerError, new { errorMessage = ex.Message });
    }

    return Ok();
  }


  /// <summary>
  /// Creates or updates the module registration.
  /// </summary>
  /// <remarks>Creates or updates the module registration for all tenants.
  /// The module registration is tenant independent, the tenantId is only used for authorization purposes.
  /// </remarks>
  /// <param name="externalId">The id (MACMA public client id) of the module to be registered.</param>
  /// <param name="request">The module with the data needed for the registration.</param>
  /// <param name="tenantId">The tenant id (only used for authorization purposes).</param>
  /// <returns>The registered module.</returns>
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
  [AuthorizeResource(Privilege.Add, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE)]
  [PublicApi]
  public async Task<ActionResult<Guid>> Create([FromBody] ModuleConfig settings)
  {
    try
    {
      #region Input Validations.

      Dictionary<string, object> validationParams = new Dictionary<string, object>() { { nameof(settings), settings } };
      List<string?> errors = _configValidator.ValidateParameters(validationParams);
      if (errors.Count > 0)
        return BadRequest(errors);

      #endregion
      var res = await _configStore.Create(settings, TenantId);
      if (res == Guid.Empty)
      {
        return Conflict($"Configuration already exists for the given module [ {settings.ModuleId} ] and the specified archive route parameters.");
      }
      else
      {
        _exportManager.Initialize(res);
      }
      // TODO: Create extension method
      return Created(new Uri($"{Request.Scheme}://{Request.Host}{Request.Path}/"), res);
    }
    catch (Exception exc)
    {
      return StatusCode(StatusCodes.Status500InternalServerError, new { errorMessage = exc.Message });
    }
  }

  /// <summary>
  /// Create or Update Configuration.
  /// </summary>
  /// <remarks>
  /// Create or Update Configuration.    
  /// Create a new configuration or update the existing one if it already exists. 
  /// </remarks>
  /// <param name="identifier">The configuration is updated using the identifier parameter.</param>
  /// <param name="settings">Configuration for insertion or update, whether new or existing.</param>
  /// <returns>Identifier of the configuration-set.</returns>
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
  [AuthorizeResource(Privilege.Modify, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE)]
  [PublicApi]
  public async Task<ActionResult<Guid>> CreateOrUpdate([FromRoute] Guid identifier, [FromBody] ModuleConfig settings)
  {
    try
    {
      #region Input Validations.
      Dictionary<string, object> validationParams = new Dictionary<string, object>() { { nameof(identifier), identifier }, { nameof(settings), settings } };
      List<string?> errors = _configValidator.ValidateParameters(validationParams);
      if (errors.Count > 0)
        return BadRequest(errors);

      #endregion
      settings.Identifier = identifier;

      var cfg = await _configStore.Read(identifier);

      if (cfg == null)
        return await Create(settings);

      await _configStore.Update(settings, identifier);

      return Ok(settings.Identifier);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"Error occurred on ConfigurationController: CreateOrUpdate : {ex.Message}");

      return StatusCode(StatusCodes.Status500InternalServerError, new { errorMessage = ex.Message });
    }
  }

  /// <summary>
  /// Update  specific configuration section within a modules' config set.
  /// </summary>
  /// <remarks>
  /// Update  specific configuration 
  /// It updates a specific section within a configuration set.
  /// </remarks>
  /// <param name="identifier">Configuration set identifier.</param>
  /// <param name="section">The section name.</param>
  /// <param name="content">Essential configuration data of the section to update.</param>
  /// <returns>HttpStatusCode that represents the result of the operation.</returns>
  [HttpPut("{identifier}/{section}")]
  [Consumes("application/json")]
  [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
  [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  [AuthorizeResource(Privilege.Modify, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE)]
  [PublicApi]
  public async Task<ActionResult> UpdateSection([FromRoute] Guid identifier, [FromRoute] string section, [FromBody] JsonDocument content)
  {
    try
    {
      #region Input Validations.

      Dictionary<string, object> validationParams = new Dictionary<string, object>() { { nameof(identifier), identifier }, { section, content } };
      List<string?> errors = _configValidator.ValidateParameters(validationParams);
      if (errors.Count > 0)
        return BadRequest(errors);

      #endregion
      var res = await _configStore.UpdateSetting(identifier, section, content);
      if (res)
        return Ok();

      return BadRequest();
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"Error occurred on ConfigurationController: UpdateSection : {ex.Message}");
      return StatusCode(StatusCodes.Status500InternalServerError, new { errorMessage = ex.Message });
    }
  }

  /// <summary>
  /// Retrieves the configuration set for a specific client module.
  /// </summary>
  /// <remarks>
  /// Retrieves the configuration. 
  /// set for a specific client module.
  /// </remarks>
  /// <param name="identifier">he configuration is retrieved using the identifier parameter.</param>
  /// <returns>(Complete) configuration-set structure for a module.</returns>
  [HttpGet("{identifier}")]
  [ProducesResponseType(typeof(ModuleConfig), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(typeof(Guid), StatusCodes.Status404NotFound)]
  [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
  [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  [AuthorizeResource(Privilege.Read, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE)]
  [PublicApi]
  public async Task<ActionResult> Read([FromRoute] Guid identifier)
  {
    try
    {
      #region Input Validations.
      Dictionary<string, object> validationParams = new Dictionary<string, object>() { { nameof(identifier), identifier } };
      List<string?> errors = _configValidator.ValidateParameters(validationParams);
      if (errors.Count > 0)
        return BadRequest(errors);
      #endregion
      var res = await _configStore.Read(identifier);
      if (res != null)
        return Ok(res);

      return NotFound(identifier);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"Error occurred on ConfigurationController: Read : {ex.Message}");

      return StatusCode(StatusCodes.Status500InternalServerError, new { errorMessage = ex.Message });
    }
  }

  /// <summary>
  /// Retrieve specific configuration section.
  /// </summary>
  /// <remarks>
  /// Retrieve specific configuration section.   
  /// The End point is responsible for Retrieval of specific section of configuration.
  /// </remarks>
  /// <param name="identifier">Identifier is used as a input parameter to retrive the configuration section.</param>
  /// <param name="section">Section is used as a input parameter to retrive the configuration section.</param>
  /// <returns>Structure of the requested configuration section.</returns>
  [HttpGet("{identifier}/{section}")]
  [ProducesResponseType(typeof(JsonDocument), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(typeof(Guid), StatusCodes.Status404NotFound)]
  [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
  [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  [AuthorizeResource(Privilege.Read, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE)]
  public async Task<ActionResult> Read([FromRoute] Guid identifier, [FromRoute] string section)
  {
    try
    {
      #region Input Validations.
      Dictionary<string, object> validationParams = new Dictionary<string, object>() { { nameof(identifier), identifier }, { nameof(section), section } };
      List<string?> errors = _configValidator.ValidateParameters(validationParams);
      if (errors.Count > 0)
        return BadRequest(errors);
      #endregion
      var res = await _configStore.ReadSection(identifier, section);
      if (res != null)
        return Ok(res);

      return NotFound(identifier);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"Error occurred on ConfigurationController: Read : {ex.Message}");

      return StatusCode(StatusCodes.Status500InternalServerError, new { errorMessage = ex.Message });
    }
  }

  /// <summary>
  /// Delete a specific configuration-set.
  /// </summary>
  /// <remarks>
  /// Delete a specific configuration-set.
  /// </remarks>
  /// <param name="identifier">The identifier acts as a parameter, and deletion will occur based on this identifier.</param>
  /// <returns>HttpStatusCode that represents the result of the operation.</returns>
  [HttpDelete("{identifier}")]
  [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(typeof(Guid), StatusCodes.Status404NotFound)]
  [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
  [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  [AuthorizeResource(Privilege.Delete, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE)]
  [PublicApi]
  public async Task<ActionResult> Delete([FromRoute] Guid identifier)
  {
    try
    {
      #region Input Validations.
      Dictionary<string, object> validationParams = new Dictionary<string, object>() { { nameof(identifier), identifier } };
      List<string?> errors = _configValidator.ValidateParameters(validationParams);
      if (errors.Count > 0)
        return BadRequest(errors);
      #endregion
      var res = await _configStore.Delete(identifier);
      if (res)
      {
        _exportManager.RemoveIdentifierFromAdapters(identifier);
        return Ok(res);
      }

      return NotFound(identifier);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"Error occurred on ConfigurationController: Delete : {ex.Message}");

      return StatusCode(StatusCodes.Status500InternalServerError, new { errorMessage = ex.Message });
    }
  }

  /// <summary>
  /// Retrieves configuration settings by module id.
  /// </summary>
  /// <remarks>
  ///Retrieves configuration settings by module id.
  /// </remarks>
  /// <param name="moduleId">Here module id asts as input parameter to retrieve Configuration settings</param> 
  /// <returns>Structure of the requested configuration section.</returns>
  [HttpGet("config-data/{moduleId}")]
  [ProducesResponseType(typeof(List<ModuleConfig>), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(typeof(Guid), StatusCodes.Status404NotFound)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  [AuthorizeResource(Privilege.Read, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE)]
  [PublicApi]
  public async Task<ActionResult> GetConfigurationData([FromRoute] string moduleId)
  {
    try
    {
      #region Input Validations. 

      Dictionary<string, object> validationParams = new Dictionary<string, object>() { { nameof(moduleId), moduleId } };
      List<string?> errors = _configValidator.ValidateParameters(validationParams);
      if (errors.Count > 0)
        return BadRequest(errors);

      #endregion

      //Get Configurations form the database for the given module id. 
      List<ModuleConfig> res = _configStore.GetConfigurationData(moduleId, TenantId).Result;
      if (res != null && res.Count > 0)
      {
        return Ok(res);
      }

      await Task.CompletedTask;
      return NotFound($"No archiving configuration found for the specified 'moduleId:{moduleId}'");
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"Error occurred on ConfigurationController: GetConfigurationData : {ex.Message}");
      return StatusCode(StatusCodes.Status500InternalServerError, new { errorMessage = ex.Message });
    }
  }

  /// <summary>
  /// Retrieves route parameter settings by module id.
  /// </summary>
  /// <remarks>
  /// Retrieves route parameter settings by module id.
  /// </remarks>
  /// <param name="moduleId">Module id is used as parameter which is used to retrieve the route parameters </param> 
  /// <returns>Structure of the requested configuration route params.</returns>
  [HttpGet("module-config/{moduleId}")]
  [ProducesResponseType(typeof(List<ModuleConfigDto>), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(typeof(Guid), StatusCodes.Status404NotFound)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  [AuthorizeResource(Privilege.Read, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE)]
  [PublicApi]
  public async Task<ActionResult> GetModuleConfig([FromRoute] string moduleId)
  {
    try
    {
      #region Input Validations. 

      Dictionary<string, object> validationParams = new Dictionary<string, object>() { { nameof(moduleId), moduleId } };
      List<string?> errors = _configValidator.ValidateParameters(validationParams);
      if (errors.Count > 0)
        return BadRequest(errors);

      #endregion

      //Get Route Params form the database for the given module id. 
      List<ModuleConfigDto> res = await _configStore.GetModuleConfiguration(moduleId, TenantId);
      if (res != null && res.Count > 0)
      {
        return Ok(res);
      }

      return NotFound($"No route params configuration found for the specified 'moduleId: {moduleId}'");
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"Error occurred on ConfigurationController:  GetModuleConfig: {ex.Message}");
      return StatusCode(StatusCodes.Status500InternalServerError, new { errorMessage = ex.Message });
    }
  }

}
