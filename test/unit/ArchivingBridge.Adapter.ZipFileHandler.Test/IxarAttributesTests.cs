using Bosch.Nexeed.ArchivingBridge.Adapter.ZipFileHandler.Model;

namespace ArchivingBridge.Adapter.ZipFileHandler.Test
{
  [TestClass]
  public class IxarAttributesTests
  {
    [TestMethod]
    public void Constructor_InitializesDictionaries()
    {
      // Arrange & Act
      var ixarAttributes = new IxarAttributes([]);

      // Assert
      Assert.IsNotNull(ixarAttributes.Attributes);
    }

    [TestMethod]
    public void AddAttribute_AddsAttributeCorrectly()
    {
      // Arrange
      var ixarAttributes = new IxarAttributes([]);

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
      var ixarAttributes = new IxarAttributes([]);
      ixarAttributes.AddAttribute("TestAttribute", "TestValue");

      // Act
      ixarAttributes.ClearDynamicData();

      // Assert
      Assert.AreEqual(0, ixarAttributes.Attributes.Count);
    }
  }
}
