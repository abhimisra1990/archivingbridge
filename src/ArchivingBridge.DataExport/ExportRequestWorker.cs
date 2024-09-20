// Copyright (C) 2023 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Collections.Concurrent;
using System.Text.Json;
using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Bosch.Nexeed.ArchivingBridge.DataExport.Extensions;
using Bosch.Nexeed.ArchivingBridge.Extensions;
using Bosch.Nexeed.ArchivingBridge.Model;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport;

internal class ExportRequestWorker
{
  private const int MAX_SHUTDOWN_WAIT_TIME = 20; // seconds
  private const int TASK_IDLE_TIME = 1; // seconds

  private const string ERR_MSG_VALIDATION_FAILED = "Failed to execute JSON schema validation.";
  private const string ERR_MSG_HASHCODE_MISMATCH = "Hashcode mismatch. Provided value differs from computed hashcode for received data.";

  private readonly ILogger _logger;
  private readonly ModuleDefinition _moduleDef;
  private readonly IMediator _mediator;
  private readonly ISchemaValidator _schemaValidator;

  private readonly List<Task> _tasks = new();
  private readonly BlockingCollection<WorkItem<ArchivingExportRequest>> _queue = new();

  private bool _running;

  internal Action<ExportNotification>? Notification { get; set; }

  public ExportRequestWorker(ILogger logger, ModuleDefinition moduleDef, IMediator mediator, ISchemaValidator schemaValidator)
  {
    _logger = logger;
    _moduleDef = moduleDef;
    _mediator = mediator;
    _schemaValidator = schemaValidator;


    _schemaValidator.RegisterSchema(_moduleDef.ConfigKey, _moduleDef.ContentValidation!.Schema!);
  }


  public void Run()
  {
    if (_running) return;

    _running = true;
    for (var i = 0; i < _moduleDef.Source!.MaxWorkers; i++)
    {
      _tasks.Add(new Task(ProcessItems, TaskCreationOptions.LongRunning));

    }
    _tasks.ForEach(t => t.Start());
  }

  public void Stop()
  {
    _running = false;

    foreach (var task in _tasks)
    {
      if (task.IsCompleted) continue;

      if (task.Wait(TimeSpan.FromSeconds(MAX_SHUTDOWN_WAIT_TIME))) continue;

      try
      {
        task.Dispose();
      }
      catch (Exception ex)
      {
        _logger.LogWarning(ex, null);
      }
    }

    _tasks.Clear();
  }

  public bool AddTask(WorkItem<ArchivingExportRequest> request)
  {
    if (!_running) return false;

    _queue.Add(request);

    return true;
  }

  internal async void ProcessItems()
  {
    while (_running)
    {
      if (_queue.Count == 0)
      {
        Thread.Sleep(TimeSpan.FromSeconds(TASK_IDLE_TIME));
        continue;
      }

      if (!_queue.TryTake(out var item, TimeSpan.FromMilliseconds(100))) continue;

      item.Result = await ProcessItem(item.Context);

      await PublishResult(item);
    }
  }

