// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;

public interface IExportManager : IDisposable
{
  bool Start();
  void Stop();
}
