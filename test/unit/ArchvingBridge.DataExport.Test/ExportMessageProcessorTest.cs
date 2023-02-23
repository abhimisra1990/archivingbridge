using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Clients;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Model;
using Microsoft.Extensions.Logging;
using Moq;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Test
{
  [TestClass]
  public class ExportMessageProcessorTest
  {
    private const string RES_DATA_BIN = "Bosch.Nexeed.ArchivingBridge.DataExport.Test.Resources.TestArchive.zip";

    private readonly ILogger<ExportMessageProcessor> _loggerMock = TestHelpers.GetLoggerMock<ExportMessageProcessor>();

    [TestInitialize]
    public void TestInit()
    {
    
    }

    [TestMethod]
    public void ValidateHashcodeTest()
    {
      var target = new ExportMessageProcessor(_loggerMock, new Mock<IArchivingSourceServiceClient>().Object, new Mock<IExportBufferRepo>().Object, new Mock<ISchemaValidator>().Object);

      var data = TestHelpers.ReadBinData(RES_DATA_BIN);
      var tmp = System.Security.Cryptography.HashAlgorithm.Create("SHA256")
                      .ComputeHash(data);
      var hash = Convert.ToBase64String(tmp);

      var res = target.ValidateHashcode(data, hash);

      Assert.IsTrue(res.ErrorCode == 0);

    }

    [TestMethod]
    public void ProcessRequestAsyncTest()
    {

    }

  }
}