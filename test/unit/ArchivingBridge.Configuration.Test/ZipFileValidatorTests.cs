using System.Net;
using Bosch.Nexeed.ArchivingBridge.Validation;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;

namespace ArchivingBridge.Configuration.Test;

[TestClass]
public class ZipFileValidatorTests
{
  private readonly Mock<HttpClient> _httpClientMock;
  private readonly Mock<ILogger<ZipFileValidator>> _loggerMock;
  private readonly ZipFileValidator zipFileValidator;

  public ZipFileValidatorTests()
  {
    _httpClientMock = new Mock<HttpClient>();
    _loggerMock = new Mock<ILogger<ZipFileValidator>>();

    zipFileValidator = new ZipFileValidator(_httpClientMock.Object, _loggerMock.Object);

  }

  [TestMethod]
  public void IsZipFile_ValidZipFile_ReturnsTrue()
  {
    // Arrange
    var file = new FileInfo("./Resources/test.zip");

    // Act
    var result = zipFileValidator.IsZipFile(file);

    // Assert
    Assert.IsTrue(result.Result);
  }

  [TestMethod]
  public void IsZipFile_InvalidZipFile_ReturnsFalse()
  {
    // Arrange
    var file = new FileInfo("./Resources/test");

    // Act
    var result = zipFileValidator.IsZipFile(file);

    // Assert
    Assert.IsFalse(result.Result);
  }

  [TestMethod]
  public async Task IsZipFile_ValidZip_ReturnsTrue()
  {
    // Arrange
    var responseContent = new byte[] { 0x50, 0x4B, 0x03, 0x04, 0x14, 0x00 }; // Valid ZIP file signature
    var response = new HttpResponseMessage(HttpStatusCode.OK)
    {
      Content = new ByteArrayContent(responseContent)
    };

    var handler = new Mock<HttpMessageHandler>(MockBehavior.Strict);
    handler.Protected()
           .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
           .ReturnsAsync(response);

    var httpClient = new HttpClient(handler.Object)
    {
      BaseAddress = new Uri("http://example.com/"),
    };

    var validator = new ZipFileValidator(httpClient,_loggerMock.Object);

    // Act
    bool result = await validator.IsZipFile("http://example.com/zipfile.zip");

    // Assert
    Assert.IsTrue(result);
  }

  [TestMethod]
  public async Task IsZipFile_InvalidZip_ReturnsFalse()
  {
    // Arrange
    var responseContent = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }; // Invalid ZIP file signature
    var response = new HttpResponseMessage(HttpStatusCode.OK)
    {
      Content = new ByteArrayContent(responseContent)
    };

    var handler = new Mock<HttpMessageHandler>(MockBehavior.Strict);
    handler.Protected()
           .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
           .ReturnsAsync(response);

       
    // Act
    bool result = await zipFileValidator.IsZipFile("http://example.com/invalidzipfile.zip");

    // Assert
    Assert.IsFalse(result);
  }
}
