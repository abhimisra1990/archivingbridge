// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.
namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
/// <summary>
/// this is for CusomParameters
/// </summary>
public class CustomParametersConfiguration
{
  /// <summary>
  /// Gets or sets the retry limit.
  /// </summary>
  public int RetryLimit { get; set; }

  /// <summary>
  /// Gets or sets the retry interval.
  /// </summary>
  public TimeSpan RetryInterval { get; set; }
}
