using System.Text.Json;
using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive;
using Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive.Shared.Configuration;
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
  private Mock<ILoggerFactory>? _loggerFactoryMock;
  private Mock<IDatasourceConfig>? _dsConfigMock;
  private Mock<ILogger<ProductionArchiveAdapter>>? _loggerMock;
  private ProductionArchiveAdapter? _productionArchiveAdapter;
  private Mock<IDelayProvider>? _delayProviderMock;

  [TestInitialize]
  public void Setup()
  {
    _mediatorMock = new Mock<IMediator>();
    _loggerFactoryMock = new Mock<ILoggerFactory>();
    _dsConfigMock = new Mock<IDatasourceConfig>();
    _loggerMock = new Mock<ILogger<ProductionArchiveAdapter>>();
    _delayProviderMock = new Mock<IDelayProvider>();

    // Setup the delay provider to do nothing on Sleep
    _delayProviderMock.Setup(dp => dp.Sleep(It.IsAny<int>())).Callback<int>((_) => { /* Do nothing */ });

    _productionArchiveAdapter = new ProductionArchiveAdapter(
        _loggerMock.Object,
        _mediatorMock.Object,
        _loggerFactoryMock.Object,
        _dsConfigMock.Object,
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
    Assert.IsTrue(result);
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
    Assert.IsTrue(result);
    _delayProviderMock?.Verify(dp => dp.Sleep(It.IsAny<int>()), Times.AtLeastOnce);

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
    Assert.IsTrue(result);
  }

  [TestMethod]
  public void Initialize_NullModuleConfig_ThrowsArgumentException()
  {
    // Arrange
    ModuleConfig? moduleConfig = null;

    // Act & Assert
    Assert.ThrowsException<ArgumentException>(() => _productionArchiveAdapter?.Initialize(moduleConfig));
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
    Assert.IsTrue(result);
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
                   ContentData = new byte[] { 0x00, 0x01, 0x02 },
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
