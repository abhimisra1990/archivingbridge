using System.Security.Claims;
using Bosch.Foundation.Abstractions;
using Bosch.Nexeed.ArchivingBridge.WebApi;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace ArchivingBridge.Configuration.Tests
{
  [TestClass]
  public class QueryControllerTests
  {
    private Mock<ILogger<QueryController>> _loggerMock = null!;
    private Mock<IMediator> _mediatorMock = null!;
    private Mock<ITenantAccessor> _tenantAccessorMock = null!;
    private QueryController _controller = null!;
    private Mock<IAuthorizationService> _authorizationServiceMock = null!;
    private const string _validTenantId = "7311ea8c-5d48-43fe-acf9-980eedf24b6c";

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger<QueryController>>();
      _mediatorMock = new Mock<IMediator>();
      _tenantAccessorMock = new Mock<ITenantAccessor>();
      _authorizationServiceMock = new Mock<IAuthorizationService>();
      _authorizationServiceMock
                .Setup(x => x.AuthorizeAsync(It.IsAny<ClaimsPrincipal>(), It.IsAny<object>(), It.IsAny<IEnumerable<IAuthorizationRequirement>>()))
                .ReturnsAsync(AuthorizationResult.Success());
      _tenantAccessorMock.Setup(ta => ta.TenantId).Returns(_validTenantId);

      _controller = new QueryController(_loggerMock.Object, _mediatorMock.Object, _tenantAccessorMock.Object, _authorizationServiceMock.Object);

      var httpContextMock = new Mock<HttpContext>();
      var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
      {
        new Claim(ClaimTypes.Name, "test user")
      }));
      httpContextMock.Setup(c => c.User).Returns(claimsPrincipal);
      httpContextMock.Setup(x => x.User.Identity.IsAuthenticated).Returns(true);
      _controller.ControllerContext = new ControllerContext()
      {
        HttpContext = httpContextMock.Object, 
      };
    }

    [TestMethod]
    public async Task Execute_ReturnsOk()
    {
      // Arrange
      var moduleId = "testModule";
      var queryDef = new QueryDefinition
      {
        Identifier = Guid.NewGuid(),
        RunAsync = false,
        Conditions = new List<QueryCondition>()
      };

      // Act
      var result = await _controller.Execute(moduleId, queryDef);

      // Assert
      Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
      var okResult = result.Result as OkObjectResult;
      Assert.IsNotNull(okResult);
      Assert.IsInstanceOfType(okResult.Value, typeof(QueryResponse));
    }

    [TestMethod]
    public async Task GetResult_ReturnsOk()
    {
      // Arrange
      var moduleId = "testModule";
      var queryId = Guid.NewGuid();
      var queryDef = new QueryDefinition
      {
        Identifier = Guid.NewGuid(),
        RunAsync = false,
        Conditions = new List<QueryCondition>()
      };

      // Act
      var result = await _controller.GetResult(moduleId, queryId);

      // Assert
      Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
      var okResult = result.Result as OkObjectResult;
      Assert.IsNotNull(okResult);
      Assert.IsInstanceOfType(okResult.Value, typeof(QueryResponse));
    }
  }
}
