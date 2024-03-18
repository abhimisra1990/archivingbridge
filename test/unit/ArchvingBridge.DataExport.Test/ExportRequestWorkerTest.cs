// Copyright (C) 2023 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json;
using Bosch.Foundation.Messaging.Shared.Model;
using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Bosch.Nexeed.ArchivingBridge.DataExport.Commands;
using Bosch.Nexeed.ArchivingBridge.Model;
using MediatR;
using Microsoft.Extensions.Logging;
using Moq;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Test;

[TestClass]
public class ExportRequestWorkerTest
{
  private const string RES_DATA_BIN = "Bosch.Nexeed.ArchivingBridge.DataExport.Test.Resources.TestArchive.zip";

  private static string TEST_OWNERID = Guid.NewGuid()
                                           .ToString();

  private static string TEST_MODULE_ID = "TestModule";

  private readonly ILogger<ExportMessageProcessor> _loggerMock = TestHelpers.GetLoggerMock<ExportMessageProcessor>();


  private readonly ModuleDefinition _modDef = new()
  {
    ContentValidation = new ContentDataConfig()
    {
      Schema = null!,
      ValidationEnabled = false
    }
  };


  [TestInitialize]
  public void TestInit()
  {
   
  }

  [TestMethod("ExportRequestWorker-ValidateHashcodeTest")]
  public void ValidateHashcodeTest()
  {
    var target = new ExportRequestWorker(_loggerMock, _modDef, new Mock<IMediator>().Object, new Mock<ISchemaValidator>().Object);

    var data = TestHelpers.ReadBinData(RES_DATA_BIN);
    var tmp = System.Security.Cryptography.SHA256.Create()
                    .ComputeHash(data);
    var hash = Convert.ToHexString(tmp);

    var res = target.ValidateHashcode(data, hash);

    Assert.IsTrue(res.ErrorCode == 0);

    res = target.ValidateHashcode(null, hash);

    Assert.IsTrue(res.ErrorCode == ResponseCodes.ArchivingExportRequest.MissingDataForHashValidation);

    res = target.ValidateHashcode(data, "someInvalidHash-a5f7437r7df");

    Assert.IsTrue(res.ErrorCode == ResponseCodes.ArchivingExportRequest.InvalidHashcode);

    res = target.ValidateHashcode(data, null!);

    Assert.IsTrue(res.ErrorCode == ResponseCodes.ArchivingExportRequest.MissingHashcode);
  }

  [TestMethod("ExportRequestWorker-ValidateMetaInfoTest")]
  public void ValidateMetaInfoTest()
  {
    var svMock = new Mock<ISchemaValidator>();
    svMock.Setup(validator => validator.Validate(It.IsAny<Guid>(), It.IsAny<string>()))
                  .Returns(() => new ProcResult());

   

    var target = new ExportRequestWorker(_loggerMock, _modDef, new Mock<IMediator>().Object, svMock.Object);


    // Validation deactivated
    var res = target.ValidateMetaInfo(_modDef, "{}");
    Assert.IsTrue(res.ErrorCode == 0);

    //svMock.Setup(validator => validator.Validate(It.IsAny<Guid>(), It.IsAny<string>()))
    //      .Returns(() => new ProcResult() { ErrorCode = });

    // Validation active, validation succeeds
    _modDef.ContentValidation.ValidationEnabled = true;
    res = target.ValidateMetaInfo(_modDef, "{}");
    Assert.IsTrue(res.ErrorCode == 0);

    // Validation fails
    svMock.Setup(validator => validator.Validate(It.IsAny<Guid>(), It.IsAny<string>()))
          .Returns(() => new ProcResult() { ErrorCode = 1, Message = "error" });

    res = target.ValidateMetaInfo(_modDef, "{}");
    Assert.IsTrue(res.ErrorCode == 1);
  }

  //[TestMethod("ExportMessageProcessor-ValidateMetaInfoTest_NoConfig")]
  //public void ValidateMetaInfoTest_NoConfig()
  //{

  //}

  [TestMethod("ExportRequestWorker-GetMetaInfoTest")]
  public void GetMetaInfoTest()
  {
    var target = new ExportRequestWorker(_loggerMock, _modDef, new Mock<IMediator>().Object, new Mock<ISchemaValidator>().Object);

    var request = new ArchivingExportRequest
    {
      MsgSender = TEST_MODULE_ID,
      OwnerId = TEST_OWNERID,
      PayLoad = new ArchivingExportRequestPayload()
      {
        ContentInfo = new ContentInfoItem()
        {
          ContentHash = "sdasdjhasj3j3u7f7ew&!",
          MetaInfoItems = new Dictionary<string, object>()
            {
              {"key1","val1"},
              {"key2","val2"},
              {"key3","val3"},
              {"key4","val4"},
            }
        }
      }
    };

    var res = target.GetMetaInfo(request);

    Assert.IsTrue(res.ErrorCode == 0);
    Assert.IsNotNull(res.Data?.Item1);
    Assert.IsNotNull(res.Data?.Item2);
    Assert.IsTrue(res.Data.Item2.ContentInfo.MetaInfoItems.Count == 4);
  }

