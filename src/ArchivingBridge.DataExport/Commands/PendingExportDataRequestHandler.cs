// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Commands;

public class PendingExportDataRequestHandler : CommandHandlerBase, IRequestHandler<PendingExportDataRequest, ICollection<ExportDataRecord>?>
{

  public PendingExportDataRequestHandler(ILogger<PendingExportDataRequestHandler> logger, IExportBufferRepo exportBufferRepo) : base(logger, exportBufferRepo)
  {
  }

  /// <inheritdoc />
  public async Task<ICollection<ExportDataRecord>?> Handle(PendingExportDataRequest request, CancellationToken cancellationToken)
  {
    try
    {
      return await _exportBufferRepo.GetPendingBufferItems(request.ConfigKey, request.MinAge);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, null);
    }

    return null;
  }
}