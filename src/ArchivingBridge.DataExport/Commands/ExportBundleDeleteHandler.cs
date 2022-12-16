// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Configuration;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Commands;

public class ExportBundleDeleteHandler : CommandHandlerBase, IRequestHandler<ExportBundleDelete, bool>
{
  private readonly bool _deleteReferences = true;

  /// <inheritdoc />
  public ExportBundleDeleteHandler(ILogger<ExportBundleDeleteHandler> logger, IExportBufferRepo exportBufferRepo, IOptions<RuntimeConfig> options) : base(logger, exportBufferRepo)
  {
    if (options?.Value != null)
      _deleteReferences = options.Value.DeleteBundleRefs;
  }

  /// <inheritdoc />
  public async Task<bool> Handle(ExportBundleDelete request, CancellationToken cancellationToken)
  {
    try
    {
      var res = await _exportBufferRepo.DeleteBundle(request.Identifier, _deleteReferences);

      return res;
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, null);
    }

    return false;
  }
}