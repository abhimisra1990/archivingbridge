// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.Model.Export;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;

public interface IArchivingAdapter
{
  bool ProcessRequest(ExportNotification exportNotification);

  public bool Initialize(ModuleConfig? config);

}

public delegate IArchivingAdapter ArchivingAdapterResolver(string key);
