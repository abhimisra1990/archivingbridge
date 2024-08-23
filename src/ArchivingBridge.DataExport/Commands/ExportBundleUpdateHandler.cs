// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Commands;

public class ExportBundleUpdateHandler : CommandHandlerBase, IRequestHandler<ExportBundleUpdate, bool>
{
  /// <inheritdoc />
  public ExportBundleUpdateHandler(ILogger<ExportBundleUpdateHandler> logger, IServiceScopeFactory serviceScopeFactory) : base(logger, serviceScopeFactory) { }

  /// <inheritdoc />
  public async Task<bool> Handle(ExportBundleUpdate request, CancellationToken cancellationToken)
  {
    try
    {
      using var scope = _serviceScopeFactory.CreateScope();

      var repo = scope.ServiceProvider.GetService<IExportBufferRepo>()!;

      return await repo.UpdateBundle(request.Identifier, request.State, request.BufferItems, request.CustomData);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "An error occurred while updating the export bundle.");
    }

    return false;
  }
}
