using System.Text.Json;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Microsoft.Extensions.Logging;
using Moq;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Test
{
  [TestClass]
  public class ExportManagerTest
  {
    private static readonly string TEST_OWNERID = Guid.NewGuid()
                                             .ToString();

    private static readonly string TEST_MODULE_ID = "TestModule";

    private ILogger<ExportManager> _loggerMock = TestHelpers.GetLoggerMock<ExportManager>();


    [TestInitialize]
    public void TestInit()
    {

    }

    [TestMethod("ExportManager-InitializeTest_NoConfig")]
    public void InitializeTest_NoConfig()
    {
      var cfgMock = new Mock<IConfigDataRepo>();

      var expMan = new ExportManager(_loggerMock, cfgMock.Object, new Mock<IExportMessageProcessor>().Object, AdapterResolver);

      cfgMock.Setup(repo => repo.ReadAll())
             .Returns(ReadAllEmptyList);

      var res = expMan.Initialize();

      Assert.IsTrue(res.Result);
    }

    [TestMethod("ExportManager-InitializeTest_Ex")]
    public void InitializeTest_Ex()
    {
      var cfgMock = new Mock<IConfigDataRepo>();

      var expMan = new ExportManager(_loggerMock, cfgMock.Object, new Mock<IExportMessageProcessor>().Object, AdapterResolver);

      cfgMock.Setup(repo => repo.ReadAll())
             .Throws<Exception>();

      var res = expMan.Initialize();

      Assert.IsFalse(res.Result);
    }

    [TestMethod("ExportManager-InitializeTest_OK")]
    public void InitializeTest_OK()
    {
      var cfgMock = new Mock<IConfigDataRepo>();
      var empMock = new Mock<IExportMessageProcessor>();

      var expMan = new ExportManager(_loggerMock, cfgMock.Object, empMock.Object, AdapterResolver);

      cfgMock.Setup(repo => repo.ReadAll())
             .Returns(ReadAll("ok"));
      empMock.Setup(processor => processor.Configure(It.IsAny<List<ModuleDefinition>>()))
             .Returns(true);

      var res = expMan.Initialize();

      Assert.IsTrue(res.Result);
    }

    [TestMethod("ExportManager-InitializeTest_NOK_1")]
    public void InitializeTest_NOK_1()
    {
      var cfgMock = new Mock<IConfigDataRepo>();
      var empMock = new Mock<IExportMessageProcessor>();

      var expMan = new ExportManager(_loggerMock, cfgMock.Object, empMock.Object, AdapterResolver);

      cfgMock.Setup(repo => repo.ReadAll())
             .Returns(ReadAll("Nok"));
      empMock.Setup(processor => processor.Configure(It.IsAny<List<ModuleDefinition>>()))
             .Returns(true);

      var res = expMan.Initialize();

      Assert.IsFalse(res.Result);
    }

    [TestMethod("ExportManager-InitializeTest_NOK_2")]
    public void InitializeTest_NOK_2()
    {
      var cfgMock = new Mock<IConfigDataRepo>();
      var empMock = new Mock<IExportMessageProcessor>();

      var expMan = new ExportManager(_loggerMock, cfgMock.Object, empMock.Object, AdapterResolver);

      cfgMock.Setup(repo => repo.ReadAll())
             .Returns(ReadAll("ok"));
      empMock.Setup(processor => processor.Configure(It.IsAny<List<ModuleDefinition>>()))
             .Returns(false);

      var res = expMan.Initialize();

      Assert.IsFalse(res.Result);
    }

    [TestMethod("ExportManager-InitializeAdapterTest_OK")]
    public void InitializeAdapterTest_OK()
    {
      var cfgMock = new Mock<IConfigDataRepo>();
      var empMock = new Mock<IExportMessageProcessor>();

      var expMan = new ExportManager(_loggerMock, cfgMock.Object, empMock.Object, AdapterResolver);

      empMock.Setup(processor => processor.Configure(It.IsAny<List<ModuleDefinition>>()))
             .Returns(true);

      var res = expMan.InitializeAdapter(CreateModuleConfig());

      Assert.IsNotNull(res);

      Assert.IsTrue(res.Result);
    }

    [TestMethod("ExportManager-InitializeAdapterTest_NOK")]
    public void InitializeAdapterTest_NOK()
    {
      var cfgMock = new Mock<IConfigDataRepo>();
      var empMock = new Mock<IExportMessageProcessor>();

      var expMan = new ExportManager(_loggerMock, cfgMock.Object, empMock.Object, AdapterResolver);

      empMock.Setup(processor => processor.Configure(It.IsAny<List<ModuleDefinition>>()))
             .Returns(true);

      var res = expMan.InitializeAdapter(CreateModuleConfig("NOK"));

      Assert.IsNotNull(res);

      Assert.IsFalse(res.Result);
    }

    [TestMethod("ExportManager-InitializeAdapterTest_Skip")]
    public void InitializeAdapterTest_Skip()
    {
      var cfgMock = new Mock<IConfigDataRepo>();
      var empMock = new Mock<IExportMessageProcessor>();

      var expMan = new ExportManager(_loggerMock, cfgMock.Object, empMock.Object, AdapterResolver);

      empMock.Setup(processor => processor.Configure(It.IsAny<List<ModuleDefinition>>()))
             .Returns(true);

      var res = expMan.InitializeAdapter(CreateModuleConfig("OK"), Guid.NewGuid());

      Assert.IsNull(res.Result);
    }


    #region Helper methods

    private static IArchivingAdapter AdapterResolver(string key)
    {
      var archAdapterMock = new Mock<IArchivingAdapter>();

      switch (key.ToLower())
      {
        case "ok":
          archAdapterMock.Setup(adapter => adapter.Initialize(It.IsAny<ModuleConfig>()))
                         .ReturnsAsync(true);
          break;

        default:
          archAdapterMock.Setup(adapter => adapter.Initialize(It.IsAny<ModuleConfig>()))
                         .ReturnsAsync(false);
          break;
      }

      return archAdapterMock.Object;
    }

    private async Task<List<ModuleConfig?>> ReadAllEmptyList()
    {
      await Task.CompletedTask;
      return [];
    }

    private static async Task<List<ModuleConfig?>> ReadAll(string adapterType = "ok")
    {
      var list = new List<ModuleConfig?> { CreateModuleConfig(adapterType) };

      await Task.CompletedTask;
      return list;
    }

    private static ModuleConfig CreateModuleConfig(string adapterType = "ok")
    {
      return new ModuleConfig()
      {
        AdapterType = adapterType,
        Identifier = Guid.NewGuid(),
        ModuleId = TEST_MODULE_ID,
        TenantId = TEST_OWNERID,
        Settings = new Dictionary<string, JsonDocument>()
        {
          { "contentFormat", JsonDocument.Parse("{}") },
          { "module", JsonDocument.Parse("{}") },
          { "adapter", JsonDocument.Parse("{}") },
        }
      };
    }

    #endregion


  }
}
