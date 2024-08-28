using Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive.Shared.Configuration;
using Bosch.Nexeed.ArchivingBridge.Adapter.ZipFileHandler.Model;
using Microsoft.Extensions.Logging;
using Moq;

namespace ArchivingBridge.Adapter.ZipFileHandler.Test
{
  [TestClass]
  public class IxarAttributesTests
  {
    private Mock<ILogger> _loggerMock = null!;
    private Mock<ProdArchiveConfig> _prodArchiveConfigMock = null!;

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger>();
      _prodArchiveConfigMock = new Mock<ProdArchiveConfig>();
    }

    [TestMethod]
    public void Constructor_InitializesDictionaries()
    {
      // Arrange & Act
      var ixarAttributes = new IxarAttributes(new Dictionary<string, string>());

      // Assert
      Assert.IsNotNull(ixarAttributes.Attributes);
    }

    [TestMethod]
    public void AddAttribute_AddsAttributeCorrectly()
    {
      // Arrange
      var ixarAttributes = new IxarAttributes(new Dictionary<string, string>());

      // Act
      ixarAttributes.AddAttribute("TestAttribute", "TestValue");

      // Assert
      Assert.IsTrue(ixarAttributes.Attributes.ContainsKey("TESTATTRIBUTE"));
      Assert.AreEqual("TestValue", ixarAttributes.Attributes["TESTATTRIBUTE"]);
    }

    [TestMethod]
    public void GetSettings_ReturnsCorrectValue()
    {
      // Arrange
      var configData = new Dictionary<string, string> { { "TestSetting", "TestValue" } };
      var ixarAttributes = new IxarAttributes(configData);

      // Act
      var result = ixarAttributes.GetSettings("TestSetting");

      // Assert
      Assert.AreEqual("TestValue", result);
    }

    [TestMethod]
    public void ClearDynamicData_ClearsDynamicAttributes()
    {
      // Arrange
      var ixarAttributes = new IxarAttributes(new Dictionary<string, string>());
      ixarAttributes.AddAttribute("TestAttribute", "TestValue");

      // Act
      ixarAttributes.ClearDynamicData();

      // Assert
      Assert.AreEqual(0, ixarAttributes.Attributes.Count);
    }
  }
}
