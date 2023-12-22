// Copyright (C) 2023 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Model;

namespace Bosch.Nexeed.ArchivingBridge.Extensions;

/// <summary>
/// Extension class for shared model definitions.
/// </summary>
public static class ModelExtensions
{
  /// <summary>
  /// Checks if current object state represents a "success".
  /// </summary>
  /// <param name="obj"><see cref="ProcResult"/> instance.</param>
  /// <returns><c>True</c> if current <see cref="ProcResult.ErrorCode"/> equals 0 (SUCCESS), otherwise <c>false</c>.</returns>
  public static bool Success(this ProcResult obj)
  {
    return obj.ErrorCode == 0;
  }
}
