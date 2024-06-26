using Bosch.Foundation.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.WebApi;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace ArchivingBridge.WebApi.Tests
{
  /// <summary>
  /// Tests for ConfigurationController.
  /// </summary>
  [TestClass]
  public class ConfigurationControllerTests
  {
    private Mock<ILogger<ConfigurationController>> _loggerMock;
    private Mock<IConfigDataRepo> _configStoreMock;
    private Mock<IMediator> _mediatorMock;
    private Mock<ITenantAccessor> _tenantAccessorMock;
    private Mock<IExportManager> _exportManagerMock;
    private ConfigurationController _controller;

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger<ConfigurationController>>();
      _configStoreMock = new Mock<IConfigDataRepo>();
      _mediatorMock = new Mock<IMediator>();
      _tenantAccessorMock = new Mock<ITenantAccessor>();
      _exportManagerMock = new Mock<IExportManager>();

      _tenantAccessorMock.Setup(ta => ta.TenantId).Returns("7311ea8c-5d48-43fe-acf9-980eedf24b6c");
      _controller = new ConfigurationController(_loggerMock.Object, _configStoreMock.Object, _mediatorMock.Object, _tenantAccessorMock.Object, _exportManagerMock.Object);
    }
    /// <summary>
    /// Tests AB configuration.
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public async Task ReadModuleConfig_ReturnsOk_WhenModuleConfigExists()
    {
      //Arrange
      string moduleId = "test-client";
      string tenantId = "7311ea8c-5d48-43fe-acf9-980eedf24b6c";
      _configStoreMock.Setup(repo => repo.ReadModuleConfig(It.IsAny<string>(), tenantId)).ReturnsAsync(new List<ModuleConfig>() { new ModuleConfig() });
      //Act
      var result = await _controller.ReadModuleConfig(moduleId);
      //Assert
      Assert.IsInstanceOfType(result, typeof(OkObjectResult));
    }

    /// <summary>
    /// Tests for moduleId validation. 
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public async Task ReadModuleConfig_ReturnsBadRequest_WhenModuleIdIsEmpty()
    {
      ///Act
      var result = await _controller.ReadModuleConfig(string.Empty);
      ///Assert
      Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));
    }

    /// <summary>
    /// Test for tenant validation
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public async Task ReadModuleConfig_ReturnsBadRequest_WhenTenantIdIsInvalid()
    {
      ///Arrange
      _tenantAccessorMock.Setup(ta => ta.TenantId).Returns("mockTenantId");
      var configController = new ConfigurationController(_loggerMock.Object,
        _configStoreMock.Object, _mediatorMock.Object, _tenantAccessorMock.Object, _exportManagerMock.Object);

      ///Act
      var result = await configController.ReadModuleConfig("validModuleId");
      ///Assert
      Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));
    }

    /// <summary>
    /// ReadModule
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public async Task ReadModuleConfig_ReturnsNotFound_WhenModuleConfigDoesNotExist()
    {
      _configStoreMock.Setup(repo => repo.ReadModuleConfig(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(new List<ModuleConfig>());
      var result = await _controller.ReadModuleConfig("validModuleId");
      Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));
    }
    /// <summary>
    /// UnitTests for exception
    /// </summary>
    /// <returns></returns>
    [TestMethod]
    public async Task ReadModuleConfig_ReturnsInternalServerError_WhenExceptionIsThrown()
    {
      _configStoreMock.Setup(x => x.ReadModuleConfig(It.IsAny<string>(), It.IsAny<string>()))
          .ThrowsAsync(new Exception());

      var result = await _controller.ReadModuleConfig("validModuleId");
      Assert.IsInstanceOfType(result, typeof(ObjectResult));
      Assert.AreEqual(StatusCodes.Status500InternalServerError, ((ObjectResult)result).StatusCode);
    }
  }
}