  [TestMethod("ExportRequestWorker-ProcessItemTest_Validate2_NOK")]
  public void ProcesItemTest_Validate2_NOK()
  {
    var modDefs = GetModuleDefinitions();

    var svMock = new Mock<ISchemaValidator>();

    var target = new ExportRequestWorker(_loggerMock, modDefs[0], new Mock<IMediator>().Object, svMock.Object);
    
    svMock.Setup(validator => validator.Validate(It.IsAny<Guid>(), It.IsAny<string>()))
          .Returns(() => new ProcResult { ErrorCode = ResponseCodes.ArchivingExportRequest.SchemaValidationFailed });

    var request = new ArchivingExportRequest
    {
      MsgSender = TEST_MODULE_ID,
      OwnerId = TEST_OWNERID
    };

    request.PayLoad = new Payload(); // Set empty payload value -> causes internal object conversion error


    var res = target.ProcessItem(request)
                    .GetAwaiter()
                    .GetResult();

    Assert.IsTrue(res.ErrorCode != 0);


    modDefs[0].ContentValidation.ValidationEnabled = true;

    request = GetRequest();
    
    res = target.ProcessItem(request)
                .GetAwaiter()
                .GetResult();

    Assert.IsTrue(res.ErrorCode == ResponseCodes.ArchivingExportRequest.SchemaValidationFailed);
  }

  [TestMethod("ExportRequestWorker-ProcessItemTest_Store_NOK")]
  public void ProcessRequestAsyncTest_Store_NOK()
  {
    var modDefs = GetModuleDefinitions();

    var svMock = new Mock<ISchemaValidator>();
    var repoMock = new Mock<IMediator>();
    var target = new ExportRequestWorker(_loggerMock, modDefs[0], repoMock.Object, svMock.Object);

    svMock.Setup(validator => validator.Validate(It.IsAny<Guid>(), It.IsAny<string>()))
          .Returns(() => new ProcResult());

    repoMock.Setup(repo => repo.Send(It.IsAny<BufferItemCreate>(), CancellationToken.None))
            .Returns(() => Task.Run(() => Guid.Empty));

    var data = TestHelpers.ReadBinData(RES_DATA_BIN);
    var tmp = System.Security.Cryptography.SHA256.Create()
                    .ComputeHash(data);
    var hash = Convert.ToHexString(tmp);

    repoMock.Setup(mediator => mediator.Send(It.IsAny<RepoDataDownload>(), CancellationToken.None))
            .Returns(() => Task.Run(() => new ProcResult<byte[]>() { Data = data }));

    
    modDefs[0]
      .ContentValidation.ValidationEnabled = true;
    modDefs[0]
      .Source.ValidateHash = true;


    var request = GetRequest(hash);


    var res = target.ProcessItem(request)
                    .GetAwaiter()
                    .GetResult();

    Assert.IsTrue(res.ErrorCode == ResponseCodes.ArchivingExportRequest.StoreFailed);

  }


  [TestMethod("ExportRequestWorker-ProcessItemTest_DL_NOK")]
  public void ProcessRequestAsyncTest_DL_NOK()
  {
    var modDefs = GetModuleDefinitions();
    modDefs[0].ContentValidation.ValidationEnabled = true;

    var svMock = new Mock<ISchemaValidator>();
    var mMock = new Mock<IMediator>();
    var target = new ExportRequestWorker(_loggerMock, modDefs[0], mMock.Object, svMock.Object);
    svMock.Setup(validator => validator.Validate(It.IsAny<Guid>(), It.IsAny<string>()))
          .Returns(() => new ProcResult());


    mMock.Setup(mediator => mediator.Send(It.IsAny<RepoDataDownload>(), CancellationToken.None))
         .Returns(() => Task.Run(() => new ProcResult<byte[]>() { ErrorCode = ResponseCodes.ArchivingExportRequest.DownloadFailed }));

    var request = GetRequest();

    var res = target.ProcessItem(request)
                    .GetAwaiter()
                    .GetResult();

    Assert.IsTrue(res.ErrorCode == ResponseCodes.ArchivingExportRequest.DownloadFailed);
  }

