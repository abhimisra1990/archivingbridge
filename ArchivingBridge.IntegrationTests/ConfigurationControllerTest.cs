using ArchivingBridge.IntegrationTests;
using Bosch.Foundation.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.WebApi;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace Bosch.Nexeed.ArchivingBridge.Tests.Integration
{
  [TestClass]
  public class ConfigurationControllerIntegrationTests : IntegrationTestBase
  {
    private Mock<IConfigDataRepo> _mockConfigDataRepo;
    private Mock<IExportManager> _mockExportManager;
    private Mock<IMediator> _mockMediator;
    private Mock<ILogger<ConfigurationController>> _mockLogger;
    private Mock<ITenantAccessor> _mockTenantAccessor;
    private ConfigurationController _controller;

    [TestInitialize]
    public void TestInitialize()
    {
      _mockConfigDataRepo = new Mock<IConfigDataRepo>();
      _mockExportManager = new Mock<IExportManager>();
      _mockMediator = new Mock<IMediator>();
      _mockLogger = new Mock<ILogger<ConfigurationController>>();
      _mockTenantAccessor = new Mock<ITenantAccessor>();

      _controller = new ConfigurationController(
          _mockLogger.Object,
          _mockConfigDataRepo.Object,
          _mockMediator.Object,
          _mockTenantAccessor.Object,
          _mockExportManager.Object
      );
    }
    public ConfigurationControllerIntegrationTests()
    {
      LoadConfiguration();
      //CleanUpIntegrationDatabase();
    }

    /*
    [TestMethod]
    public async Task ReloadConfig_ValidIdentifier_ReturnsOk()
    {
      // Arrange
      var validIdentifier = Guid.NewGuid();
      var configData = new ModuleConfig { Identifier = validIdentifier };

      _mockConfigDataRepo.Setup(repo => repo.Read(validIdentifier)).ReturnsAsync(configData);
      _mockExportManager.Setup(manager => manager.Initialize(validIdentifier)).Returns(true);

      // Act
      var result = await _controller.ReloadConfig(validIdentifier);

      // Assert
      Assert.IsInstanceOfType(result, typeof(OkResult));
    }

    [TestMethod]
    public async Task ReloadConfig_InvalidIdentifier_ReturnsNotFound()
    {
      // Arrange
      var invalidIdentifier = Guid.NewGuid();

      _mockConfigDataRepo.Setup(repo => repo.Read(invalidIdentifier)).ReturnsAsync((ModuleConfig)null);

      // Act
      var result = await _controller.ReloadConfig(invalidIdentifier);

      // Assert
      Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));
    }

    

    [TestMethod]
    public async Task Delete_ValidIdentifier_ReturnsOk()
    {
      // Arrange
      var validIdentifier = Guid.NewGuid();

      _mockConfigDataRepo.Setup(repo => repo.Delete(validIdentifier)).ReturnsAsync(true);

      // Act
      var result = await _controller.Delete(validIdentifier);

      // Assert
      Assert.IsInstanceOfType(result, typeof(OkObjectResult));
    }

    [TestMethod]
    public async Task Delete_InvalidIdentifier_ReturnsNotFound()
    {
      // Arrange
      var invalidIdentifier = Guid.NewGuid();

      _mockConfigDataRepo.Setup(repo => repo.Delete(invalidIdentifier)).ReturnsAsync(false);

      // Act
      var result = await _controller.Delete(invalidIdentifier);

      // Assert
      Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));
    }
    */
    [TestMethod]
    public async Task TestReadModuleConfigSuccess()
    {
      // Arrange
      string moduleId = "test-client";
      string TenantId = "645FA83F17576245B3FC2C963F66AFA6";

      _mockConfigDataRepo.Setup(repo => repo.ReadModuleConfig(moduleId, TenantId)).ReturnsAsync(new List<ModuleConfig?>());


      //Act
      var Result = await _controller.ReadModuleConfig(moduleId);
     

      //Assert
      Assert.IsNotNull(Result);
      
    }

    [TestMethod]
    public async Task TestReadModuleConfigNotFound()
    {
      // Arrange
      string moduleId = "test-client";
      string TenantId = "645FA83F17576245B3FC2C963F66A6";

      _mockConfigDataRepo.Setup(repo => repo.ReadModuleConfig(moduleId, TenantId)).ReturnsAsync(new List<ModuleConfig?>());
     
     // Act
      var Result = await _controller.ReadModuleConfig(moduleId);
      

      //Assert
      Assert.IsInstanceOfType(Result, typeof(NotFoundObjectResult));
      
    }

  }
}
