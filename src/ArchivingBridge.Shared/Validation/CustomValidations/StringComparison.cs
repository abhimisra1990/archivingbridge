// Copyright (C) 2024 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;

namespace Bosch.Nexeed.ArchivingBridge.Validation
{
  #region enum string comparison
  public enum StringComparisonType
  {
    Equal,
    NotEqual,
    Contains,
    NotContains,
    StartsWith,
    EndsWith
  }
  #endregion

  /// <summary>
  /// Custom Validation
  /// </summary>
  public class StringComparisonAttribute : ValidationAttribute
  {
    #region Private properties
    private readonly string _comparisonValue;
    private readonly StringComparisonType _comparisonType;
    #endregion

    #region Constructor
    public StringComparisonAttribute(string comparisonValue, StringComparisonType comparisonType)
    {
      _comparisonValue = comparisonValue;
      _comparisonType = comparisonType;
    }
    #endregion

    /// <summary>
    /// Validation Method
    /// </summary>
    /// <param name="value"></param>
    /// <param name="validationContext"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
      if (!(value is string) && _comparisonValue == null)
      {
        return new ValidationResult($"The field {validationContext.DisplayName} must be a string.");
      }

      string stringValue = (string)value!;
      bool isValid = false;

      switch (_comparisonType)
      {
        case StringComparisonType.Equal:
          isValid = stringValue.Equals(_comparisonValue, StringComparison.OrdinalIgnoreCase);
          break;
        case StringComparisonType.NotEqual:
          isValid = !stringValue.Equals(_comparisonValue, StringComparison.OrdinalIgnoreCase);
          break;
        case StringComparisonType.Contains:
          isValid = stringValue.Contains(_comparisonValue, StringComparison.OrdinalIgnoreCase);
          break;
        case StringComparisonType.NotContains:
          isValid = !stringValue.Contains(_comparisonValue, StringComparison.OrdinalIgnoreCase);
          break;
        case StringComparisonType.StartsWith:
          isValid = stringValue.StartsWith(_comparisonValue, StringComparison.OrdinalIgnoreCase);
          break;
        case StringComparisonType.EndsWith:
          isValid = stringValue.EndsWith(_comparisonValue, StringComparison.OrdinalIgnoreCase);
          break;
        default:
          throw new ArgumentException($"Invalid comparison type: {_comparisonType}");
      }

      if (!isValid)
      {
        return new ValidationResult($"The field {validationContext.DisplayName} does not satisfy the comparison requirement.");
      }

      return ValidationResult.Success!;
    }
  }
}
