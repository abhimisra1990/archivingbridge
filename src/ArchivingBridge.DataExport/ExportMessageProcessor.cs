// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json;
using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Clients;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Bosch.Nexeed.ArchivingBridge.DataExport.Extensions;
using Bosch.Nexeed.ArchivingBridge.Extensions;
using Bosch.Nexeed.ArchivingBridge.Model;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport;

public class ExportMessageProcessor : IExportMessageProcessor
{
  private const string ERR_MSG_VALIDATION_FAILED = "Failed to execute JSON schema validation.";
  private const string ERR_MSG_HASHCODE_VALIDATION_FAILED = "Failed to validate hashcode.";
  private const string ERR_MSG_HASHCODE_MISMATCH = "Hashcode mismatch. Provided value differs from computed hashcode for received data.";


  private readonly ILogger<ExportMessageProcessor> _logger;
  private readonly IArchivingSourceServiceClient _archivingSourceServiceClient;
  private readonly IExportBufferRepo _exportBufferRepo;
  private readonly ISchemaValidator _schemaValidator;
  private List<ModuleDefinition> _moduleDefinitions = null!;

  public ExportMessageProcessor(ILogger<ExportMessageProcessor> logger, 
    IArchivingSourceServiceClient archivingSourceServiceClient, 
    IExportBufferRepo exportBufferRepo, ISchemaValidator schemaValidator)
  {
    _logger = logger;
    _archivingSourceServiceClient = archivingSourceServiceClient;
    _exportBufferRepo = exportBufferRepo;
    _schemaValidator = schemaValidator;
  }

  #region IExportMessageProcessor Members

  /// <inheritdoc />
  public event EventHandler<ExportNotification>? ItemProcessed;

  /// <inheritdoc />
  public bool Configure(List<ModuleDefinition> moduleDefinitions)
  {
    _moduleDefinitions = moduleDefinitions ?? throw new ArgumentNullException(nameof(moduleDefinitions));

    foreach (var md in _moduleDefinitions)
    {
      _schemaValidator.RegisterSchema(md.ConfigKey, md.ContentValidation.Schema);
    }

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

    // #### Validation & data download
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
    if (!Validate(ValidateMetaInfo, modDef, metaInfoRes.Data.Item1, ref finalRes)) return finalRes;


    // #### Download appropriate archiving repo
    var downloadRes = await _archivingSourceServiceClient.GetData(request.ContentId, modDef.Source, modDef.TenantId);

    if (!EvalResult(downloadRes, ref finalRes)) return finalRes;

    // # Check hashcode
    if (modDef.Source.ValidateHash && !Validate(ValidateHashcode, downloadRes.Data, metaInfoRes.Data.Item2.ContentInfo.ContentHash, ref finalRes)) return finalRes;

    // #
    // #### END validation & data download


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

  internal ProcResult<Tuple<string, ArchivingExportRequestPayload>> GetMetaInfo(ArchivingExportRequest request)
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

  internal ProcResult ValidateHashcode(byte[]? data, string hashcode)
  {
    var pr = new ProcResult();

    try
    {
      if (data == null)
        return pr.Update(ResponseCodes.ArchivingExportRequest.MissingDataForHashValidation, "No data for hash validation.");
      
      var tmp = System.Security.Cryptography.HashAlgorithm.Create("SHA256")
                      .ComputeHash(data);
      var hc = Convert.ToBase64String(tmp);

      if (hashcode.Equals(hc)) return pr;

      return pr.Update(ResponseCodes.ArchivingExportRequest.InvalidHashcode, ERR_MSG_HASHCODE_MISMATCH);

    }
    catch (Exception ex)
    {
      _logger.LogWarning(ex, null);
      pr.ErrorCode = ResponseCodes.ArchivingExportRequest.InternalAppError;
      pr.Message = ERR_MSG_HASHCODE_VALIDATION_FAILED;
    }

    return pr;
  }

  internal ProcResult ValidateMetaInfo(ModuleDefinition modDef, string metaInfoRaw)
  {
    var pr = new ProcResult();

    try
    {
      if (!modDef.ContentValidation.ValidationEnabled) return pr;

      var res = _schemaValidator.Validate(modDef.ConfigKey, metaInfoRaw);
      if (res.Success()) return pr;

      return pr.Update(res.ErrorCode, res.Message);

    }
    catch (Exception ex)
    {
      _logger.LogWarning(ex, null);
      pr.ErrorCode = ResponseCodes.ArchivingExportRequest.InternalAppError;
      pr.Message = ERR_MSG_VALIDATION_FAILED;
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