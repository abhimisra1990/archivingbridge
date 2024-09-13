// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Commands;

public class ExportDataRecordRequestHandler : CommandHandlerBase, IRequestHandler<ExportDataRecordRequest, ExportDataRecord>
{

  public ExportDataRecordRequestHandler(ILogger<ExportDataRecordRequestHandler> logger, IServiceScopeFactory serviceScopeFactory) : base(logger, serviceScopeFactory)
  { }

  /// <inheritdoc />
  public async Task<ExportDataRecord> Handle(ExportDataRecordRequest request, CancellationToken cancellationToken)
  {
    try
    {
      Console.WriteLine("ExportDataRecordRequestHandler : Handle: Inside.. ");
      using var scope = _serviceScopeFactory.CreateScope();

      var repo = scope.ServiceProvider.GetService<IExportBufferRepo>()!;

      return await repo.Acquire(request.RecordIdentifier, request.InstanceId);
    }
    catch (Exception ex)
    {
      Console.WriteLine($"ExportDataRecordRequestHandler : Handle: ex - {ex}");
      _logger.LogError(ex, "An error occurred while handling the export data record request.");
    }

    return null!;
  }
}
