// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Commands;

public class ExportBundleUpdateHandler : CommandHandlerBase, IRequestHandler<ExportBundleUpdate, bool>
{
  /// <inheritdoc />
  public ExportBundleUpdateHandler(ILogger<ExportBundleUpdateHandler> logger, IExportBufferRepo exportBufferRepo) : base(logger, exportBufferRepo) { }

  /// <inheritdoc />
  public async Task<bool> Handle(ExportBundleUpdate request, CancellationToken cancellationToken)
  {
    try
    {
      var res = await _exportBufferRepo.UpdateBundle(request.Identifier, request.State, request.BufferItems, request.CustomData);

      return res;
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, null);
    }

    return false;
  }
}