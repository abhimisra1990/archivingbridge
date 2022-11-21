// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Commands;

public class ExportDataRecordRequestHandler : IRequestHandler<ExportDataRecordRequest, ExportDataRecord>
{
  private readonly ILogger<ExportDataRecordRequestHandler> _logger;
  private readonly IExportBufferRepo _exportBufferRepo;

  public ExportDataRecordRequestHandler(ILogger<ExportDataRecordRequestHandler> logger, IExportBufferRepo exportBufferRepo)
  {
    _logger = logger;
    _exportBufferRepo = exportBufferRepo;
  }

  /// <inheritdoc />
  public async Task<ExportDataRecord> Handle(ExportDataRecordRequest request, CancellationToken cancellationToken)
  {
    try
    {
      return await _exportBufferRepo.Acquire(request.RecordIdentifier, request.InstanceId);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, null);
    }

    return null;
  }
}