  internal async Task<ProcResult> ProcessItem(ArchivingExportRequest item)
  {
    var finalRes = new ProcResult();

    try
    {
      _logger.LogDebug($"Processing item: {item.MsgId} in ExportRequestWorker");
      // # Deserialize content data
      var metaInfoRes = GetMetaInfo(item);
      Console.WriteLine($"meta metaInfoRes : {metaInfoRes}");
      if (metaInfoRes.ErrorCode != ResponseCodes.Success)
        return finalRes.Update(metaInfoRes.ErrorCode, metaInfoRes.Message);

      // # Schema validation
      if (!Validate(ValidateMetaInfo, _moduleDef, metaInfoRes.Data!.Item1, ref finalRes)) return finalRes;

      Console.WriteLine("Schema validation");
      // #### Download appropriate archiving repo
      var downloadRes = await _mediator.Send(new RepoDataDownload
      {
        Id = item.ContentId,
        ClientConfig = _moduleDef.Source,
        TenantId = _moduleDef.TenantId,
      });

      if (!EvalResult(downloadRes, ref finalRes)) return finalRes;

      // # Check hashcode
      if (_moduleDef.Source!.ValidateHash && !Validate(ValidateHashcode, downloadRes.Data, metaInfoRes.Data.Item2.ContentInfo.ContentHash, ref finalRes)) return finalRes;

      // #
      // #### END validation & data download

      Console.WriteLine("after validation & data download");
      // #### Store data to buffer DB
      var recordId = await _mediator.Send(new BufferItemCreate
      {
        Item = new ExportDataRecord
        {
          ConfigKey = _moduleDef.ConfigKey,
          ContentId = item.ContentId,
          ContentType = item.ContentType.ToString(),
          ContentHash = metaInfoRes.Data!.Item2.ContentInfo.ContentHash,
          ContentMetaInfo = metaInfoRes.Data.Item1,
          ContentData = downloadRes.Data
        }
      });

      // Check result (Empty GUID indicates that no data could be stored.
      if (recordId == Guid.Empty)
      {
        finalRes.ErrorCode = ResponseCodes.ArchivingExportRequest.StoreFailed;
        finalRes.Message = "Failed to store provided data to buffering storage.";


      }

      // #### END store data


      // Notify underlying "export module" that new buffer item is ready for processing
      Notification?.Invoke(new ExportNotification { ConfigKey = _moduleDef.ConfigKey, Identifier = recordId });
    }
    catch (Exception ex)
    {
      Console.WriteLine("ExportRequestWorker.ProcessItem() Exception: {0}", ex.Message);
      _logger.LogError(ex, $"ExportRequestWorker.ProcessItem() Exception: {ex.Message}");
    }

    return finalRes;
  }

  internal async Task PublishResult(WorkItem<ArchivingExportRequest> request)
  {
    var res = await _mediator.Send(new ExportMessageAck
    {
      Request = request
    });

    if (!res)
    {
      _logger.LogWarning($"Failed to finalize Archiving Export request for message [ {request.Context.MsgId} ]. Acknowledge message could not be sent successfully. ");
    }

  }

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
      Console.WriteLine($"ExportRequestWorker.GetMetaInfo() Exception: {0}", ex.Message);
      _logger.LogError(ex, $"Error Occured on ExportRequestWorker: GetMetaInfo: {ex.Message}");

      pr.ErrorCode = ResponseCodes.ArchivingExportRequest.MetaInfoSerializationError;
      pr.Message = $"Failed deserialize payload of message [ {request.MsgId} ] and sender [ {request.MsgSender} ]";
    }

    return pr;
  }

  internal ProcResult ValidateHashcode(byte[]? data, string hashcode)
  {
    var pr = new ProcResult();

    if (string.IsNullOrWhiteSpace(hashcode))
      return pr.Update(ResponseCodes.ArchivingExportRequest.MissingHashcode, "No hashcode provided in metadata.");


    if (data == null)
      return pr.Update(ResponseCodes.ArchivingExportRequest.MissingDataForHashValidation, "No data for hash validation.");

    var tmp = System.Security.Cryptography.SHA256.Create()//.HashAlgorithm.Create("SHA256")
                    .ComputeHash(data);
    var hc = Convert.ToHexString(tmp);
    Console.WriteLine($"ExportRequestWorker.ValidateHashcode : hashcode = {hashcode}");
    Console.WriteLine($"ExportRequestWorker.ValidateHashcode : HC = {hc}");
    if (hashcode.Equals(hc))
    {
      Console.WriteLine("hashcode.Equals(hc) : validated .. ");
      return pr;
    }

    return pr.Update(ResponseCodes.ArchivingExportRequest.InvalidHashcode, ERR_MSG_HASHCODE_MISMATCH);


  }

  internal ProcResult ValidateMetaInfo(ModuleDefinition modDef, string metaInfoRaw)
  {

    var pr = new ProcResult();

    try
    {
      if (!modDef.ContentValidation!.ValidationEnabled) return pr;

      var res = _schemaValidator.Validate(modDef.ConfigKey, metaInfoRaw);
      if (res.Success()) return pr;

      return pr.Update(res.ErrorCode, res.Message);

    }
    catch (Exception ex)
    {
      Console.WriteLine($"ExportRequestWorker.ValidateMetaInfo() Exception: {0}", ex.Message);
      _logger.LogWarning(ex, null);
      pr.ErrorCode = ResponseCodes.ArchivingExportRequest.InternalAppError;
      pr.Message = ERR_MSG_VALIDATION_FAILED;
    }

    return pr;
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

}
