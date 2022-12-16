// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Clients;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Bosch.Nexeed.ArchivingBridge.DataExport.Extensions;
using Bosch.Nexeed.ArchivingBridge.Model;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport;

public class ExportMessageProcessor : IExportMessageProcessor
{
  private readonly ILogger<ExportMessageProcessor> _logger;
  private readonly IArchivingSourceServiceClient _archivingSourceServiceClient;
  private readonly IExportBufferRepo _exportBufferRepo;
  private List<ModuleDefinition> _moduleDefinitions;
  /// <inheritdoc />
  public event EventHandler<ExportNotification>? ItemProcessed;

  /// <inheritdoc />
  public bool Configure(List<ModuleDefinition> moduleDefinitions)
  {
    _moduleDefinitions = moduleDefinitions ?? throw new ArgumentNullException(nameof(moduleDefinitions));

    return true;
  }

  

  public ExportMessageProcessor(ILogger<ExportMessageProcessor> logger, IArchivingSourceServiceClient archivingSourceServiceClient, IExportBufferRepo exportBufferRepo)
  {
    _logger = logger;
    _archivingSourceServiceClient = archivingSourceServiceClient;
    _exportBufferRepo = exportBufferRepo;
  }

  /// <inheritdoc />
  public async Task<ProcResult> ProcessRequestAsync(ArchivingExportRequest request)
  {
    var finalRes = new ProcResult();

    var modDef = _moduleDefinitions.Find(m => m.ModuleId.Equals(request.MsgSender));

    if (modDef == null)
    {
      finalRes.ErrorCode = 10;
      finalRes.Message = $"Unable to process message [ {request.MsgId} ] from sender [ {request.MsgSender}. No matching archiving configuration available.]";
      
      _logger.LogWarning("Received message [ {id} ] from unknown sender [ {sender} ]", request.MsgId, request.MsgSender);
      return finalRes;
    }

    // #### Validation
    // TODO: Check tenant

    // TODO: Check metaInfo against current schema

    // #### END validation


    // #### Download appropriate archiving repo
    var data = await _archivingSourceServiceClient.GetData(request.ContentId, modDef.Source, modDef.TenantId);

    // TODO: #### Check hash value


    var requestPayLoad = request.PayLoad.SpecificPayload();

    // #### Store data to buffer DB
    var res = await _exportBufferRepo.Create(new ExportDataRecord
    {
      ConfigKey = modDef.ConfigKey,
      ContentId = request.ContentId,
      ContentType = request.ContentType.ToString(),
      ContentHash = requestPayLoad.ContentInfo.ContentHash,
      ContentMetaInfo = JsonSerializer.Serialize(requestPayLoad.ContentInfo.MetaInfoItems),
      ContentData = data
    });

    // Check
    if (res == Guid.Empty)
    {
      finalRes.ErrorCode = 100;
      finalRes.Message = "Failed to store provided data to buffer storage.";
    }

    return finalRes;
  }
}