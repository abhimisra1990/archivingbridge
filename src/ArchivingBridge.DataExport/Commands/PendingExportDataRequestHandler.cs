// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Commands;

public class PendingExportDataRequestHandler : CommandHandlerBase, IRequestHandler<PendingExportDataRequest, ICollection<ExportDataRecord>?>
{

  public PendingExportDataRequestHandler(ILogger<PendingExportDataRequestHandler> logger, IServiceScopeFactory serviceScopeFactory) : base(logger, serviceScopeFactory)
  { }

  /// <inheritdoc />
  public async Task<ICollection<ExportDataRecord>?> Handle(PendingExportDataRequest request, CancellationToken cancellationToken)
  {
    try
    {
      using var scope = _serviceScopeFactory.CreateScope();

      var repo = scope.ServiceProvider.GetService<IExportBufferRepo>()!;

      return await repo.GetPendingBufferItems(request.ConfigKey, request.MinAge);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "An error occurred while handling the pending export data request.");
    }

    return null;
  }
}
