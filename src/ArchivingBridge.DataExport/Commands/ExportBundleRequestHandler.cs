// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Commands;

public class ExportBundleRequestHandler : CommandHandlerBase, IRequestHandler<ExportBundleRequest, List<ExportDataBundle>>
{
  /// <inheritdoc />
  public ExportBundleRequestHandler(ILogger<ExportBundleRequestHandler> logger, IExportBufferRepo exportBufferRepo) : base(logger, exportBufferRepo) { }

  /// <inheritdoc />
  public async Task<List<ExportDataBundle>> Handle(ExportBundleRequest request, CancellationToken cancellationToken)
  {
    try
    {
      var res = await _exportBufferRepo.GetBundles(request.ConfigKey,  request.State, request.MinAge);

      return res;
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, null);
    }

    return null;
  }
}