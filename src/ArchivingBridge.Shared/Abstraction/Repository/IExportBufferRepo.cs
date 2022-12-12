// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Model.Export;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;

public interface IExportBufferRepo
{
  Task<ExportDataRecord> Acquire (Guid recordId, string? instanceId);

  Task<bool> UpdateState(Guid recordId, ExportState state, string? message);

  Task<Guid> Create (ExportDataRecord record);
}
