using ArchivingBridge.Adapter.ProductionArchive.RestoreHandler.Model;
using Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.DataContracts;
using ICSharpCode.SharpZipLib.Zip;

namespace ArchivingBridge.Adapter.ProductionArchive.RestoreHandler.Test.Model
{
  [TestClass]
  public class ProcessLogInternalDataTests
  {
    [TestMethod]
    public void DefaultConstructor_ShouldInitializePropertiesToNull()
    {
      // Arrange
      var processLogData = new ProcessLogInternalData();

      // Act & Assert
      Assert.IsNull(processLogData.NewProcLog);
      Assert.IsNull(processLogData.ResultXmlFile);
      Assert.IsNull(processLogData.ChecksumFile);
    }

    [TestMethod]
    public void ParameterizedConstructor_SetsProperties()
    {
      // Arrange
      var processLog = new ProcessLog { Path = "example/path", ResultXmlFound = true };
      var resultXmlFile = new ZipEntry(processLog.Path);
      var checksumFile = new ZipEntry(processLog.Path);

      // Act
      var processLogData = new ProcessLogInternalData(processLog, resultXmlFile, checksumFile);

      // Assert
      Assert.AreEqual(processLog, processLogData.NewProcLog);
      Assert.AreEqual(resultXmlFile, processLogData.ResultXmlFile);
      Assert.AreEqual(checksumFile, processLogData.ChecksumFile);
    }
  }
}
