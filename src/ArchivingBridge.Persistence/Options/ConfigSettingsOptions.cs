// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Options;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Options;

public class ConfigSettingsOptions : DatasourceOptions
{
  /// <summary>
  /// Gets or sets the user table configuration.
  /// </summary>
  public DbTableConfig ConfigSetting { get; set; } = new("ABR_CFG_SETTINGS");

}
