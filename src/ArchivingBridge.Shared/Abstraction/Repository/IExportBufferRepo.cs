// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Model.Export;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;

public interface IExportBufferRepo
{
  Task<ExportDataRecord> Acquire (Guid recordId, string? instanceId);

  Task<bool> UpdateState(Guid recordId, ExportState state, string? message, string? customData = null, Guid? bundleId = null);

  Task<ICollection<ExportDataRecord>?> GetPendingBufferItems(Guid configKey, int minAge);

  Task<Guid> Create (ExportDataRecord record);

  Task<Guid> CreateBundle (Guid identifier, Guid configKey, ExportBundleState? state, List<Guid>? bufferItems = null, string? customData = null);

  Task<List<ExportDataBundle>> GetBundles (Guid configKey, ExportBundleState? state, int? minAge = null);

  Task<bool> UpdateBundle(Guid identifier, ExportBundleState? state = null, List<Guid>? bufferItems = null, string? customData = null);

  Task<bool> DeleteBundle(Guid identifier, bool includeReferences = true);

  Task<bool?> DeleteBufferItem(Guid identifier);
}
