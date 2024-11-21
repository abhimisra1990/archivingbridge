// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Shared.Logger;
using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Bosch.Nexeed.ArchivingBridge.DataExport.Helpers;
using Bosch.Nexeed.ArchivingBridge.Model;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport;

public class ExportMessageProcessor : IExportMessageProcessor
{
  //private const string ERR_MSG_VALIDATION_FAILED = "Failed to execute JSON schema validation.";
  //private const string ERR_MSG_HASHCODE_MISMATCH = "Hashcode mismatch. Provided value differs from computed hashcode for received data.";
  private const string ERR_MSG_PROC_NOT_POSSIBLE = "Unable to process message [ {0} ] from sender [ {1} ].";

  private readonly ILogger<ExportMessageProcessor> _logger;
  private readonly ISchemaValidator _schemaValidator;
  private List<ModuleDefinition> _moduleDefinitions = null!;
  private readonly List<Tuple<ModuleDefinition, ExportRequestWorker>> _moduleWorkers = new();
  private bool _initialized;
  private readonly IMediator _mediator;

  public ExportMessageProcessor(ILogger<ExportMessageProcessor> logger,
                                IMediator mediator,
                                ISchemaValidator schemaValidator)
  {
    _logger = logger;
    _schemaValidator = schemaValidator;
    _mediator = mediator;
  }

  #region IExportMessageProcessor Members

  /// <inheritdoc />
  public event EventHandler<ExportNotification>? ItemProcessed;

  /// <inheritdoc />
  public bool Configure(List<ModuleDefinition> moduleDefinitions)
  {
    _initialized = false;

    _moduleDefinitions = moduleDefinitions ?? throw new ArgumentNullException(nameof(moduleDefinitions));

    // Stop possibly running workers
    if (_moduleWorkers.Count > 0)
    {
      _moduleWorkers.ForEach(mw => mw.Item2.Stop());
    }

    try
    {
      foreach (var md in _moduleDefinitions)
      {
        _moduleWorkers.Add(
          new Tuple<ModuleDefinition, ExportRequestWorker>(
            md,
            new ExportRequestWorker(_logger, md, _mediator, _schemaValidator)
            {
              Notification = OnItemProcessed
            }));
      }

      // Start workers
      _moduleWorkers.ForEach(mw => mw.Item2.Run());
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"ExportMessageProcessor.cs : Configure: {ex.Message}");

      return false;
    }

    _initialized = _moduleDefinitions.Count > 0;

