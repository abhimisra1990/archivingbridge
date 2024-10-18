// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json;
using Bosch.Foundation.Abstractions;
using Bosch.Foundation.Logging.Extensions;
using Bosch.Foundation.OpenId.Common;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.Validation.ModuleConfigValidations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
  public ConfigurationController(ILogger<ConfigurationController> logger, IConfigDataRepo configStore, IMediator mediator, ITenantAccessor tenantAccessor, IExportManager exportManager, IConfigValidator configValidator, IAuthorizationService authorizationService) : base(logger, mediator, tenantAccessor, authorizationService)
  {
    _configStore = configStore;
    _exportManager = exportManager;
    _configValidator = configValidator;
  }

  /// <summary>
  /// Forces the (re-) initialization of a specific configuration-set 
  /// </summary>
  /// <param name="identifier">Identifier of of the configuration-set to activate.</param>
  /// <returns>HttpStatusCode that represents the result of the operation.</returns>
  [HttpPut("{identifier}/activate")]
  [Consumes("application/json")]
  [ProducesResponseType(typeof(ModuleConfig), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  public async Task<ActionResult> ReloadConfig([FromRoute] Guid identifier)
  {
    try
    {

      if (!await IsAuthorized(Privilege.Execute, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE))
      {
        return Forbid();
      }

      #region Input Validations.
      var validationParams = new Dictionary<string, object>() { { nameof(identifier), identifier } };
      var errors = _configValidator.ValidateParameters(validationParams);
      if (errors.Count > 0)
      {
        _logger.LogSecurityWarning(SecurityLogExtensions.SecurityEvents.INPUT_VALIDATION_FAILED, "Input Validation Failed.", errors);

        return BadRequest(errors);
      }

      #endregion
      var cfg = await _configStore.Read(identifier);

      if (cfg == null) return NotFound(identifier);

      var res = await _exportManager.Initialize(identifier);

      if (!res)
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
  /// Creates a new configuration-set for a client module (= application that provides data to be transferred to a specific long-archiving system).
  /// </summary>
  /// <param name="settings">(Complete) configuration set for the new client module (incl. settings for the target system adapter configuration data).</param>
  /// <returns>Identifier of the newly created configuration-set.</returns>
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
  public async Task<ActionResult<Guid>> Create([FromBody] ModuleConfig settings)
  {
    try
    {

      if (!await IsAuthorized(Privilege.Add, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE))
      {
        return Forbid();
      }

      #region Input Validations.

      var validationParams = new Dictionary<string, object>() { { nameof(settings), settings } };
      var errors = _configValidator.ValidateParameters(validationParams);
      if (errors.Count > 0)
      {
        _logger.LogSecurityWarning(SecurityLogExtensions.SecurityEvents.INPUT_VALIDATION_FAILED, "Input Validation Failed.", errors);
        return BadRequest(errors);
      }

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
  /// Creates or updates a (new) configuration-set for a client module (= application that provides data to be transferred to a specific long-archiving system).
  /// </summary>
  /// <param name="identifier">Identifier of the modules' configuration set.</param>
  /// <param name="settings">(Complete) configuration set for the new client module (incl. settings for the target system adapter configuration data).</param>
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
  public async Task<ActionResult<Guid>> CreateOrUpdate([FromRoute] Guid identifier, [FromBody] ModuleConfig settings)
  {
    try
    {
      if (!await IsAuthorized(Privilege.Modify, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE))
      {
        return Forbid();
      }

      #region Input Validations.
      var validationParams = new Dictionary<string, object>() { { nameof(identifier), identifier }, { nameof(settings), settings } };
      var errors = _configValidator.ValidateParameters(validationParams);
      if (errors.Count > 0)
      {
        _logger.LogSecurityWarning(SecurityLogExtensions.SecurityEvents.INPUT_VALIDATION_FAILED, "Input Validation Failed.", errors);

        return BadRequest(errors);
      }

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
  /// Updates a specific configuration section within a modules' config set.
  /// </summary>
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
  public async Task<ActionResult> UpdateSection([FromRoute] Guid identifier, [FromRoute] string section, [FromBody] JsonDocument content)
  {
    try
    {
      if (!await IsAuthorized(Privilege.Modify, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE))
      {
        return Forbid();
      }

      #region Input Validations.

      var validationParams = new Dictionary<string, object>() { { nameof(identifier), identifier }, { section, content } };
      var errors = _configValidator.ValidateParameters(validationParams);
      if (errors.Count > 0)
      {
        _logger.LogSecurityWarning(SecurityLogExtensions.SecurityEvents.INPUT_VALIDATION_FAILED, "Input Validation Failed.", errors);

        return BadRequest(errors);
      }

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
  /// Gets the configuration-set for a specific client module.
  /// </summary>
  /// <param name="identifier">Identifier of the configuration-set.</param>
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
  public async Task<ActionResult> Read([FromRoute] Guid identifier)
  {
    try
    {
      if (!await IsAuthorized(Privilege.Read, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE))
      {
        return Forbid();
      }

      #region Input Validations.
      var validationParams = new Dictionary<string, object>() { { nameof(identifier), identifier } };
      var errors = _configValidator.ValidateParameters(validationParams);
      if (errors.Count > 0)
      {
        _logger.LogSecurityWarning(SecurityLogExtensions.SecurityEvents.INPUT_VALIDATION_FAILED, "Input Validation Failed.", errors);

        return BadRequest(errors);
      }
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
  /// Gets a specific configuration section for a client module.
  /// </summary>
  /// <param name="identifier">Identifier of the configuration-set</param>
  /// <param name="section">The section name.</param>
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
  public async Task<ActionResult> Read([FromRoute] Guid identifier, [FromRoute] string section)
  {
    try
    {
      if (!await IsAuthorized(Privilege.Read, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE))
      {
        return Forbid();
      }

      #region Input Validations.
      var validationParams = new Dictionary<string, object>() { { nameof(identifier), identifier }, { nameof(section), section } };
      var errors = _configValidator.ValidateParameters(validationParams);
      if (errors.Count > 0)
      {
        _logger.LogSecurityWarning(SecurityLogExtensions.SecurityEvents.INPUT_VALIDATION_FAILED, "Input Validation Failed.", errors);

        return BadRequest(errors);
      }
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
  /// Deletes a specific configuration-set.
  /// </summary>
  /// <param name="identifier">Configuration-set identifier.</param>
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
  public async Task<ActionResult> Delete([FromRoute] Guid identifier)
  {
    try
    {
      if (!await IsAuthorized(Privilege.Delete, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE))
      {
        return Forbid();
      }

      #region Input Validations.
      var validationParams = new Dictionary<string, object>() { { nameof(identifier), identifier } };
      var errors = _configValidator.ValidateParameters(validationParams);
      if (errors.Count > 0)
      {
        _logger.LogSecurityWarning(SecurityLogExtensions.SecurityEvents.INPUT_VALIDATION_FAILED, "Input Validation Failed.", errors);

        return BadRequest(errors);
      }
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
  /// Gets configuration settings by module Id.
  /// </summary>
  /// <param name="moduleId">Module Id of the configuration </param> 
  /// <returns>Structure of the requested configuration section.</returns>
  [HttpGet("config-data/{moduleId}")]
  [ProducesResponseType(typeof(List<ModuleConfig>), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(typeof(Guid), StatusCodes.Status404NotFound)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  [AuthorizeResource(Privilege.Read, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE)]
  public async Task<ActionResult> GetConfigurationData([FromRoute] string TenantId, [FromRoute] string moduleId)
    {
    try
    {
      if (!await IsAuthorized(Privilege.Read, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE))
      {
        return Forbid();
      }

      #region Input Validations. 

      var validationParams = new Dictionary<string, object>() { { nameof(moduleId), moduleId } };
      var errors = _configValidator.ValidateParameters(validationParams);
      if (errors.Count > 0)
      {
        _logger.LogSecurityWarning(SecurityLogExtensions.SecurityEvents.INPUT_VALIDATION_FAILED, "Input Validation Failed.", errors);

        return BadRequest(errors);
      }

      #endregion

      //Get Configurations form the database for the given module id. 
      var res = _configStore.GetConfigurationData(moduleId, TenantId).Result;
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
  /// Gets route params setting by module Id.
  /// </summary>
  /// <param name="moduleId">Module Id of the configuration </param> 
  /// <returns>Structure of the requested configuration route params.</returns>
  [HttpGet("module-config/{moduleId}")]
  [ProducesResponseType(typeof(List<ModuleConfigDto>), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  [ProducesResponseType(StatusCodes.Status401Unauthorized)]
  [ProducesResponseType(StatusCodes.Status403Forbidden)]
  [ProducesResponseType(typeof(Guid), StatusCodes.Status404NotFound)]
  [ProducesResponseType(StatusCodes.Status500InternalServerError)]
  public async Task<ActionResult> GetModuleConfig([FromRoute] string moduleId)
  {
    try
    {
      if (!await IsAuthorized(Privilege.Read, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE))
      {
        return Forbid();
      }

      #region Input Validations. 

      var validationParams = new Dictionary<string, object>() { { nameof(moduleId), moduleId } };
      var errors = _configValidator.ValidateParameters(validationParams);
      if (errors.Count > 0)
      {
        _logger.LogSecurityWarning(SecurityLogExtensions.SecurityEvents.INPUT_VALIDATION_FAILED, "Input Validation Failed.", errors);

        return BadRequest(errors);
      }

      #endregion

      //Get Route Params form the database for the given module id. 
      var res = await _configStore.GetModuleConfiguration(moduleId, TenantId);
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
