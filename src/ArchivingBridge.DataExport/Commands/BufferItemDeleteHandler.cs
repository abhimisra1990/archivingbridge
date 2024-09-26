// Copyright (C) 2023 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Commands;

public class BufferItemDeleteHandler : CommandHandlerBase, IRequestHandler<BufferItemDelete, bool?>
{
  /// <inheritdoc />
  public BufferItemDeleteHandler(ILogger<BufferItemDeleteHandler> logger, IServiceScopeFactory serviceScopeFactory) : base(logger, serviceScopeFactory)
  { }

  /// <inheritdoc />
  public async Task<bool?> Handle(BufferItemDelete request, CancellationToken cancellationToken)
  {
    try
    {
      using var scope = _serviceScopeFactory.CreateScope();

      var repo = scope.ServiceProvider.GetService<IExportBufferRepo>()!;

      var res = await repo.DeleteBufferItem(request.Identifier);

      return res;
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "An error occurred while deleting the buffer item.");
    }

    return false;
  }
}