  [TestMethod("ExportRequestWorker-ProcessItemTest_DL_DELAY")]
  public void ProcessRequestAsyncTest_DL_DELAY()
  {
    var modDefs = GetModuleDefinitions();
   
    modDefs[0].Source.DownloadRetryDelayMs = 2000;
    modDefs[0].Source.DownloadRetryCount = 3;

    var target = new DownloadRepoHandler(TestHelpers.GetLoggerMock<DownloadRepoHandler>(), null);
    var request = new RepoDataDownload
    {
      Id = "testId",
      ClientConfig = modDefs[0].Source,
      TenantId = modDefs[0].TenantId,
    };
   
    var start = DateTime.UtcNow;

    target.Handle(request, CancellationToken.None)
      .GetAwaiter()
      .GetResult();

    var now = DateTime.UtcNow;

    Assert.IsTrue(now > start.AddMilliseconds(modDefs[0].Source.DownloadRetryDelayMs * modDefs[0].Source.DownloadRetryCount));
  }

  [TestMethod("ExportRequestWorker-ProcessItemTest_Hash_NOK")]
  public void ProcessRequestAsyncTest_Hash_NOK()
  {
    var modDefs = GetModuleDefinitions();
    modDefs[0].ContentValidation.ValidationEnabled = true;
    modDefs[0].Source.ValidateHash = true;

    var svMock = new Mock<ISchemaValidator>();
    var mMock = new Mock<IMediator>();
    var target = new ExportRequestWorker(_loggerMock, modDefs[0], mMock.Object, svMock.Object);
    svMock.Setup(validator => validator.Validate(It.IsAny<Guid>(), It.IsAny<string>()))
          .Returns(() => new ProcResult());


    mMock.Setup(mediator => mediator.Send(It.IsAny<RepoDataDownload>(), CancellationToken.None))
         .Returns(() => Task.Run(() => new ProcResult<byte[]>()));

    var request = GetRequest();


    var res = target.ProcessItem(request)
                    .GetAwaiter()
                    .GetResult();
    Assert.IsTrue(res.ErrorCode == ResponseCodes.ArchivingExportRequest.MissingDataForHashValidation);

    mMock.Setup(mediator => mediator.Send(It.IsAny<RepoDataDownload>(), CancellationToken.None))
         .Returns(() => Task.Run(() => new ProcResult<byte[]>()
         {
           Data = new byte[] { 0 }
         }));

    res = target.ProcessItem(request)
                .GetAwaiter()
                .GetResult();
    Assert.IsTrue(res.ErrorCode == ResponseCodes.ArchivingExportRequest.InvalidHashcode);
  }


  [TestMethod("ExportRequestWorker-ProcessItemTest_OK")]
  public void ProcessRequestAsyncTest_OK()
  {
    var modDefs = GetModuleDefinitions();
    modDefs[0]
      .ContentValidation.ValidationEnabled = true;
    modDefs[0]
      .Source.ValidateHash = true;


    var svMock = new Mock<ISchemaValidator>();
    var repoMock = new Mock<IMediator>();
    var target = new ExportRequestWorker(_loggerMock, modDefs[0], repoMock.Object, svMock.Object);

    svMock.Setup(validator => validator.Validate(It.IsAny<Guid>(), It.IsAny<string>()))
          .Returns(() => new ProcResult());

    repoMock.Setup(repo => repo.Send(It.IsAny<BufferItemCreate>(), CancellationToken.None))
            .Returns(() => Task.Run(() => Guid.NewGuid()));

    var data = TestHelpers.ReadBinData(RES_DATA_BIN);
    var tmp = System.Security.Cryptography.SHA256.Create()
                    .ComputeHash(data);
    var hash = Convert.ToHexString(tmp);

    repoMock.Setup(mediator => mediator.Send(It.IsAny<RepoDataDownload>(), CancellationToken.None))
            .Returns(() => Task.Run(() => new ProcResult<byte[]>() { Data = data }));

    var request = GetRequest(hash);

    var res = target.ProcessItem(request)
                    .GetAwaiter()
                    .GetResult();

    Assert.IsTrue(res.ErrorCode == ResponseCodes.Success);
  }


  private static List<ModuleDefinition> GetModuleDefinitions()
  {
    var modDefs = new List<ModuleDefinition>();

    modDefs.Add(new ModuleDefinition
    {
      ModuleId = TEST_MODULE_ID,
      TenantId = TEST_OWNERID,
      ConfigKey = Guid.NewGuid(),
      ContentValidation = new ContentDataConfig
      {
        Schema = JsonDocument.Parse("{}")
      },
      Source = new SourceModuleConfig()
    });

    return modDefs;
  }


  private static ArchivingExportRequest GetRequest(string contentHash = "xxxx")
  {
    var request = new ArchivingExportRequest
    {
      MsgSender = TEST_MODULE_ID,
      OwnerId = TEST_OWNERID
    };

    request.PayLoad = new ArchivingExportRequestPayload()
    {
      ContentInfo = new ContentInfoItem()
      {
        MetaInfoItems = new Dictionary<string, object>()
        {
          {"uniquepart_id", "abcd"},
          {"serial_number", "xyz"}
        },
        Source = "test:source",
        ContentHash = contentHash
      }
    };

    return request;
  }
}
