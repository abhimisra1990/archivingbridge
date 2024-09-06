using System.ComponentModel.DataAnnotations;
using Bosch.Nexeed.ArchivingBridge.Validation;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ArchivingBridge.Shared.Test
{
  [TestClass]
  public class StringComparisonAttributeTests
  {
    [TestMethod]
    public void Constructor_ShouldInitialize_WhenParametersAreValid()
    {
      // Act
      var attribute = new StringComparisonAttribute("test", StringComparisonType.Equal);

      // Assert
      Assert.IsNotNull(attribute);
    }

    [TestMethod]
    [ExpectedException(typeof(System.InvalidCastException))]
    public void IsValid_ShouldThrowInvalidCastException_WhenValueIsNotString()
    {
      // Arrange
      var attribute = new StringComparisonAttribute("test", StringComparisonType.Equal);
      var validationContext = new ValidationContext(new { DisplayName = "TestField" });

      // Act
      var result = attribute.GetValidationResult(123, validationContext);
    }
  }
}
