// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Commands;

public class ExportBundleCreateHandler : CommandHandlerBase, IRequestHandler<ExportBundleCreate, Guid>
{
  /// <inheritdoc />
  public ExportBundleCreateHandler(ILogger<ExportBundleCreateHandler> logger, IExportBufferRepo exportBufferRepo) : base(logger, exportBufferRepo) { }

  /// <inheritdoc />
  public async Task<Guid> Handle(ExportBundleCreate request, CancellationToken cancellationToken)
  {
    try
    {
      var res = await _exportBufferRepo.CreateBundle(request.Identifier, request.ConfigKey, request.State, request.BufferItems, request.CustomData);

      return res;
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, null);
    }

    return Guid.Empty;
  }
}