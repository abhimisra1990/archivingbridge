// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Model;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive;

public class ProductionArchiveAdapter : IArchivingAdapter
{
  /// <inheritdoc />
  public bool ProcessRequest(ArchivingExportItem exportItem)
  {
    return true;
  }

  #region Private Methods

  private bool Export(ArchivingExportItem exportItem)
  {
    return false;
  }

  #endregion Private Methods
}