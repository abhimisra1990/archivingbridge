// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Model.Export;

public class ExportNotification
{
  /// <summary>
  /// Gets or sets the identifier of the related export buffer DB record identifier.
  /// </summary>
  public Guid Identifier { get; set; }

  /// <summary>
  /// Gets or sets the configuration key that is associated with the current export request.
  /// </summary>
  public Guid ConfigKey { get; set; }
}
