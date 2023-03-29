// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Model.Export;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;

public interface IExportManager : IDisposable
{
  bool Start();
  void Stop();

  void Process(ExportNotification exportNotification);
}
