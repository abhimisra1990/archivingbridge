using System.ComponentModel.DataAnnotations;
using Bosch.Nexeed.ArchivingBridge.Validation;
using Microsoft.Extensions.Logging;
using Moq;

namespace ArchivingBridge.Configuration.Test
{
  [TestClass]
  public class ConfigValidationServiceTests
  {
    private ConfigValidationService _service = null!;
    private Mock<ILogger<ConfigValidationService>> _loggerMock = null!;
    private Mock<IValidationService> _validationServiceMock = null!;

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger<ConfigValidationService>>();
      _validationServiceMock = new Mock<IValidationService>();
      _service = new ConfigValidationService(_loggerMock.Object, _validationServiceMock.Object);
    }

    [TestMethod]
    public void ValidateParameters_WithValidParameters_ReturnsEmptyErrorList()
    {
      // Arrange
      var parameters = new Dictionary<string, object>
        {
            { "ValidGuid", Guid.NewGuid() },
            { "ValidString", "TestString" }
        };

      _validationServiceMock!.Setup(v => v.ValidateGuidId(It.IsAny<string>(), It.IsAny<Guid>(), It.IsAny<List<ValidationResult>>()))
          .Returns(new List<ValidationResult>());
      _validationServiceMock.Setup(v => v.ValidateString(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<List<ValidationResult>>(), 100))
          .Returns(new List<ValidationResult>());

      // Act
      var result = _service!.ValidateParameters(parameters);

      // Assert
      Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public void ValidateParameters_WithInvalidParameters_ReturnsErrorList()
    {
      // Arrange
      var parameters = new Dictionary<string, object>
        {
            { "InvalidGuid", Guid.NewGuid() },
            { "InvalidString", "TestString" }
        };

      var validationResults = new List<ValidationResult> { new ValidationResult("Error") };

      _validationServiceMock!.Setup(v => v.ValidateGuidId(It.IsAny<string>(), It.IsAny<Guid>(), It.IsAny<List<ValidationResult>>()))
          .Returns(validationResults);
      _validationServiceMock.Setup(v => v.ValidateString(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<List<ValidationResult>>(), 100))
          .Returns(validationResults);

      // Act
      var result = _service!.ValidateParameters(parameters);

      // Assert
      Assert.IsTrue(result.Count > 0);
      Assert.AreEqual("Error", result[0]);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ValidateParameters_WhenValidationServiceThrowsException_ThrowsInvalidOperationException()
    {
      // Arrange
      var parameters = new Dictionary<string, object>
        {
            { "ExceptionKey", "SomeValue" }
        };

      _validationServiceMock!.Setup(v => v.ValidateString(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<List<ValidationResult>>(), 100))
          .Throws(new InvalidOperationException());

      // Act
      _service!.ValidateParameters(parameters);

      // Assert is handled by ExpectedException
    }

    [TestMethod]
    public void ValidateParameters_WithEmptyParameters_ReturnsEmptyErrorList()
    {
      // Arrange
      var parameters = new Dictionary<string, object>();

      // Act
      var result = _service!.ValidateParameters(parameters);

      // Assert
      Assert.AreEqual(0, result.Count);
    }
  }
}
