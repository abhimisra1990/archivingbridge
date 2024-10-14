using Bosch.Nexeed.ArchivingBridge.DataExport.Commands;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Test.Commands
{
  [TestClass]
  public class CommandHandlerBaseTests
  {
    private Mock<ILogger<CommandHandlerBase>> _loggerMock = null!;
    private Mock<IServiceScopeFactory> _serviceScopeFactoryMock = null!;

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger<CommandHandlerBase>>();
      _serviceScopeFactoryMock = new Mock<IServiceScopeFactory>();
    }

    [TestMethod]
    public void Constructor_ShouldInitialize_WhenLoggerAndServiceScopeFactoryAreProvided()
    {
      // Act
      var handler = new CommandHandlerBase(_loggerMock.Object, _serviceScopeFactoryMock.Object);

      // Assert
      Assert.IsNotNull(handler);
    }
  }
}
