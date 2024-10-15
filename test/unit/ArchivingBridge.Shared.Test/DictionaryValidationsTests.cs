using System.ComponentModel.DataAnnotations;
using Bosch.Nexeed.ArchivingBridge.Validation;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ArchivingBridge.Shared.Test
{
  [TestClass]
  public class ValidateDictionaryCountAttributeTests
  {
    [TestMethod]
    public void Constructor_ShouldInitialize_WhenParametersAreValid()
    {
      // Act
      var attribute = new ValidateDictionaryCountAttribute(5, "TestDictionary");

      // Assert
      Assert.IsNotNull(attribute);
    }

    [TestMethod]
    public void IsValid_ShouldReturnSuccess_WhenDictionaryCountIsWithinLimit()
    {
      // Arrange
      var attribute = new ValidateDictionaryCountAttribute(5, "TestDictionary");
      var validationContext = new ValidationContext(new { DisplayName = "TestField" });
      var dictionary = new Dictionary<string, string>
            {
                { "key1", "value1" },
                { "key2", "value2" }
            };

      // Act
      var result = attribute.GetValidationResult(dictionary, validationContext);

      // Assert
      Assert.AreEqual(ValidationResult.Success, result);
    }

    [TestMethod]
    public void IsValid_ShouldReturnError_WhenDictionaryCountExceedsLimit()
    {
      // Arrange
      var attribute = new ValidateDictionaryCountAttribute(1, "TestDictionary");
      var validationContext = new ValidationContext(new { DisplayName = "TestField" });
      var dictionary = new Dictionary<string, string>
            {
                { "key1", "value1" },
                { "key2", "value2" }
            };

      // Act
      var result = attribute.GetValidationResult(dictionary, validationContext);

      // Assert
      Assert.IsNotNull(result);
      Assert.AreEqual($"The TestDictionary count exceeding the maximum limit configured. MaxLimit: 1.", result.ErrorMessage);
    }
  }

  [TestClass]
  public class ValidateDictionaryLengthAttributeTests
  {
    [TestMethod]
    public void Constructor_ShouldInitialize_WhenParametersAreValid()
    {
      // Act
      var attribute = new ValidateDictionaryLengthAttribute(20, "TestDictionary");

      // Assert
      Assert.IsNotNull(attribute);
    }

    [TestMethod]
    public void IsValid_ShouldReturnError_WhenDictionaryLengthExceedsLimit()
    {
      // Arrange
      var attribute = new ValidateDictionaryLengthAttribute(10, "TestDictionary");
      var validationContext = new ValidationContext(new { DisplayName = "TestField" });
      var dictionary = new Dictionary<string, string>
            {
                { "key1", "value1" },
                { "key2", "value2" }
            };

      // Act
      var result = attribute.GetValidationResult(dictionary, validationContext);

      // Assert
      Assert.IsNotNull(result);
      Assert.AreEqual($"The TestDictionary length exceeding the max length configured. Max Length: 10.", result.ErrorMessage);
    }
  }
}
