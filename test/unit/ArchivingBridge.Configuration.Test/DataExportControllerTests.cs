//using System.Security.Claims;
//using Bosch.Foundation.Abstractions;
//using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
//using Bosch.Nexeed.ArchivingBridge.Commands.Export;
//using Bosch.Nexeed.ArchivingBridge.WebApi;
//using MediatR;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Logging;
//using Moq;

//namespace ArchivingBridge.Configuration.Tests
//{
//  [TestClass]
//  public class DataExportControllerTests
//  {
//    private Mock<ILogger<DataExportController>> _loggerMock = null!;
//    private Mock<IExportManager> _exportManagerMock = null!;
//    private Mock<IMediator> _mediatorMock = null!;
//    private Mock<ITenantAccessor> _tenantAccessorMock = null!;
//    private Mock<ICorrelationIdAccessor> _correlationIdAccessorMock = null!;
//    private DataExportController _controller = null!;
//    private Mock<IAuthorizationService> _authorizationServiceMock = null!;
//    private const string _validTenantId = "7311ea8c-5d48-43fe-acf9-980eedf24b6c";

//    [TestInitialize]
//    public void Setup()
//    {
//      _loggerMock = new Mock<ILogger<DataExportController>>();
//      _exportManagerMock = new Mock<IExportManager>();
//      _mediatorMock = new Mock<IMediator>();
//      _tenantAccessorMock = new Mock<ITenantAccessor>();
//      _correlationIdAccessorMock = new Mock<ICorrelationIdAccessor>();
//      _authorizationServiceMock = new Mock<IAuthorizationService>();

//      _authorizationServiceMock
//                .Setup(x => x.AuthorizeAsync(It.IsAny<ClaimsPrincipal>(), It.IsAny<object>(), It.IsAny<IEnumerable<IAuthorizationRequirement>>()))
//                .ReturnsAsync(AuthorizationResult.Success());
//      _tenantAccessorMock.Setup(ta => ta.TenantId).Returns(_validTenantId);
//      var httpContextMock = new Mock<HttpContext>();
//      var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
//      {
//        new Claim(ClaimTypes.Name, "test user")
//      }));
//      httpContextMock.Setup(c => c.User).Returns(claimsPrincipal);
//      httpContextMock.Setup(x => x.User.Identity.IsAuthenticated).Returns(true);

//      _controller = new DataExportController(_loggerMock.Object, _exportManagerMock.Object, _mediatorMock.Object, _tenantAccessorMock.Object, _correlationIdAccessorMock.Object, _authorizationServiceMock.Object);
//      _controller.ControllerContext = new ControllerContext()
//      {
//        HttpContext = httpContextMock.Object
//      };
//    }

//    [TestMethod]
//    public async Task Process_ReturnsBadRequest_WhenModuleIdIsNull()
//    {
//      // Arrange
//      string moduleId = null;
//      var bufferItems = new List<Guid> { Guid.NewGuid() };

//      // Act
//      var result = await _controller.Process(moduleId, bufferItems);

//      // Assert
//      Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));
//    }

//    [TestMethod]
//    public async Task Process_ReturnsBadRequest_WhenBufferItemsIsNull()
//    {
//      // Arrange
//      var moduleId = "testModule";
//      List<Guid> bufferItems = null;

//      // Act
//      var result = await _controller.Process(moduleId, bufferItems);

//      // Assert
//      Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));
//    }

//    [TestMethod]
//    public async Task DeleteBundle_ReturnsOk()
//    {
//      // Arrange
//      var identifier = Guid.NewGuid();
//      _mediatorMock.Setup(m => m.Send(It.IsAny<ExportBundleDelete>(), default)).ReturnsAsync(true);

//      // Act
//      var result = await _controller.DeleteBundle(identifier);

//      // Assert
//      Assert.IsInstanceOfType(result, typeof(OkResult));
//    }

//    [TestMethod]
//    public async Task DeleteBundle_ReturnsBadRequest()
//    {
//      // Arrange
//      var identifier = Guid.NewGuid();
//      _mediatorMock.Setup(m => m.Send(It.IsAny<ExportBundleDelete>(), default)).ReturnsAsync(false);

//      // Act
//      var result = await _controller.DeleteBundle(identifier);

//      // Assert
//      Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));
//    }
//  }
//}
