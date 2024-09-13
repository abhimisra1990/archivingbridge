using Bosch.Nexeed.ArchivingBridge.Adapter.ZipFileHandler;

namespace ArchivingBridge.Adapter.ZipFileHandler.Test
{
  [TestClass]
  public class MetadataFilterTests
  {
    private MetadataFilter _metadataFilter = null!;

    [TestInitialize]
    public void Setup()
    {
      _metadataFilter = new MetadataFilter();
    }

    [TestMethod]
    public void AddFilterParameter_ShouldAddNewTagAttributeAndValue()
    {
      // Arrange
      string tag = "testTag";
      string attribute = "testAttribute";
      string attributeValue = "testValue";

      // Act
      _metadataFilter.AddFilterParameter(tag, attribute, attributeValue);

      // Assert
      Assert.IsTrue(_metadataFilter.ContainsTag(tag));
      CollectionAssert.Contains(_metadataFilter.GetAttributes(tag), attribute);
      Assert.IsTrue(_metadataFilter.GetAttributeValues(tag, attribute).Contains(attributeValue));
    }

    [TestMethod]
    public void ContainsTag_ShouldReturnTrueForExistingTag()
    {
      // Arrange
      string tag = "testTag";
      _metadataFilter.AddFilterParameter(tag, "testAttribute", "testValue");

      // Act
      bool result = _metadataFilter.ContainsTag(tag);

      // Assert
      Assert.IsTrue(result);
    }

    [TestMethod]
    public void GetTags_ShouldReturnAllTags()
    {
      // Arrange
      _metadataFilter.AddFilterParameter("testTag", "testAttribute", "testValue");
      _metadataFilter.AddFilterParameter("tag2", "testAttribute2", "testValue2");

      // Act
      List<string> tags = _metadataFilter.GetTags();

      // Assert
      Assert.AreEqual(2, tags.Count);
      CollectionAssert.Contains(tags, "testTag");
      CollectionAssert.Contains(tags, "tag2");
    }

    [TestMethod]
    public void GetAttributes_ShouldReturnAllAttributesForTag()
    {
      // Arrange
      string tag = "testTag";
      _metadataFilter.AddFilterParameter(tag, "testAttribute", "testValue");
      _metadataFilter.AddFilterParameter(tag, "testAttribute2", "testValue2");

      // Act
      List<string> attributes = _metadataFilter.GetAttributes(tag);

      // Assert
      Assert.AreEqual(2, attributes.Count);
      CollectionAssert.Contains(attributes, "testAttribute");
      CollectionAssert.Contains(attributes, "testAttribute2");
    }

    [TestMethod]
    public void GetAttributeValues_ShouldReturnAllValuesForTagAndAttribute()
    {
      // Arrange
      string tag = "testTag";
      string attribute = "testAttribute";
      _metadataFilter.AddFilterParameter(tag, attribute, "testValue");
      _metadataFilter.AddFilterParameter(tag, attribute, "testValue2");

      // Act
      HashSet<string> values = _metadataFilter.GetAttributeValues(tag, attribute);

      // Assert
      Assert.AreEqual(2, values.Count);
      Assert.IsTrue(values.Contains("testValue"));
      Assert.IsTrue(values.Contains("testValue2"));
    }
  }
}
