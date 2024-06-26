using System.Net;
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
    private const string TENENTID = "645FA83F17576245B3FC2C963F66A6";
    private const string MODULEID = "test-client";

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

    
    [TestMethod]
    public async Task TestReadModuleConfigSuccess()
    {
      // Arrange

      var request = string.Format("api/v1/{0}/config/module-config/{1}",TENENTID, MODULEID);
      

      //Act
      var result = await HttpClient.GetAsync(request);

      string responseStatus = result.StatusCode.ToString();
      //Assert
      Assert.AreEqual(HttpStatusCode.OK.ToString(), responseStatus);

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
