using Bosch.Nexeed.ArchivingBridge.Validation;
using Microsoft.Extensions.Logging;
using Moq;

namespace ArchivingBridge.Configuration.Test;

[TestClass]
public class ZipFileValidatorTests
{
  private readonly Mock<ILogger<ZipFileValidator>> _loggerMock;
  private readonly ZipFileValidator _zipFileValidator;

  public ZipFileValidatorTests()
  {
    _loggerMock = new Mock<ILogger<ZipFileValidator>>();
    _zipFileValidator = new ZipFileValidator(_loggerMock.Object);

  }

  [TestMethod]
  public void IsZipFile_ValidZipFile_ReturnsTrue()
  {
    // Arrange
   
    var file = new FileInfo(Path.Combine(AppContext.BaseDirectory, "Resources", "test.zip"));

    // Act
    var result = _zipFileValidator.IsZipFile(file);

    // Assert
    Assert.IsTrue(result.Result);
  }

  [TestMethod]
  public void IsZipFile_InvalidZipFile_ReturnsFalse()
  {
    // Arrange
    var file = new FileInfo(Path.Combine(AppContext.BaseDirectory, "Resources", "test"));

    // Act
    var result = _zipFileValidator.IsZipFile(file);

    // Assert
    Assert.IsFalse(result.Result);
  }

  [TestMethod]
  public async Task IsZipFile_FileInfo_FileNotFound_LogsErrorAndReturnsFalse()
  {
    // Arrange
    FileInfo fileInfo = new FileInfo("nonexistentfile.zip");

    // Act
    bool result = await _zipFileValidator.IsZipFile(fileInfo);

    // Assert
    Assert.IsFalse(result);
    _loggerMock.Verify(
        x => x.Log(
            LogLevel.Error,
            It.IsAny<EventId>(),
            It.IsAny<It.IsAnyType>(),
            It.IsAny<Exception>(),
            (Func<It.IsAnyType, Exception, string>)It.IsAny<object>()),
        Times.Once);
  }

  [TestMethod]
  public async Task IsZipFile_ByteArray_ValidZip_ReturnsTrue()
  {
    // Arrange
    byte[] validZipSignature = { 0x50, 0x4B, 0x03, 0x04 };

    // Act
    bool result = await _zipFileValidator.IsZipFile(validZipSignature);

    // Assert
    Assert.IsTrue(result);
  }

  [TestMethod]
  public async Task IsZipFile_ByteArray_InvalidZip_ReturnsFalse()
  {
    // Arrange
    byte[] invalidZipSignature = { 0x00, 0x01, 0x02, 0x03 };

    // Act
    bool result = await _zipFileValidator.IsZipFile(invalidZipSignature);

    // Assert
    Assert.IsFalse(result);
  }

}
