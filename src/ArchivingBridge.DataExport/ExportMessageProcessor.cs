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
  private List<ModuleDefinition> _moduleDefinitions = null!;

  public ExportMessageProcessor(ILogger<ExportMessageProcessor> logger, 
    IArchivingSourceServiceClient archivingSourceServiceClient, 
    IExportBufferRepo exportBufferRepo)
  {
    _logger = logger;
    _archivingSourceServiceClient = archivingSourceServiceClient;
    _exportBufferRepo = exportBufferRepo;
  }

  #region IExportMessageProcessor Members

  /// <inheritdoc />
  public event EventHandler<ExportNotification>? ItemProcessed;

  /// <inheritdoc />
  public bool Configure(List<ModuleDefinition> moduleDefinitions)
  {
    _moduleDefinitions = moduleDefinitions ?? throw new ArgumentNullException(nameof(moduleDefinitions));


    return true;
  }

  /// <inheritdoc />
  public async Task<ProcResult> ProcessRequestAsync(ArchivingExportRequest request)
  {
    var finalRes = new ProcResult();

    var modDef = _moduleDefinitions.Find(m => m.ModuleId.Equals(request.MsgSender));

    if (modDef == null)
    {
      _logger.LogWarning("Received message [ {id} ] from unknown sender [ {sender} ] or no module configuration defined.", request.MsgId, request.MsgSender);

      return finalRes.Update(ResponseCodes.ArchivingExportRequest.UnknownModule,
                             $"Unable to process message [ {request.MsgId} ] from sender [ {request.MsgSender} ]. Sender is unknown.");
    }

    // #### Validation
    // #
    // # Tenant validation: check if provided owner ID equals the tenant ID from related module configuration record
    if (modDef.TenantId.ToLower() != request.OwnerId.ToLower())
    {
      return finalRes.Update(ResponseCodes.ArchivingExportRequest.InvalidTenant,
                             $"Invalid or wrong tenant [ {request.OwnerId} ] provided in message [ {request.MsgId} ] and sender  [ {request.MsgSender} ].");
    }

    // # Deserialize content data
    var metaInfoRes = GetMetaInfo(request);
    if (metaInfoRes.ErrorCode != ResponseCodes.Success)
      return finalRes.Update(metaInfoRes.ErrorCode, metaInfoRes.Message);

    // # Schema validation
    if (!Validate(ValidateMetaInfo, modDef, request, ref finalRes)) return finalRes;

    // # Check hashcode
    if (!Validate(ValidateHashcode, request, ref finalRes)) return finalRes;
    
    // #
    // #### END validation



    // #### Download appropriate archiving repo
    var downloadRes = await _archivingSourceServiceClient.GetData(request.ContentId, modDef.Source, modDef.TenantId);

    if (!EvalResult(downloadRes, ref finalRes)) return finalRes; 

    
    
    // #### Store data to buffer DB
    var recordId = await _exportBufferRepo.Create(new ExportDataRecord
    {
      ConfigKey = modDef.ConfigKey,
      ContentId = request.ContentId,
      ContentType = request.ContentType.ToString(),
      ContentHash = metaInfoRes.Data!.Item2.ContentInfo.ContentHash,
      ContentMetaInfo = metaInfoRes.Data.Item1,
      ContentData = downloadRes.Data
    });

    // Check result (Empty GUID indicates that no data could be stored.
    if (recordId == Guid.Empty)
    {
      finalRes.ErrorCode = ResponseCodes.ArchivingExportRequest.StoreFailed;
      finalRes.Message = "Failed to store provided data to buffering storage.";

      return finalRes;
    }

    // #### END store data


    // Notify underlying "export module" that new buffer items is ready for being processed
    OnItemProcessed(new ExportNotification { ConfigKey = modDef.ConfigKey, Identifier = recordId });


    return finalRes;
  }

  #endregion

  private ProcResult<Tuple<string, ArchivingExportRequestPayload>> GetMetaInfo(ArchivingExportRequest request)
  {
    var pr = new ProcResult<Tuple<string, ArchivingExportRequestPayload>>();
    try
    {
      var requestPayLoad = request.PayLoad.Convert();

      var metaInfo = JsonSerializer.Serialize(requestPayLoad.ContentInfo.MetaInfoItems);

      pr.Data = new Tuple<string, ArchivingExportRequestPayload>(metaInfo, requestPayLoad);

    }
    catch (Exception ex)
    {
      _logger.LogWarning(ex, null);
      pr.ErrorCode = ResponseCodes.ArchivingExportRequest.MetaInfoSerializationError;
      pr.Message = $"Failed deserialize payload of message [ {request.MsgId} ] and sender [ {request.MsgSender} ]";
    }

    return pr;
  }

  private ProcResult ValidateHashcode(ArchivingExportRequest request)
  {
    var pr = new ProcResult();

    try
    {
      // TODO: #### Check hash value

    }
    catch (Exception ex)
    {
      _logger.LogWarning(ex, null);
    }

    return pr;
  }

  private ProcResult ValidateMetaInfo(ModuleDefinition modDef, ArchivingExportRequest request)
  {
    var pr = new ProcResult();

    try
    {
      // TODO: Check metaInfo against current schema

    }
    catch (Exception ex)
    {
      _logger.LogWarning(ex, null);
    }

    return pr;
  }

  protected virtual void OnItemProcessed(ExportNotification e)
  {
    ItemProcessed?.Invoke(this, e);
  }

  #region Validation helpers

  private static bool Validate<T1>(Func<T1, ProcResult> act, T1 arg1, ref ProcResult finalRes)
  {
    var result = act.Invoke(arg1);
    return EvalResult (result, ref finalRes);
  }

  private static bool Validate<T1, T2>(Func<T1, T2, ProcResult> act, T1 arg1, T2 arg2, ref ProcResult finalRes)
  {
    var result = act.Invoke(arg1, arg2);
    return EvalResult(result, ref finalRes);
  }

  private static bool EvalResult(ProcResult result, ref ProcResult finalRes)
  {
    if (result.ErrorCode == ResponseCodes.Success) return true;

    finalRes.Update(result.ErrorCode, result.Message);
    return false;
  }

  #endregion
}