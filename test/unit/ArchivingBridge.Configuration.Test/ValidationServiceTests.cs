using System.ComponentModel.DataAnnotations;
using Bosch.Nexeed.ArchivingBridge.Validation;

namespace ArchivingBridge.Configuration.Validation.Tests
{
  [TestClass]
  public class ValidationServiceTests
  {
    private ValidationService _validationService = null!;

    [TestInitialize]
    public void Initialize()
    {
      _validationService = new ValidationService();
    }

    [TestMethod]
    public void Validate_ValidModel_ReturnsNoErrors()
    {
      // Arrange
      var model = new TestModel { Name = "Valid Name" };

      // Act
      var results = _validationService!.Validate(model);

      // Assert
      Assert.AreEqual(0, results.Count);
    }

    [TestMethod]
    public void ValidateGuidId_ValidGuid_ReturnsNoErrors()
    {
      // Arrange
      var validGuid = Guid.NewGuid();
      var validationResults = new List<ValidationResult>();

      // Act
      var results = _validationService!.ValidateGuidId("TestGuid", validGuid, validationResults);

      // Assert
      Assert.AreEqual(0, results.Count);
    }

    [TestMethod]
    public void ValidateGuidId_EmptyGuid_ReturnsError()
    {
      // Arrange
      var emptyGuid = Guid.Empty;
      var validationResults = new List<ValidationResult>();

      // Act
      var results = _validationService!.ValidateGuidId("TestGuid", emptyGuid, validationResults);

      // Assert
      Assert.AreEqual(1, results.Count);
      Assert.AreEqual($"Invalid Identifier TestGuid", results[0].ErrorMessage);
    }

    [TestMethod]
    public void ValidateString_ValidString_ReturnsNoErrors()
    {
      // Arrange
      var validString = "Valid String";
      var validationResults = new List<ValidationResult>();

      // Act
      var results = _validationService!.ValidateString("TestString", validString, validationResults);

      // Assert
      Assert.AreEqual(0, results.Count);
    }

    [TestMethod]
    public void ValidateString_NullOrEmptyString_ReturnsError()
    {
      // Arrange
      var invalidString = "";
      var validationResults = new List<ValidationResult>();

      // Act
      var results = _validationService!.ValidateString("TestString", invalidString, validationResults);

      // Assert
      Assert.AreEqual(1, results.Count);
      Assert.IsTrue(results[0]?.ErrorMessage?.Contains("cannot be null or empty"));
    }

    [TestMethod]
    public void ValidateString_ExceedsMaxLength_ReturnsError()
    {
      // Arrange
      var longString = new string('a', 101); // Assuming DEFAULT_STRING_LENGTH is 100
      var validationResults = new List<ValidationResult>();

      // Act
      var results = _validationService!.ValidateString("TestString", longString, validationResults);

      // Assert
      Assert.AreEqual(1, results.Count);
      Assert.IsTrue(results[0]?.ErrorMessage?.Contains("must be less than 100 characters"));
    }

    // Define TestModel class used in tests
    private class TestModel
    {
      [Required]
      [StringLength(100)]
      public string Name { get; set; } = string.Empty;
    }
  }
}
