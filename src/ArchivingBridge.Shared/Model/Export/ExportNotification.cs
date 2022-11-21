// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using MediatR;

namespace Bosch.Nexeed.ArchivingBridge.Model.Export;

public class ExportNotification : INotification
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
