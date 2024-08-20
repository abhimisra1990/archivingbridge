// Copyright (C) 2024 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;

namespace Bosch.Nexeed.ArchivingBridge.Validation
{
  /// <summary>
  /// Max count validation for dictionary
  /// </summary>
  public class ValidateDictionaryCountAttribute : ValidationAttribute
  {
    #region Private properties
    private readonly int _maxCount;
    private readonly string _propertyName;
    #endregion

    #region Constructor
    public ValidateDictionaryCountAttribute(int maxCount, string propertyName = "")
    {
      _maxCount = maxCount;
      _propertyName = propertyName;
    }
    #endregion

    /// <summary>
    /// Validate Max count configured
    /// </summary>
    /// <param name="value"></param>
    /// <param name="validationContext"></param>
    /// <returns></returns>
    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
      if (value is Dictionary<string, string> dictionary && dictionary.Count > _maxCount)
      {
        return new ValidationResult($"The {_propertyName} count exceeding the maximum limit configured. MaxLimit: {_maxCount}.");
      }
      return ValidationResult.Success!;
    }
  }

  /// <summary>
  /// Max Length validation for dictionary
  /// </summary>
  public class ValidateDictionaryLengthAttribute : ValidationAttribute
  {
    #region Private properties
    private readonly int _maxLength;
    private readonly string _propertyName;
    #endregion

    #region Constructor
    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="maxLength"></param>
    public ValidateDictionaryLengthAttribute(int maxLength, string propertyName = "")
    {
      _maxLength = maxLength;
      _propertyName = propertyName;
    }
    #endregion

    /// <summary>
    /// Validate Max Length configured
    /// </summary>
    /// <param name="value"></param>
    /// <param name="validationContext"></param>
    /// <returns></returns>
    protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
    {
      if (value is Dictionary<string, string> dictionary)
      {
        string dictString = string.Join(",", dictionary);
        if (dictString.Length > _maxLength)
        {
          return new ValidationResult($"The {_propertyName} length exceeding the max length configured. Max Length: {_maxLength}.");
        }
      }
      return ValidationResult.Success!;
    }
  }

}
