// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Model;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;

public interface IArchivingAdapter
{
  bool ProcessRequest(ArchivingExportItem exportItem);
}

public delegate IArchivingAdapter ArchiveAdapterResolver(string key);
