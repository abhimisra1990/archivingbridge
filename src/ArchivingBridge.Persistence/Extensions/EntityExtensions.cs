// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Extensions;

public static class EntityExtensions
{
  private const string PROP_BUFFERITEMS = "BufferItems";
  private const string PROP_TRXITEM = "ExportTrxItem";

  public static async Task LoadBufferItemsAsync(this ExportBundle obj, IExportBufferDbContext dbContext)
  {
    await dbContext.Entry(obj)
                   .Collection(PROP_BUFFERITEMS)
                   .LoadAsync();
  }

  public static void LoadBufferItemTrx(this ExportBufferItem obj, IExportBufferDbContext dbContext)
  {
    dbContext.Entry(obj)
                   .Reference(PROP_TRXITEM)
                   .Load();
  }

  public static IQueryable<T> If<T>(
    this IQueryable<T> obj,
    bool condition,
    Func<IQueryable<T>, IQueryable<T>> query)
  {
    return condition ? query(obj) : obj;
  }
}
