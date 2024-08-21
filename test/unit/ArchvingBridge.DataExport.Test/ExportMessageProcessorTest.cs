using System.Net.Http.Headers;
using System.Text.Json;
using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Bosch.Nexeed.ArchivingBridge.Model;
using MediatR;
using Microsoft.Extensions.Logging;
using Moq;
using Newtonsoft.Json.Linq;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Test
{
  [TestClass]
  public class ExportMessageProcessorTest
  {
    private const string RES_DATA_BIN = "Bosch.Nexeed.ArchivingBridge.DataExport.Test.Resources.TestArchive.zip";

    private static string TEST_OWNERID = Guid.NewGuid()
                                             .ToString();

    private static string TEST_MODULE_ID = "TestModule";


    private readonly ILogger<ExportMessageProcessor> _loggerMock = TestHelpers.GetLoggerMock<ExportMessageProcessor>();

    [TestInitialize]
    public void TestInit()
    {

    }

    //[TestMethod("ExportMessageProcessor-ValidateHashcodeTest")]
    //public void ValidateHashcodeTest()
    //{
    //  var target = new ExportMessageProcessor(_loggerMock, new Mock<IMediator>().Object, new Mock<ISchemaValidator>().Object);

    //  var data = TestHelpers.ReadBinData(RES_DATA_BIN);
    //  var tmp = System.Security.Cryptography.SHA256.Create()
    //                  .ComputeHash(data);
    //  var hash = Convert.ToHexString(tmp);

    //  var res = target.ValidateHashcode(data, hash);

    //  Assert.IsTrue(res.ErrorCode == 0);

    //  res = target.ValidateHashcode(null, hash);

    //  Assert.IsTrue(res.ErrorCode == ResponseCodes.ArchivingExportRequest.MissingDataForHashValidation);

    //  res = target.ValidateHashcode(data, "someInvalidHash-a5f7437r7df");

    //  Assert.IsTrue(res.ErrorCode == ResponseCodes.ArchivingExportRequest.InvalidHashcode);

    //  res = target.ValidateHashcode(data, null);

    //  Assert.IsTrue(res.ErrorCode == ResponseCodes.ArchivingExportRequest.MissingHashcode);
    //}

    //[TestMethod("ExportMessageProcessor-ValidateMetaInfoTest")]
    //public void ValidateMetaInfoTest()
    //{
    //  var svMock = new Mock<ISchemaValidator>();
    //  svMock.Setup(validator => validator.Validate(It.IsAny<Guid>(), It.IsAny<string>()))
    //                .Returns(() => new ProcResult());

    //  var target = new ExportMessageProcessor(_loggerMock, new Mock<IMediator>().Object, svMock.Object);


    //  var modDef = new ModuleDefinition
    //  {
    //    ContentValidation = new ContentDataConfig()
    //    {
    //      Schema = null,
    //      ValidationEnabled = false
    //    }
    //  };

    //  // Validation deactivated
    //  var res = target.ValidateMetaInfo(modDef, "{}");
    //  Assert.IsTrue(res.ErrorCode == 0);

    //  //svMock.Setup(validator => validator.Validate(It.IsAny<Guid>(), It.IsAny<string>()))
    //  //      .Returns(() => new ProcResult() { ErrorCode = });

    //  // Validation active, validation succeeds
    //  modDef.ContentValidation.ValidationEnabled = true;
    //  res = target.ValidateMetaInfo(modDef, "{}");
    //  Assert.IsTrue(res.ErrorCode == 0);

    //  // Validation fails
    //  svMock.Setup(validator => validator.Validate(It.IsAny<Guid>(), It.IsAny<string>()))
    //        .Returns(() => new ProcResult() { ErrorCode = 1, Message = "error" });

    //  res = target.ValidateMetaInfo(modDef, "{}");
    //  Assert.IsTrue(res.ErrorCode == 1);
    //}

    ////[TestMethod("ExportMessageProcessor-ValidateMetaInfoTest_NoConfig")]
    ////public void ValidateMetaInfoTest_NoConfig()
    ////{

    ////}

    //[TestMethod("ExportMessageProcessor-GetMetaInfoTest")]
    //public void GetMetaInfoTest()
    //{
    //  var target = new ExportMessageProcessor(_loggerMock, new Mock<IMediator>().Object, new Mock<ISchemaValidator>().Object);

    //  var request = new ArchivingExportRequest
    //  {
    //    MsgSender = TEST_MODULE_ID,
    //    OwnerId = TEST_OWNERID,
    //    PayLoad = new ArchivingExportRequestPayload()
    //    {
    //      ContentInfo = new ContentInfoItem()
    //      {
    //        ContentHash = "sdasdjhasj3j3u7f7ew&!",
    //        MetaInfoItems = new Dictionary<string, object>()
    //        {
    //          {"key1","val1"},
    //          {"key2","val2"},
    //          {"key3","val3"},
    //          {"key4","val4"},
    //        }
    //      }
    //    }
    //  };

    //  var res = target.GetMetaInfo(request);

    //  Assert.IsTrue(res.ErrorCode == 0);
    //  Assert.IsNotNull(res.Data?.Item1);
    //  Assert.IsNotNull(res.Data?.Item2);
    //  Assert.IsTrue(res.Data.Item2.ContentInfo.MetaInfoItems.Count == 4);
    //}

    [TestMethod("ExportMessageProcessor-ConfigureTest")]
    public void ConfigureTest()
    {
      var target = new ExportMessageProcessor(_loggerMock, new Mock<IMediator>().Object, new Mock<ISchemaValidator>().Object);

      var modDefs = GetModuleDefinitions();

      var res = target.Configure(modDefs);

      Assert.IsTrue(res);
    }

    [TestMethod("ExportMessageProcessor-ConfigureTest_NOK")]
    public void ConfigureTest_NOK()
    {
      var svMock = new Mock<ISchemaValidator>();
      var target = new ExportMessageProcessor(_loggerMock, new Mock<IMediator>().Object, svMock.Object);

      var modDefs = new List<ModuleDefinition>();

      Assert.ThrowsException<ArgumentNullException>(() =>
                                                    {
                                                      target.Configure(null);
                                                    });

      var res = target.Configure(modDefs);

      Assert.IsFalse(res);


      svMock.Setup(validator => validator.RegisterSchema(It.IsAny<Guid>(), It.IsAny<JsonDocument>()))
            .Throws<Exception>();

      modDefs.Add(new ModuleDefinition()
      {
        ConfigKey = Guid.NewGuid(),
        ContentValidation = new ContentDataConfig()
        {
          Schema = JsonDocument.Parse("{}")
        }
      });

      res = target.Configure(modDefs);

      Assert.IsFalse(res);
    }

    [TestMethod("ExportMessageProcessor-ProcessRequestAsyncTest_Validate1_NOK")]
    public void ProcessRequestAsyncTest_Validate1_NOK()
    {
      var svMock = new Mock<ISchemaValidator>();
      var target = new ExportMessageProcessor(_loggerMock, new Mock<IMediator>().Object, svMock.Object);

      var request = new ArchivingExportRequest();

      var wi = new WorkItem<ArchivingExportRequest>(request);

      var res = target.ProcessRequestAsync(wi)
                      .GetAwaiter()
                      .GetResult();

      Assert.IsTrue(res.ErrorCode == ResponseCodes.ArchivingExportRequest.NotConfigured);

      var modDefs = GetModuleDefinitions();

      target.Configure(modDefs);

      request.MsgSender = "SomeUnknownSender";

      res = target.ProcessRequestAsync(wi)
                  .GetAwaiter()
                  .GetResult();

      Assert.IsTrue(res.ErrorCode == ResponseCodes.ArchivingExportRequest.UnknownModule);


      request.MsgSender = TEST_MODULE_ID;
      request.OwnerId = Guid.NewGuid()
                            .ToString();

      res = target.ProcessRequestAsync(wi)
                  .GetAwaiter()
                  .GetResult();

      Assert.IsTrue(res.ErrorCode == ResponseCodes.ArchivingExportRequest.InvalidTenant);

    }


    [TestMethod("ExportMessageProcessor-ProcessRequestAsyncTest_OK")]
    public void ProcessRequestAsyncTest_OK()
    {
      var svMock = new Mock<ISchemaValidator>();
      var repoMock = new Mock<IMediator>();
      var target = new ExportMessageProcessor(_loggerMock, repoMock.Object, svMock.Object);

      svMock.Setup(validator => validator.Validate(It.IsAny<Guid>(), It.IsAny<string>()))
            .Returns(() => new ProcResult() { ErrorCode = ResponseCodes.Accepted });

      //repoMock.Setup(repo => repo.Send(It.IsAny<BufferItemCreate>(), CancellationToken.None))
      //        .Returns(() => Task.Run(() => Guid.NewGuid()));

      var data = TestHelpers.ReadBinData(RES_DATA_BIN);
      var tmp = System.Security.Cryptography.SHA256.Create()
                      .ComputeHash(data);
      var hash = Convert.ToHexString(tmp);

      //repoMock.Setup(mediator => mediator.Send(It.IsAny<RepoDataDownload>(), CancellationToken.None))
      //        .Returns(() => Task.Run(() => new ProcResult<byte[]>() { Data = data }));

      var modDefs = GetModuleDefinitions();
      modDefs[0]
        .ContentValidation.ValidationEnabled = true;
      modDefs[0]
        .Source.ValidateHash = true;


      target.Configure(modDefs);

      var request = GetRequest(hash);

      //bool succeeded = false;

      //target.ItemProcessed += (sender, notification) =>
      //                        {
      //                          succeeded = true;
      //                        };

      var wi = new WorkItem<ArchivingExportRequest>(request);

      var res = target.ProcessRequestAsync(wi)
                      .GetAwaiter()
                      .GetResult();

      Assert.IsTrue(res.ErrorCode == ResponseCodes.Accepted);
      //Assert.IsTrue(succeeded);

    }

    [TestMethod("ExportMessageProcessor_ProcessRequestAsyncTest_WithArchiveRouteParams_OK")]
    public void ProcessRequestAsyncTest_WithArchiveRouteParams_OK()
    {
      var svMock = new Mock<ISchemaValidator>();
      var repoMock = new Mock<IMediator>();
      var target = new ExportMessageProcessor(_loggerMock, repoMock.Object, svMock.Object);

      svMock.Setup(validator => validator.Validate(It.IsAny<Guid>(), It.IsAny<string>()))
            .Returns(() => new ProcResult() { ErrorCode = ResponseCodes.Accepted });

      var data = TestHelpers.ReadBinData(RES_DATA_BIN);
      var tmp = System.Security.Cryptography.SHA256.Create()
                      .ComputeHash(data);
      var hash = Convert.ToHexString(tmp);

      var modDefs = GetModuleDefinitionsWithArchiveRouteParams();
      modDefs[0]
        .ContentValidation.ValidationEnabled = true;
      modDefs[0]
        .Source.ValidateHash = true;


      target.Configure(modDefs);

      var request = GetRequest(hash);

      var wi = new WorkItem<ArchivingExportRequest>(request);

      var res = target.ProcessRequestAsync(wi)
                      .GetAwaiter()
                      .GetResult();

      Assert.IsTrue(res.ErrorCode == ResponseCodes.Accepted);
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
        {

        }
      });

      return modDefs;
    }

    private static List<ModuleDefinition> GetModuleDefinitionsWithArchiveRouteParams()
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
        {

        },
        RouteParams = JObject.FromObject(new {plant = "FeS",product = "ABS8" }).ToObject<ArchiveRouteParameters>()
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
}
