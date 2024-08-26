// Copyright (C) 2024 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;

namespace Bosch.Nexeed.ArchivingBridge.Validation
{

  /// <summary>
  /// Validation service for validating all inputs. 
  /// </summary>
  public class ValidationService : IValidationService
  {

    #region Constants
    private const int DEFAULT_STRING_LENGTH = 100;
    #endregion
    /// <summary>
    /// Data Annotation validation method for models.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="model"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public List<ValidationResult> Validate<T>(T model)
    {
      var results = new List<ValidationResult>();    
      var context = new ValidationContext(model, serviceProvider: null, items: null);
      Validator.TryValidateObject(model, context, results, validateAllProperties: true);
      return results;
    }

    /// <summary>
    /// / validate archiveRouteParameters
    /// </summary>
    /// <param name="ArchiveRouteParameters"></param>
    /// <returns></returns>
    public List<ValidationResult> ValidateArchiveRouteParameters(Dictionary<string, string> ArchiveRouteParameters)
    {
      var results = new List<ValidationResult>();

      // Validate the count of items in archiveRouteParameters
      if (ArchiveRouteParameters != null)
      {
        if (ArchiveRouteParameters.Count == 0 && ArchiveRouteParameters.Count > 5)
        {
          results.Add(new ValidationResult("archiveRouteParameters must contain at least 1 items. and not greater than 5"));
        }
      }
      else
      {
        results.Add(new ValidationResult("Invalid archiveRouteParameters "));
      }
      return results;
    }

    /// <summary>
    /// Validate all Guid identifiers. 
    /// </summary>
    /// <param name="Identifiers"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public List<ValidationResult> ValidateGuidId(string paramName, Guid Identifier, List<ValidationResult> validationResults)
    {
      if (validationResults == null)
        validationResults = new List<ValidationResult>();

      if (Identifier == Guid.Empty)
      {
        validationResults.Add(new ValidationResult($"Invalid Identifier {paramName}"));
      }
      return validationResults;
    }

    /// <summary>
    /// Validate String
    /// </summary>
    /// <param name="inputParameter"></param>
    /// <param name="maxStringLength"></param>
    /// <returns>List<ValidationResult></returns>
    public List<ValidationResult> ValidateString(string paramName, string paramValue, List<ValidationResult> validationResults, int maxStringLength = DEFAULT_STRING_LENGTH)
    {
      if(validationResults==null)
        validationResults = new List<ValidationResult>();

      if (string.IsNullOrWhiteSpace(paramValue) || paramValue.Length > maxStringLength)
      {
        validationResults.Add(new ValidationResult($"Input parameter {paramName} cannot be null or empty and must be less than {maxStringLength} characters."));
      }
      return validationResults;
    }
  }
}
