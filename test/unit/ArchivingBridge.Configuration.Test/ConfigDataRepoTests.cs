using AutoMapper;
using Bosch.Nexeed.ArchivingBridge.Persistence;
using Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;
using Microsoft.Extensions.Logging;
using Moq;

namespace ArchivingBridge.Configuration.Tests
{

  /// <summary>
  /// Configuration repository tests. 
  /// </summary>
  [TestClass]
  public class ConfigDataRepoTests
  {
    private const string ValidModuleId = "module1";
    private const string ValidConfigData = "{}";
    private const string RouteParams = "plant: FeP, product: ABS8";

    private Mock<IConfigSettingsDbContext> _dbContextMock = null!;
    private Mock<ILogger<ConfigDataRepo>> _loggerMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private ConfigDataRepo _configDataRepo = null!;

    [TestInitialize]
    public void Setup()
    {
      _dbContextMock = new Mock<IConfigSettingsDbContext>();
      _loggerMock = new Mock<ILogger<ConfigDataRepo>>();
      _mapperMock = new Mock<IMapper>();
      _configDataRepo = new ConfigDataRepo(_loggerMock.Object, _dbContextMock.Object, _mapperMock.Object);
    }

    [TestMethod]
    public async Task Read_GivenValidIdentifier_ShouldReturnModuleConfig()
    {
      // Arrange
      var identifier = Guid.NewGuid();
      var configSetting = new ConfigSetting
      {
        Identifier = identifier,
        ModuleId = ValidModuleId,
        TenantId = Guid.NewGuid(),
        ConfigData = ValidConfigData,
        ModuleConfig= RouteParams
      };
      _dbContextMock.Setup(x => x.ConfigSettings.FindAsync(identifier)).ReturnsAsync(configSetting);

      // Act
      var result = await _configDataRepo.Read(identifier);

      // Assert
      Assert.IsNotNull(result);
      Assert.AreEqual(identifier, result.Identifier);
      _dbContextMock.Verify(x => x.ConfigSettings.FindAsync(identifier), Times.Once);
    }

    [TestMethod]
    public async Task Read_GivenInvalidIdentifier_ShouldReturnNull()
    {
      // Arrange
      var identifier = Guid.NewGuid();
      _dbContextMock.Setup(x => x.ConfigSettings.FindAsync(identifier)).ReturnsAsync((ConfigSetting)null!);

      // Act
      var result = await _configDataRepo.Read(identifier);

      // Assert
      Assert.IsNull(result);
      _dbContextMock.Verify(x => x.ConfigSettings.FindAsync(identifier), Times.Once);
    }

    [TestMethod]
    public async Task Delete_GivenValidIdentifier_ShouldReturnTrue()
    {
      // Arrange
      var identifier = Guid.NewGuid();
      var configSetting = new ConfigSetting
      {
        Identifier = identifier,
        ModuleId = ValidModuleId,
        TenantId = Guid.NewGuid(),
        ConfigData = ValidConfigData
      };
      _dbContextMock.Setup(x => x.ConfigSettings.FindAsync(identifier)).ReturnsAsync(configSetting);

      // Act
      var result = await _configDataRepo.Delete(identifier);

      // Assert
      Assert.IsTrue(result);
      _dbContextMock.Verify(x => x.ConfigSettings.FindAsync(identifier), Times.Once);
    }
  }
}
