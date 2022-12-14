// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Commands;

public class ExportBundleDeleteHandler : CommandHandlerBase, IRequestHandler<ExportBundleDelete, bool>
{
  /// <inheritdoc />
  public ExportBundleDeleteHandler(ILogger<ExportBundleDeleteHandler> logger, IExportBufferRepo exportBufferRepo) : base(logger, exportBufferRepo) { }

  /// <inheritdoc />
  public async Task<bool> Handle(ExportBundleDelete request, CancellationToken cancellationToken)
  {
    try
    {
      var res = await _exportBufferRepo.DeleteBundle(request.Identifier);

      return res;
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, null);
    }

    return false;
  }
}