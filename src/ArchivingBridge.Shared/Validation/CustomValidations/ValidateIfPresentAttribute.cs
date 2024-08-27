// Copyright (C) 2024 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace Bosch.Nexeed.ArchivingBridge.Validation.CustomValidations
{
  public class ValidateIfPresentAttribute : ValidationAttribute
  {
    private readonly string _propertyName;

    #region Constructor
    public ValidateIfPresentAttribute(string propertyName)
    {
      _propertyName = propertyName;
    }
    #endregion
    /// <summary>
    /// Validation for required field if present in the JsonObject.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="validationContext"></param>
    /// <returns></returns>
    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
      string? jsonString = validationContext.Items["JsonString"]?.ToString();
      if (jsonString == null)
        return new ValidationResult("Invalid input. Please check the request and try again.");

      using (JsonDocument document = JsonDocument.Parse(jsonString))
      {
        // Validate if the property exists in the JSON
        if (document.RootElement.TryGetProperty(_propertyName, out JsonElement _))
        {
          // Ensure the property is a non-null, non-empty dictionary
          if (value is Dictionary<string, string> dictionary && dictionary.Count > 0)
          {
            return ValidationResult.Success!;
          }
          return new ValidationResult($"{_propertyName} must be a non-empty dictionary if present in the request.");
        }
      }

      return ValidationResult.Success!;
    }
  }
}
