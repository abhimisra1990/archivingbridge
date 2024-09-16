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
  { }

  /// <inheritdoc />
  public async Task<Guid> Handle(BufferItemCreate request, CancellationToken cancellationToken)
  {
    try
    {
      Console.WriteLine("BufferItemCreateHandler: Handle : Inside..");
      using var scope = _serviceScopeFactory.CreateScope();

      var repo = scope.ServiceProvider.GetService<IExportBufferRepo>()!;

      var res = await repo.Create(request.Item!);

      return res;
    }
    catch (Exception ex)
    {
      Console.WriteLine($"BufferItemCreateHandler: Handle :  {ex.Message}");
      _logger.LogError(ex, "An error occurred while handling the buffer item creation.");
    }

    return Guid.Empty;
  }
}
