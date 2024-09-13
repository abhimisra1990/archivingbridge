using System.Net;
using Bosch.Foundation.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Configuration;
using Bosch.Nexeed.ArchivingBridge.Model;
using Bosch.Nexeed.ArchivingBridge.Validation;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Test
{
  [TestClass]
  public class ArchivingSourceServiceClientTests
  {
    private Mock<ILogger<ArchivingSourceServiceClient>> _loggerMock = null!;
    private Mock<IHttpClientFactory> _httpClientFactoryMock = null!;
    private Mock<ITenantAccessor> _tenantAccessorMock = null!;
    private Mock<ICorrelationIdAccessor> _correlationIdAccessorMock = null!;
    private ArchivingSourceServiceClient _client = null!;
    private Mock<IZipFileValidator> _zipValidatorMock = null!;

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger<ArchivingSourceServiceClient>>();
      _httpClientFactoryMock = new Mock<IHttpClientFactory>();
      _tenantAccessorMock = new Mock<ITenantAccessor>();
      _correlationIdAccessorMock = new Mock<ICorrelationIdAccessor>();
      _zipValidatorMock = new Mock<IZipFileValidator>();
      _client = new ArchivingSourceServiceClient(
          _loggerMock.Object,
          _httpClientFactoryMock.Object,
          _tenantAccessorMock.Object,
          _zipValidatorMock.Object,
          _correlationIdAccessorMock.Object
      );
    }

    [TestMethod]
    public async Task GetData_ReturnsError_WhenDownloadFails()
    {
      // Arrange
      var id = "testId";
      var tenantId = "testTenant";
      var smc = new SourceModuleConfig { ClientName = "testClient", Url = "http://example.com/{tenantId}/{id}" };

      var httpClientMock = new Mock<HttpClient>();
      var httpMessageHandlerMock = new Mock<HttpMessageHandler>();
      httpMessageHandlerMock.Protected()
          .Setup<Task<HttpResponseMessage>>(
              "SendAsync",
              ItExpr.IsAny<HttpRequestMessage>(),
              ItExpr.IsAny<CancellationToken>()
          )
          .ReturnsAsync(new HttpResponseMessage
          {
            StatusCode = HttpStatusCode.NotFound,
            ReasonPhrase = "Not Found"
          });

      var httpClient = new HttpClient(httpMessageHandlerMock.Object);
      _httpClientFactoryMock.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(httpClient);

      // Act
      var result = await _client.GetData(id, smc, tenantId);

      // Assert
      Assert.IsNotNull(result);
      Assert.AreEqual(ResponseCodes.ArchivingExportRequest.DownloadFailed, result.ErrorCode);
      Assert.AreEqual("Failed to download archiving resource. HttpCode: NotFound - Message: Not Found", result.Message);
    }

    [TestMethod]
    public async Task GetData_ReturnsError_WhenExceptionThrown()
    {
      // Arrange
      var id = "testId";
      var tenantId = "testTenant";
      var smc = new SourceModuleConfig { ClientName = "testClient", Url = "http://example.com/{tenantId}/{id}" };

      _httpClientFactoryMock.Setup(f => f.CreateClient(It.IsAny<string>())).Throws(new Exception("Test exception"));

      // Act
      var result = await _client.GetData(id, smc, tenantId);

      // Assert
      Assert.IsNotNull(result);
      Assert.AreEqual(ResponseCodes.ArchivingExportRequest.DownloadFailed, result.ErrorCode);
      Assert.AreEqual($"An internal error occurred while downloading archive content data for ID [ {id} ]", result.Message);
    }
  }
}
