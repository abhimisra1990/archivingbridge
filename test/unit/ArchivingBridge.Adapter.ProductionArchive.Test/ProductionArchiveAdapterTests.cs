using System.IO.Compression;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive;
using Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive.Shared.Configuration;
using Bosch.Nexeed.ArchivingBridge.Adapter.ZipFileHandler;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using Bosch.Nexeed.ArchivingBridge.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using Moq;

namespace ArchivingBridge.Adapter.ProductionArchive.Test;

[TestClass]
public class ProductionArchiveAdapterTests
{
  private Mock<IMediator>? _mediatorMock;
  private Mock<ILogger<ProductionArchiveAdapter>>? _loggerMock;
  private ProductionArchiveAdapter? _productionArchiveAdapter;
  private Mock<IDelayProvider>? _delayProviderMock;

  [TestInitialize]
  public void Setup()
  {
    _loggerMock = new Mock<ILogger<ProductionArchiveAdapter>>();
    _mediatorMock = new Mock<IMediator>();
    _loggerMock = new Mock<ILogger<ProductionArchiveAdapter>>();
    _delayProviderMock = new Mock<IDelayProvider>();

    // Setup the delay provider to do nothing on Sleep
    _delayProviderMock.Setup(dp => dp.SleepAsync(It.IsAny<int>())).Callback<int>((_) => { /* Do nothing */ });

    _productionArchiveAdapter = new ProductionArchiveAdapter(
        _loggerMock.Object,
        _mediatorMock.Object,
        _delayProviderMock.Object
    );
  }

  [TestMethod]
  public void ProcessRequest_ShouldEnqueueExportNotification()
  {
    // Arrange
    var exportNotification = new ExportNotification();

    // Act
    var result = _productionArchiveAdapter?.ProcessRequest(exportNotification);

    // Assert
    Assert.IsTrue(result?.Result);
  }


  [TestMethod]
  public void Initialize_ValidModuleConfig_ReturnsTrue()
  {
    // Arrange
    var moduleConfig = GetModuleConfig();
    var exportDataBundle = GetExportDataBundle();

    _mediatorMock?.Setup(m => m.Send(It.IsAny<ExportBundleRequest>(), It.IsAny<CancellationToken>()))
           .ReturnsAsync(new List<ExportDataBundle>() { exportDataBundle });

    // Act
    var result = _productionArchiveAdapter?.Initialize(moduleConfig);

    // Assert
    Assert.IsTrue(result?.Result);
    _delayProviderMock?.Verify(dp => dp.SleepAsync(It.IsAny<int>()), Times.AtLeastOnce);

  }

  [TestMethod]
  public void Initialize_ValidModuleConfig_WithExportNotification_ReturnsTrue()
  {
    // Arrange
    var moduleConfig = GetModuleConfig();
    var exportDataBundle = GetExportDataBundle();

    _mediatorMock?.Setup(m => m.Send(It.IsAny<ExportBundleRequest>(), It.IsAny<CancellationToken>()))
                 .ReturnsAsync(new List<ExportDataBundle> { exportDataBundle });

    var expectedRecord = new ExportDataRecord
    {
      Identifier = Guid.NewGuid()
    };

    _mediatorMock?.Setup(x => x.Send(It.IsAny<ExportDataRecordRequest>(), default))
                 .ReturnsAsync(expectedRecord);

    var exportNotification = new ExportNotification
    {
      ConfigKey = Guid.NewGuid(),
      Identifier = Guid.NewGuid()
    };

    // Act
    _productionArchiveAdapter?.ProcessRequest(exportNotification);
    var result = _productionArchiveAdapter?.Initialize(moduleConfig);

    // Assert
    Assert.IsTrue(result?.Result);
  }

  [TestMethod]
  public void Initialize_NullModuleConfig_ThrowsArgumentException()
  {
    // Arrange
    ModuleConfig? moduleConfig = null;

    // Act & Assert
    Assert.ThrowsException<ArgumentException>(() =>
    {
      _productionArchiveAdapter!.Initialize(moduleConfig).GetAwaiter().GetResult();
    });
  }

