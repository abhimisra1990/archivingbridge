using Bosch.Foundation.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.WebApi;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace ArchivingBridge.WebApi.Tests
{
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

      _controller = new ConfigurationController(_loggerMock.Object, _configStoreMock.Object, _mediatorMock.Object, _tenantAccessorMock.Object, _exportManagerMock.Object);
    }

    [TestMethod]
    public async Task TestReloadConfig()
    {
      // Arrange
      Guid identifier = Guid.NewGuid();
      _configStoreMock.Setup(repo => repo.Read(identifier)).ReturnsAsync(new ModuleConfig());
      _exportManagerMock.Setup(manager => manager.Initialize(identifier)).Returns(true);

      // Act
      var result = await _controller.ReloadConfig(identifier);

      // Assert
      Assert.IsInstanceOfType(result, typeof(OkResult));
    }

    // Add similar tests for other methods in ConfigurationController

    [TestMethod]
    public async Task TestReadModuleConfig()
    {
      //arrange
      string moduleId = "test-client";
      string TenantId = "645FA83F17576245B3FC2C963F66AFA6";

      //setup
      _configStoreMock.Setup(repo=>repo.ReadModuleConfig(moduleId, TenantId)).ReturnsAsync(new List<ModuleConfig>());

      //act
      var Result= await _controller.ReadModuleConfig(moduleId);

      //assert
      Assert.IsNotNull(Result);
    }
  }
}
