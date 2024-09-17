// Copyright (C) 2023 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text;
using System.Text.Json;
using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Model;
using Microsoft.Extensions.Logging;
using NJsonSchema;

namespace Bosch.Nexeed.ArchivingBridge.DataExport;

/// <summary>
/// MetaDataValidator class. Implements interface <see cref="ISchemaValidator"/>.
/// Provides JSON schema validation using the "NJsonSchema" package.
/// </summary>
public class MetaDataValidator : ISchemaValidator
{
  private readonly ILogger<MetaDataValidator> _logger;
  private readonly Dictionary<Guid, JsonSchema> _schemas = new();

  /// <summary>
  /// Creates a new instance of type <see cref="MetaDataValidator"/>.
  /// </summary>
  /// <param name="logger">Logger instance.</param>
  public MetaDataValidator(ILogger<MetaDataValidator> logger)
  {
    _logger = logger;
  }

  #region ISchemaValidator Members

  /// <inheritdoc />
  public void RegisterSchema(Guid schemaId, JsonDocument sourceSchema)
  {
    _logger.LogDebug($"Registering schema with ID: {schemaId}");

    _schemas[schemaId] = JsonSchema.FromJsonAsync(sourceSchema.RootElement.GetRawText()).GetAwaiter().GetResult();
  }

  /// <inheritdoc />
  public ProcResult Validate(Guid schemaId, string jsonData)
  {
    _logger.LogDebug($"Validating data against schema with ID: {schemaId}");

    var res = new ProcResult();
    try
    {
      if (!_schemas.ContainsKey(schemaId)) return res.Update(ResponseCodes.ArchivingExportRequest.NoSchemaAvailable, $"No schema definition available for provided ID [ {schemaId} ]");

      var schema = _schemas[schemaId];

      var validationErrors = schema.Validate(jsonData);

      Console.WriteLine($"MetaDataValidator.cs : Validate: validationErrors : {validationErrors.Count}");
      if (validationErrors.Any())
      {
        var sb = new StringBuilder();
        foreach (var ve in validationErrors)
        {
          sb.Append(ve.ToString())
            .AppendLine();
        }

        return res.Update(ResponseCodes.ArchivingExportRequest.SchemaValidationError, sb.ToString());
      }
    }
    catch (Exception ex)
    {
      Console.WriteLine("MetaDataValidator.cs : Validate:  " + ex.Message);
      _logger.LogError(ex, $"Error Occured on MetaDataValidator.cs : Validate: {ex.Message}");
      return res.Update(ResponseCodes.ArchivingExportRequest.SchemaValidationFailed, ex.Message);
    }

    return new ProcResult();
  }

  #endregion

  /// <summary>
  /// Checks of there is registered json schema definition for the provided ID.
  /// </summary>
  /// <param name="schemaId">The ID of a specific json schema definition.</param>
  /// <returns><c>true</c> if there an appropriate schema registration; otherwise <c>false</c> </returns>
  public bool IsRegistered(Guid schemaId)
  {
    return _schemas.ContainsKey(schemaId);
  }

}
