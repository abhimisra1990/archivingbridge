using System.Security.Claims;
using Bosch.Foundation.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.Validation;
using Bosch.Nexeed.ArchivingBridge.Validation.ModuleConfigValidations;
using Bosch.Nexeed.ArchivingBridge.WebApi;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace ArchivingBridge.Configuration.Tests;

/// <summary>
/// Tests for ConfigurationController.
/// </summary>
[TestClass]
public class ConfigurationControllerTests
{
  private const string ValidModuleId = "validModuleId";
  private const string InValidModuleId = "InvalidModuleID_7311ea8c-5d48-43fe-acf9-980eedf24b6c7311ea8c-5d48-43fe-acf9-980eedf24b6c7311ea8c-5d48-43fe-acf9-980eedf24b6c7311ea8c-5d48-43fe-acf9-980eedf24b6c7311ea8c-5d48-43fe-acf9-980eedf24b6c";
  private const string ValidTenantId = "7311ea8c-5d48-43fe-acf9-980eedf24b6c";

  private Mock<ILogger<ConfigurationController>> _loggerMock = null!;
  private Mock<IConfigDataRepo> _configStoreMock = null!;
  private Mock<IMediator> _mediatorMock = null!;
  private Mock<ITenantAccessor> _tenantAccessorMock = null!;
  private Mock<IExportManager> _exportManagerMock = null!;
  private Mock<IConfigValidator> _validationMock = null!;
  private ConfigurationController _controller = null!;
  private Mock<ILogger<ConfigValidationService>> _configLoggerMock = null!;
  private Mock<IAuthorizationService> _authorizationService = null!;
  /// <summary>
  /// /Initialize the test class
  /// </summary>

  [TestInitialize]
  public void TestInitialize()
  {
    _loggerMock = new Mock<ILogger<ConfigurationController>>();
    _configStoreMock = new Mock<IConfigDataRepo>();
    _mediatorMock = new Mock<IMediator>();
    _tenantAccessorMock = new Mock<ITenantAccessor>();
    _exportManagerMock = new Mock<IExportManager>();
    _validationMock = new Mock<IConfigValidator>();
    _configLoggerMock = new Mock<ILogger<ConfigValidationService>>();
    _authorizationService = new Mock<IAuthorizationService>();
    // Mock the protected IsAuthorized method to return true
    _authorizationService
                 .Setup(auth => auth.AuthorizeAsync(It.IsAny<ClaimsPrincipal>(), It.IsAny<object>(), It.IsAny<IEnumerable<IAuthorizationRequirement>>()))
                 .ReturnsAsync(AuthorizationResult.Success()); // Authorization     
    _tenantAccessorMock.Setup(ta => ta.TenantId).Returns(ValidTenantId);
    _validationMock.Setup(ta => ta.ValidateParameters(It.IsAny<Dictionary<string, object>>())).Returns(new List<string>());
    _controller = new ConfigurationController(_loggerMock.Object, _configStoreMock.Object, _mediatorMock.Object, _tenantAccessorMock.Object, _exportManagerMock.Object, _validationMock.Object, _authorizationService.Object);
    var httpContextMock = new Mock<HttpContext>();
    var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
    {
        new Claim(ClaimTypes.Name, "test user")
    }));
    httpContextMock.Setup(c => c.User).Returns(claimsPrincipal);
    httpContextMock.Setup(x => x.User.Identity.IsAuthenticated).Returns(true);
    _controller.ControllerContext = new ControllerContext()
    {
      HttpContext = httpContextMock.Object
    };
  }
  /// <summary>
  /// ModuleId (Null or Empty) Validation unit test method
  /// </summary>
  /// <returns></returns>
  [TestMethod]
  public async Task GetConfigurationData_ReturnsBadRequest_WhenModuleIdIsNullOrWhitespace()
  {
    //Arrange
    var validationErrors = new List<string?> { "Invalid identifier" };
    _validationMock
       .Setup(v => v.ValidateParameters(It.IsAny<Dictionary<string, object>>()))
       .Returns(validationErrors);
    var moduleId = " ";

    // Act
    var result = await _controller.GetConfigurationData(moduleId);
    // Assert
    var badRequestResult = result as BadRequestObjectResult;
    Assert.IsNotNull(badRequestResult);
  }

  /// <summary>
  /// This is to check the Unauthenticated Access for a given privilege on a resource.
  /// </summary>
  /// <returns></returns>
  [TestMethod]
  public async Task GetConfigurationData_ReturnsForbid()
  {
    //Arrange
    var httpContextWrong = new Mock<HttpContext>();
    _controller.ControllerContext = new ControllerContext()
    {
      HttpContext = httpContextWrong.Object
    };

    var moduleId = " ";

    // Act
    var result = await _controller.GetConfigurationData(moduleId);
    // Assert
    var forbidResult = result as ForbidResult;
    Assert.IsNotNull(forbidResult);
  }

  /// <summary>
  /// Validate moduleId length unit test method
  /// </summary>
  /// <returns></returns>
  [TestMethod]
  public async Task GetConfigurationData_ReturnsBadRequest_WhenModuleIdIsTooLong()
  {
    //Arrange
    var validationErrors = new List<string?> { "Invalid identifier" };
    _validationMock
       .Setup(v => v.ValidateParameters(It.IsAny<Dictionary<string, object>>()))
       .Returns(validationErrors);

    // Act
    var result = await _controller.GetConfigurationData(InValidModuleId);
    // Assert
    var badRequestResult = result as BadRequestObjectResult;
    Assert.IsNotNull(badRequestResult);
  }

  /// <summary>
  /// validate configuration module unit test method with out data
  /// </summary>
  /// <returns></returns>
  [TestMethod]
  public async Task GetConfigurationData_ReturnsNotFound_WhenNoConfigFound()
  {
    _configStoreMock.Setup(repo => repo.GetConfigurationData(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(new List<ModuleConfig>());
    // Act
    var result = await _controller.GetConfigurationData(ValidModuleId);
    // Assert
    Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));
  }

  /// <summary>
  /// validate configuration module unit test method with data
  /// </summary>
  /// <returns></returns>
  [TestMethod]
  public async Task GetConfigurationData_ReturnsOk_WhenConfigFound()
  {
    _configStoreMock.Setup(repo => repo.GetConfigurationData(It.IsAny<string>(), ValidTenantId)).ReturnsAsync(new List<ModuleConfig>() { new ModuleConfig() });
    // Act
    var result = await _controller.GetConfigurationData(ValidModuleId);
    // Assert
    Assert.IsInstanceOfType(result, typeof(OkObjectResult));
  }
  /// <summary>
  /// validate configuration module unit test  for internal error
  /// </summary>
  /// <returns></returns>

  [TestMethod]
  public async Task GetConfigurationData_ReturnsInternalServerError_OnException()
  {
    _configStoreMock.Setup(x => x.GetConfigurationData(It.IsAny<string>(), It.IsAny<string>())).ThrowsAsync(new Exception());
    // Act
    var result = await _controller.GetConfigurationData(ValidModuleId);
    // Assert
    Assert.IsInstanceOfType(result, typeof(ObjectResult));
    Assert.AreEqual(StatusCodes.Status500InternalServerError, ((ObjectResult)result).StatusCode);
  }
}
