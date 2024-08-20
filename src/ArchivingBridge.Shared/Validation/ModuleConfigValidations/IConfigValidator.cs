// Copyright (C) 2024 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Validation.ModuleConfigValidations
{
  /// <summary>
  /// Validation
  /// </summary>
  public interface IConfigValidator
  {
    List<string?> ValidateParameters(Dictionary<string, object> parameters);
  }
}
