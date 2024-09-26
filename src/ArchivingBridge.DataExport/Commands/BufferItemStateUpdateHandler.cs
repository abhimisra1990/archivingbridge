// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Commands;

public class BufferItemStateUpdateHandler : CommandHandlerBase, IRequestHandler<BufferItemStateUpdate, bool>
{
  public BufferItemStateUpdateHandler(ILogger<BufferItemStateUpdateHandler> logger, IServiceScopeFactory serviceScopeFactory) : base(logger, serviceScopeFactory)
  { }

  /// <inheritdoc />
  public async Task<bool> Handle(BufferItemStateUpdate request, CancellationToken cancellationToken)
  {
    try
    {
      using var scope = _serviceScopeFactory.CreateScope();

      var repo = scope.ServiceProvider.GetService<IExportBufferRepo>()!;

      return await repo.UpdateState(request.Identifier, request.ArchivingState, request.Message, request.CustomData, request.BundleId); ;
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "An error occurred while handling the buffer item state update.");
    }
    return false;
  }
}
