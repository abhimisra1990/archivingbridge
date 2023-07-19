// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Configuration;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Commands;

public class ExportBundleDeleteHandler : CommandHandlerBase, IRequestHandler<ExportBundleDelete, bool>
{
  private readonly bool _deleteReferences = true;

  /// <inheritdoc />
  public ExportBundleDeleteHandler(ILogger<ExportBundleDeleteHandler> logger, IServiceScopeFactory serviceScopeFactory, IOptions<RuntimeConfig> options) : base(logger, serviceScopeFactory)
  {
    if (options.Value != null)
      _deleteReferences = options.Value.DeleteBundleRefs;
  }

  /// <inheritdoc />
  public async Task<bool> Handle(ExportBundleDelete request, CancellationToken cancellationToken)
  {
    try
    {
      _logger.LogDebug($"In ExportBundleDeleteHandler.Handle(), before _serviceScopeFactory.CreateScope().");

      using var scope = _serviceScopeFactory.CreateScope();

      var repo = scope.ServiceProvider.GetService<IExportBufferRepo>()!;

      _logger.LogDebug($"In ExportBundleDeleteHandler.Handle(), before repo.Create().");

      return await repo.DeleteBundle(request.Identifier, _deleteReferences);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, null);
    }

    return false;
  }
}