  [TestMethod]
  public void Initialize_ValidModuleConfig_WithExportNotification_CallsSendMethod()
  {
    // Arrange
    var moduleConfig = GetModuleConfig();
    var exportDataBundle = GetExportDataBundle();

    _mediatorMock?.Setup(m => m.Send(It.IsAny<ExportBundleRequest>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(new List<ExportDataBundle> { exportDataBundle });

    _mediatorMock?.Setup(x => x.Send(It.IsAny<ExportDataRecordRequest>(), default))
                   .ReturnsAsync((ExportDataRecord?)null);

    var exportNotification = new ExportNotification
    {
      Identifier = Guid.NewGuid()
    };

    // Act
    _productionArchiveAdapter?.ProcessRequest(exportNotification);
    var result = _productionArchiveAdapter?.Initialize(moduleConfig);

    // Assert
    Assert.IsTrue(result?.Result);
  }

  [TestMethod]
  public async Task CheckReEnterBundleCopyProcess_WhenCalled_ProcessesBundles()
  {
    // Arrange
    var configKey = Guid.NewGuid();
    var exportDataBundle = GetExportDataBundle();

    _mediatorMock?.Setup(m => m.Send(It.IsAny<ExportBundleRequest>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(new List<ExportDataBundle> { exportDataBundle });

    // Act
    var method = _productionArchiveAdapter?.GetType().GetMethod("CheckReEnterBundleCopyProcess", BindingFlags.NonPublic | BindingFlags.Instance);
    await (Task)method.Invoke(_productionArchiveAdapter, new object[] { configKey });

    // Assert
    _mediatorMock?.Verify(m => m.Send(It.IsAny<ExportBundleRequest>(), It.IsAny<CancellationToken>()), Times.Once);
    _delayProviderMock?.Verify(d => d.SleepAsync(It.IsAny<int>()), Times.Never);
  }

  [TestMethod]
  public async Task CollectItem_WithValidItem_ProcessesItem()
  {
    // Arrange
    var notification = new ExportNotification { Identifier = Guid.NewGuid() };
    var record = new ExportDataRecord()
    {
      Identifier = Guid.NewGuid(),
      ConfigKey = Guid.NewGuid(),
      ContentId = "SampleContentId",
      ContentData = new byte[] { 0x00, 0x01, 0x02 },
      ContentMetaInfo = "{ \"UniqueIdentifier\": \"Date\", \"UniqueDate\": \"" + DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss") + "\" }",
      ContentType = "SampleContentType",
      ContentHash = "SampleContentHash",
      ArchivingState = 1,
      ArchivingDate = DateTimeOffset.Now,
      LastChanged = DateTimeOffset.Now,
      RetryCount = 1,
      LastMessage = "SampleLastMessage",
      CustomData = "{ \"bundleName\": \"test.zip\" }"

    };

    _mediatorMock?.Setup(m => m.Send(It.IsAny<ExportDataRecordRequest>(), default))
                 .ReturnsAsync(record);

    // Act
    var method = _productionArchiveAdapter?.GetType().GetMethod("CollectItem", BindingFlags.NonPublic | BindingFlags.Instance);
    await (Task)method.Invoke(_productionArchiveAdapter, new object[] { notification });

    // Assert
    _mediatorMock?.Verify(m => m.Send(It.IsAny<ExportDataRecordRequest>(), default), Times.Once);
  }

  private byte[] TestCreateZipArchive(string[] fileNames)
  {
    using (var memoryStream = new MemoryStream())
    {
      using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
      {
        foreach (var fileName in fileNames)
        {
          var entry = archive.CreateEntry(fileName);
          using (var entryStream = entry.Open())
          using (var streamWriter = new StreamWriter(entryStream, Encoding.UTF8))
          {
            streamWriter.Write("Test content");
          }
        }
      }
      return memoryStream.ToArray();
    }
  }

 


  private ExportDataBundle GetExportDataBundle()
  {
    return new ExportDataBundle
    {
      Identifier = Guid.NewGuid(),
      State = ExportBundleState.Committed,
      CustomData = "{ \"bundleName\": \"test.zip\" }",
      LastChanged = DateTimeOffset.Now,
      DateCreated = DateTimeOffset.Now,
      ExportDataRecords = new List<ExportDataRecord>
           {
               new ExportDataRecord
               {
                   Identifier = Guid.NewGuid(),
                   ConfigKey = Guid.NewGuid(),
                   ContentId = "SampleContentId",
                   ContentData = TestCreateZipArchive(new[] { "test.txt" }),
                   ContentMetaInfo = "{ \"UniqueIdentifier\": \"Date\", \"UniqueDate\": \"" +  DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")  + "\" }",
                   ContentType = "SampleContentType",
                   ContentHash = "SampleContentHash",
                   ArchivingState = 1,
                   ArchivingDate = DateTimeOffset.Now,
                   LastChanged = DateTimeOffset.Now,
                   RetryCount = 1,
                   LastMessage = "SampleLastMessage",
                   CustomData = "{ \"bundleName\": \"test.zip\" }"
               }
           }
    };
  }

  private ModuleConfig GetModuleConfig()
  {
    var prodArchiveConfig = new ProdArchiveConfig
    {
      Name = "SampleName",
      ExportWorkers = 5,
      RemoveBundleEntriesFromDb = true,
      ArchiveId = "SampleArchiveId",
      Export = new ExportSettings
      {
        MaxBundleSize = 100,
        CiInputShare = Path.Combine(Environment.CurrentDirectory, "InputShare"),
        TempDataPath = Path.Combine(Environment.CurrentDirectory, "TempData"),
        TargetDbConnectionString = "SampleDbConnectionString",
        UniqueIdentifierColumnName = "SampleUniqueIdentifier",
        UniqueIdentifierPropertyName = "UniqueIdentifier",
        UniqueDateColumnName = "SampleUniqueDate",
        UniqueDatePropertyName = "UniqueDate",
        ExportTimeout = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")
      },
      Import = new ImportSettings
      {
        VerifyFiles = true,
        Datasource = new DatasourceSettings
        {
          Url = "SampleUrl",
          Parameters = new Dictionary<string, string>
                   {
                       { "Param1", "Value1" },
                       { "Param2", "Value2" }
                   }
        }
      },
      DataTypes = new Dictionary<string, string>
           {
               { "Type1", "Value1" },
               { "Type2", "Value2" }
           },
      IxAttrib = new IxAttribSettings
      {
        AccessTableNamePattern = "SampleAccessTableNamePattern",
        TableNamePattern = "SampleTableNamePattern",
        DocumentFormat = "SampleDocumentFormat",
        ArchivingDateExpression = "SampleArchivingDateExpression",
        DocIdType = "SampleDocIdType",
        ArchiveIdType = "SampleArchiveIdType",
        DateTimeFormat = "SampleDateTimeFormat"
      },
      Commmands = new CmdSettings
      {
        DocType = "SampleDocType",
        ArchiveId = "SampleArchiveId"
      }
    };

    var moduleConfig = new ModuleConfig
    {
      Identifier = Guid.NewGuid(),
      ModuleId = "SampleModuleId",
      AdapterType = "SampleAdapterType",
      TenantId = "SampleTenantId",
      Settings = new Dictionary<string, JsonDocument>
           {
               { "adapter", JsonDocument.Parse(JsonSerializer.Serialize(prodArchiveConfig)) }
    }
    };

    return moduleConfig;
  }
}
