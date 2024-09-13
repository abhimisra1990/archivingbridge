using System.Text.Json;
using Bosch.Nexeed.ArchivingBridge.Model;
using Microsoft.Extensions.Logging;
using Moq;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Test
{
  [TestClass]
  public class MetaDataValidatorTest
  {
    private const string RES_SCHEMA = "Bosch.Nexeed.ArchivingBridge.DataExport.Test.Resources.MetaDataSchema.json";
    private const string RES_DATA_OK = "Bosch.Nexeed.ArchivingBridge.DataExport.Test.Resources.MetaDataOk.json";
    private const string RES_DATA_NOK1 = "Bosch.Nexeed.ArchivingBridge.DataExport.Test.Resources.MetaDataNOK_1.json";

    private static Guid _schemaId;
    private ILogger<MetaDataValidator> _loggerMock = TestHelpers.GetLoggerMock<MetaDataValidator>();
    private JsonDocument? _schema;

    [TestInitialize]
    public void TestInit()
    {
      _schemaId = Guid.NewGuid();
      _schema = JsonDocument.Parse(TestHelpers.ReadJsonData(RES_SCHEMA));

    }

    [TestMethod]
    public void RegisterTest()
    {
      var mdv = new MetaDataValidator(_loggerMock);

      mdv.RegisterSchema(_schemaId, _schema!);

      Assert.IsTrue(mdv.IsRegistered(_schemaId));
    }

    [TestMethod]
    public void ValidateTest_Ok()
    {
      var mdv = new MetaDataValidator(_loggerMock);

      mdv.RegisterSchema(_schemaId, _schema!);


      var data = TestHelpers.ReadJsonData(RES_DATA_OK);

      var res = mdv.Validate(_schemaId, data);

      Assert.IsNotNull(res);
      Assert.AreEqual(0, res.ErrorCode);
    }

    [TestMethod]
    public void ValidateTest_NoSchema()
    {
      var mdv = new MetaDataValidator(_loggerMock);

      var res = mdv.Validate(_schemaId, "{}");


      Assert.IsNotNull(res);
      Assert.AreEqual(ResponseCodes.ArchivingExportRequest.NoSchemaAvailable, res.ErrorCode);
    }

    [TestMethod]
    public void ValidateTest_MissingField()
    {
      var mdv = new MetaDataValidator(_loggerMock);

      mdv.RegisterSchema(_schemaId, _schema!);


      var data = TestHelpers.ReadJsonData(RES_DATA_NOK1);

      var res = mdv.Validate(_schemaId, data);

      Assert.IsNotNull(res);
      Assert.AreEqual(ResponseCodes.ArchivingExportRequest.SchemaValidationError, res.ErrorCode);
    }
  }
}
