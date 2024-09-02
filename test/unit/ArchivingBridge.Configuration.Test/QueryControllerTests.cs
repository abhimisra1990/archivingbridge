using Bosch.Foundation.Abstractions;
using Bosch.Nexeed.ArchivingBridge.WebApi;
using MediatR;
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

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger<QueryController>>();
      _mediatorMock = new Mock<IMediator>();
      _tenantAccessorMock = new Mock<ITenantAccessor>();
      _controller = new QueryController(_loggerMock.Object, _mediatorMock.Object, _tenantAccessorMock.Object);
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
      var result = await _controller.GetResult(moduleId, queryId, queryDef);

      // Assert
      Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
      var okResult = result.Result as OkObjectResult;
      Assert.IsNotNull(okResult);
      Assert.IsInstanceOfType(okResult.Value, typeof(QueryResponse));
    }
  }
}