    return _initialized;
  }


  //public async Task<ProcResult> ProcessRequestAsync2(WorkItem<ArchivingExportRequest> request)
  //{
  //  var finalRes = new ProcResult();

  //  if (!_initialized)
  //  {
  //    _logger.LogWarning("ExportMessageProcessor is not initialized. Export request.Context messages cannot be processed. Message from sender [ {sender} ] skipped.", request.Context.MsgSender);

  //    return finalRes.Update(ResponseCodes.ArchivingExportRequest.NotConfigured,
  //                           string.Format(ERR_MSG_PROC_NOT_POSSIBLE, request.Context.MsgId, request.Context.MsgSender));

  //  }

  //  var modDef = _moduleDefinitions.Find(m => m.ModuleId.Equals(request.Context.MsgSender, StringComparison.InvariantCultureIgnoreCase));

  //  if (modDef == null)
  //  {
  //    _logger.LogWarning($"Received message [ {request.Context.MsgId} ] from unknown sender [ {request.Context.MsgSender} ] or no module configuration defined.");

  //    return finalRes.Update(ResponseCodes.ArchivingExportRequest.UnknownModule,
  //                           string.Format(ERR_MSG_PROC_NOT_POSSIBLE, request.Context.MsgId, request.Context.MsgSender));
  //  }

  //  // #### Validation & data download
  //  // #
  //  // # Tenant validation: check if provided owner ID equals the tenant ID from related module configuration record
  //  if (!modDef.TenantId.Equals(request.Context.OwnerId, StringComparison.InvariantCultureIgnoreCase))
  //  {
  //    _logger.LogWarning("Received message for module [ {moduleId} ] containing an invalid/unknown tenant [ {ownerId} ]", modDef.ModuleId, request.Context.OwnerId);

  //    return finalRes.Update(ResponseCodes.ArchivingExportRequest.InvalidTenant,
  //                           $"Invalid or wrong tenant [ {request.Context.OwnerId} ] provided in message [ {request.Context.MsgId} ] and sender  [ {request.Context.MsgSender} ].");
  //  }

  //  // # Deserialize content data
  //  var metaInfoRes = GetMetaInfo(request.Context);
  //  if (metaInfoRes.ErrorCode != ResponseCodes.Success)
  //    return finalRes.Update(metaInfoRes.ErrorCode, metaInfoRes.Message);

  //  // # Schema validation
  //  if (!Validate(ValidateMetaInfo, modDef, metaInfoRes.Data.Item1, ref finalRes)) return finalRes;


  //  // #### Download appropriate archiving repo
  //  var downloadRes = await _mediator.Send(new RepoDataDownload
  //  {
  //    Id = request.Context.ContentId,
  //    ClientConfig = modDef.Source,
  //    TenantId = modDef.TenantId
  //  });

  //  if (!EvalResult(downloadRes, ref finalRes)) return finalRes;

  //  // # Check hashcode
  //  if (modDef.Source.ValidateHash && !Validate(ValidateHashcode, downloadRes.Data, metaInfoRes.Data.Item2.ContentInfo.ContentHash, ref finalRes)) return finalRes;

  //  // #
  //  // #### END validation & data download


  //  // #### Store data to buffer DB

  //  var recordId = await _mediator.Send(new BufferItemCreate
  //  {
  //    Item = new ExportDataRecord
  //    {
  //      ConfigKey = modDef.ConfigKey,
  //      ContentId = request.Context.ContentId,
  //      ContentType = request.Context.ContentType.ToString(),
  //      ContentHash = metaInfoRes.Data!.Item2.ContentInfo.ContentHash,
  //      ContentMetaInfo = metaInfoRes.Data.Item1,
  //      ContentData = downloadRes.Data
  //    }
  //  });

  //  // Check result (Empty GUID indicates that no data could be stored.
  //  if (recordId == Guid.Empty)
  //  {
  //    finalRes.ErrorCode = ResponseCodes.ArchivingExportRequest.StoreFailed;
  //    finalRes.Message = "Failed to store provided data to buffering storage.";

  //    return finalRes;
  //  }

  //  // #### END store data


  //  // Notify underlying "export module" that new buffer item is ready for processing
  //  OnItemProcessed(new ExportNotification { ConfigKey = modDef.ConfigKey, Identifier = recordId });


  //  return finalRes;
  //}

  /// <inheritdoc />
  public async Task<ProcResult> ProcessRequestAsync(WorkItem<ArchivingExportRequest> request)
  {
    var finalRes = new ProcResult();
    _logger.LogWarning("ProcessRequestAsync before initialized : " + _initialized);
    if (!_initialized)
    {
      _logger.LogWarning("ExportMessageProcessor is not initialized. Export request.Context messages cannot be processed. Message from sender [ {sender} ] skipped.", request.Context.MsgSender);

      return finalRes.Update(ResponseCodes.ArchivingExportRequest.NotConfigured,
                             string.Format(ERR_MSG_PROC_NOT_POSSIBLE, request.Context.MsgId, request.Context.MsgSender));

    }
    var payload = (ArchivingExportRequestPayload)request.Context.PayLoad;

    // ### Initial request validation
    // #
    // # Check if there is an appropriate module configured for the current request
    //handle backward compatibility
    // #
    //first check for matching configs with ModuelId and Route Params
    var modWorker = _moduleWorkers.Find(m => m.Item1.ModuleId.Equals(request.Context.MsgSender, StringComparison.InvariantCultureIgnoreCase)
                    && PayloadParserHelper.ValidateAndCompareArchiveRouteParameters(payload, m.Item1.RouteParams));
    //if no matching route params and module id then find matching moduel id and nullable route params
    if (modWorker == null)
    {
      modWorker = _moduleWorkers.Find(m => m.Item1.ModuleId.Equals(request.Context.MsgSender, StringComparison.InvariantCultureIgnoreCase)
                    && m.Item1.RouteParams == null);
    }
    _logger.LogWarning("ProcessRequestAsync before modWorker MsgSender : " + request.Context.MsgSender);
    if (modWorker == null)
    {
      _logger.LogWarning($"Received message [ {request.Context.MsgId} ] from unknown sender [ {request.Context.MsgSender} ] or no module configuration defined.");

      return finalRes.Update(ResponseCodes.ArchivingExportRequest.UnknownModule,
                             string.Format(ERR_MSG_PROC_NOT_POSSIBLE, request.Context.MsgId, request.Context.MsgSender));
    }


    // #
    // # Tenant validation: check if provided owner ID equals the tenant ID from related module configuration record
    // #
    if (!modWorker.Item1.TenantId.Equals(request.Context.OwnerId, StringComparison.InvariantCultureIgnoreCase))
    {
      _logger.LogWarning("Received message for module [ {moduleId} ] containing an invalid/unknown tenant [ {ownerId} ]", modWorker.Item1.ModuleId, request.Context.OwnerId);

      return finalRes.Update(ResponseCodes.ArchivingExportRequest.InvalidTenant,
                             $"Invalid or wrong tenant [ {request.Context.OwnerId} ] provided in message [ {request.Context.MsgId} ] and sender  [ {request.Context.MsgSender} ].");
    }

    // #
    // ### Initial request validation FINISHED

    // Add 'request' to appropriate workers' processing queue
    var accepted = modWorker.Item2.AddTask(request);

    finalRes.ErrorCode = accepted ? ResponseCodes.Accepted : ResponseCodes.ArchivingExportRequest.NotInitialized;

    await Task.CompletedTask;
    return finalRes;
  }

  #endregion

  protected virtual void OnItemProcessed(ExportNotification e)
  {
    ItemProcessed?.Invoke(this, e);
  }


  //internal ProcResult<Tuple<string, ArchivingExportRequestPayload>> GetMetaInfo(ArchivingExportRequest request)
  //{
  //  var pr = new ProcResult<Tuple<string, ArchivingExportRequestPayload>>();
  //  try
  //  {
  //    var requestPayLoad = request.PayLoad.Convert();

  //    var metaInfo = JsonSerializer.Serialize(requestPayLoad.ContentInfo.MetaInfoItems);

  //    pr.Data = new Tuple<string, ArchivingExportRequestPayload>(metaInfo, requestPayLoad);
  //  }
  //  catch (Exception ex)
  //  {
  //    _logger.LogError(ex, ex.Message);

  //    pr.ErrorCode = ResponseCodes.ArchivingExportRequest.MetaInfoSerializationError;
  //    pr.Message = $"Failed deserialize payload of message [ {request.MsgId} ] and sender [ {request.MsgSender} ]";
  //  }

  //  return pr;
  //}

  //internal ProcResult ValidateHashcode(byte[]? data, string hashcode)
  //{
  //  var pr = new ProcResult();

  //  if (string.IsNullOrWhiteSpace(hashcode))
  //    return pr.Update(ResponseCodes.ArchivingExportRequest.MissingHashcode, "No hashcode provided in metadata.");


  //  if (data == null)
  //    return pr.Update(ResponseCodes.ArchivingExportRequest.MissingDataForHashValidation, "No data for hash validation.");

  //  var tmp = System.Security.Cryptography.SHA256.Create()//.HashAlgorithm.Create("SHA256")
  //                  .ComputeHash(data);
  //  var hc = Convert.ToHexString(tmp);

  //  if (hashcode.Equals(hc)) return pr;

  //  return pr.Update(ResponseCodes.ArchivingExportRequest.InvalidHashcode, ERR_MSG_HASHCODE_MISMATCH);


  //}

  //internal ProcResult ValidateMetaInfo(ModuleDefinition modDef, string metaInfoRaw)
  //{
  //  var pr = new ProcResult();

  //  try
  //  {
  //    if (!modDef.ContentValidation.ValidationEnabled) return pr;

  //    var res = _schemaValidator.Validate(modDef.ConfigKey, metaInfoRaw);
  //    if (res.Success()) return pr;

  //    return pr.Update(res.ErrorCode, res.Message);

  //  }
  //  catch (Exception ex)
  //  {
  //    _logger.LogWarning(ex, null);
  //    pr.ErrorCode = ResponseCodes.ArchivingExportRequest.InternalAppError;
  //    pr.Message = ERR_MSG_VALIDATION_FAILED;
  //  }

  //  return pr;
  //}

  // #region Validation helpers

  //private static bool Validate<T1>(Func<T1, ProcResult> act, T1 arg1, ref ProcResult finalRes)
  //{
  //  var result = act.Invoke(arg1);
  //  return EvalResult (result, ref finalRes);
  //}

  //private static bool Validate<T1, T2>(Func<T1, T2, ProcResult> act, T1 arg1, T2 arg2, ref ProcResult finalRes)
  //{
  //  var result = act.Invoke(arg1, arg2);
  //  return EvalResult(result, ref finalRes);
  //}

  //private static bool EvalResult(ProcResult result, ref ProcResult finalRes)
  //{
  //  if (result.ErrorCode == ResponseCodes.Success) return true;

  //  finalRes.Update(result.ErrorCode, result.Message);
  //  return false;
  //}
}
