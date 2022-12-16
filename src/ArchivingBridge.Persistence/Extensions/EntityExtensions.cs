// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Extensions;

public static class EntityExtensions
{
  public static async Task LoadBufferItemsAsync(this ExportBundle obj, IExportBufferDbContext dbContext)
  {
    await dbContext.Entry(obj).Collection("BufferItems").LoadAsync();
  }
}