// Copyright (C) 2024 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;

namespace Bosch.Nexeed.ArchivingBridge.Validation
{
  /// <summary>
  /// Validation Service Interface.
  /// </summary>
  public interface IValidationService
  {
    List<ValidationResult> Validate<T>(T model);
    List<ValidationResult> ValidateGuidId(string paramName, Guid Identifier, List<ValidationResult> validationResults);
    List<ValidationResult> ValidateString(string paramName, string paramValue, List<ValidationResult> validationResults, int maxStringLength= 100);
    List<ValidationResult> ValidateArchiveRouteParameters(Dictionary<string, string> ArchiveRouteParameters);
  }
}
