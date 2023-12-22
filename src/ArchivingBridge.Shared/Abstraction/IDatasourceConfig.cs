// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Abstraction;

public interface IDatasourceConfig
{
  string GetConnectionString(string key);
}
