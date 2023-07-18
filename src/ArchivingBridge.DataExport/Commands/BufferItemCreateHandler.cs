// Copyright (C) 2023 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Commands;

public class BufferItemCreateHandler : CommandHandlerBase, IRequestHandler<BufferItemCreate, Guid>
{
  /// <inheritdoc />
  public BufferItemCreateHandler(ILogger<BufferItemCreateHandler> logger, IServiceScopeFactory serviceScopeFactory) : base(logger, serviceScopeFactory)
  {}

  /// <inheritdoc />
  public async Task<Guid> Handle(BufferItemCreate request, CancellationToken cancellationToken)
  {
    try
    {
      _logger.LogDebug($"In BufferItemCreateHandler.Handle(), before _serviceScopeFactory.CreateScope().");

      using var scope = _serviceScopeFactory.CreateScope();

      var repo = scope.ServiceProvider.GetService<IExportBufferRepo>()!;

      _logger.LogDebug($"In BufferItemCreateHandler.Handle(), before repo.Create().");

      var res = await repo.Create(request.Item);

      _logger.LogDebug($"In BufferItemCreateHandler.Handle(), after repo.Create(): res is \"{res}\".");

      scope.Dispose();

      return res;
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, null);
    }

    return Guid.Empty;
  }
}