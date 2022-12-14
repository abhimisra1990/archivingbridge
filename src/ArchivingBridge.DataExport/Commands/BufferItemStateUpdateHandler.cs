// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Commands;

public class BufferItemStateUpdateHandler : CommandHandlerBase, IRequestHandler<BufferItemStateUpdate, bool>
{
  public BufferItemStateUpdateHandler(ILogger<BufferItemStateUpdateHandler> logger, IExportBufferRepo exportBufferRepo) : base (logger, exportBufferRepo)
  { }

  /// <inheritdoc />
  public async Task<bool> Handle(BufferItemStateUpdate request, CancellationToken cancellationToken)
  {
    try
    {
      var res = await _exportBufferRepo.UpdateState(request.Identifier, request.ArchivingState, request.Message, request.CustomData, request.BundleId);
      
      // TODO: Log Debug Message ?

      return res;
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, null);
    }
    return false;
  }
}