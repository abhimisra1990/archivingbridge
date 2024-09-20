using System.Text.Json;
using Bosch.Nexeed.ArchivingBridge.Adapter.Shared.Helpers;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace ArchivingBridge.Adapter.Shared.Test
{
  [TestClass]
  public class JsonHelperTests
  {
    private JsonElement _sampleJsonElement;
    private ILogger? loggerMock;

    [TestInitialize]
    public void Setup()
    {
      string jsonString = @"
            {
                ""name"": ""John Doe"",
                ""age"": 30,
                ""birthdate"": ""1990-01-01T00:00:00"",
                ""address"": {
                    ""street"": ""123 Main St"",
                    ""city"": ""Anytown""
                },
                ""tags"": [""developer"", ""tester""]
            }";
      _sampleJsonElement = JsonDocument.Parse(jsonString).RootElement;

      loggerMock = new Mock<ILogger>().Object;
    }

    [TestMethod]
    public void GetJsonValue_ShouldReturnCorrectValue()
    {
      // Act
      var result = JsonHelper.GetJsonValue(_sampleJsonElement, "name");

      // Assert
      Assert.IsNotNull(result);
      Assert.AreEqual("John Doe", result?.GetString());
    }

    [TestMethod]
    public void GetJsonPropertiesForSingleLevel_ShouldReturnCorrectProperties()
    {
      // Act
      var result = JsonHelper.GetJsonPropertiesForSingleLevel(_sampleJsonElement);

      // Assert
      Assert.AreEqual(5, result.Count);
      Assert.IsTrue(result.ContainsKey("name"));
      Assert.IsTrue(result.ContainsKey("age"));
      Assert.IsTrue(result.ContainsKey("birthdate"));
      Assert.IsTrue(result.ContainsKey("address"));
      Assert.IsTrue(result.ContainsKey("tags"));
    }

    [TestMethod]
    public void GetRequiredStringValue_ShouldReturnCorrectString()
    {
      // Act
      var result = JsonHelper.GetRequiredStringValue(_sampleJsonElement, "name", loggerMock!);

      // Assert
      Assert.AreEqual("John Doe", result);
    }

    [TestMethod]
    public void GetRequiredDateValue_ShouldReturnCorrectDate()
    {
      // Act
      var result = JsonHelper.GetRequiredDateValue(_sampleJsonElement, "birthdate", loggerMock!);

      // Assert
      Assert.IsNotNull(result);
      Assert.AreEqual(new DateTime(1990, 1, 1), result);
    }

    [TestMethod]
    [ExpectedException(typeof(JsonException))]
    public void GetRequiredDateValue_ShouldThrowExceptionForInvalidDate()
    {
      // Arrange
      string jsonString = @"{ ""invalidDate"": ""not-a-date"" }";
      var jsonElement = JsonDocument.Parse(jsonString).RootElement;

      // Act
      JsonHelper.GetRequiredDateValue(jsonElement, "invalidDate", loggerMock!);
    }

    [TestMethod]
    public void GetOptionalStringValue_ShouldReturnCorrectString()
    {
      // Act
      var result = JsonHelper.GetOptionalStringValue(_sampleJsonElement, "name");

      // Assert
      Assert.AreEqual("John Doe", result);
    }
  }
}
