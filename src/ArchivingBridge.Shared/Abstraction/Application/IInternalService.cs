// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.Application;

public interface IInternalService
{
  Task StartAsync();
  Task StopAsync();
}
