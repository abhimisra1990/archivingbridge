using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using AutoMapper;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Tests
{
  [TestClass]
  public class ConfigDataRepoTests
  {
    private Mock<IConfigSettingsDbContext> _dbContextMock;
    private Mock<ILogger<ConfigDataRepo>> _loggerMock;
    private Mock<IMapper> _mapperMock;
    private ConfigDataRepo _configDataRepo;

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
        ModuleId = "module1",
        TenantId = Guid.NewGuid(),
        ConfigData = "{}"
      };
      _dbContextMock.Setup(x => x.ConfigSettings.FindAsync(identifier)).ReturnsAsync(configSetting);

      // Act
      var result = await _configDataRepo.Read(identifier);

      // Assert
      Assert.IsNotNull(result);
      Assert.AreEqual(identifier, result.Identifier);
    }

    [TestMethod]
    public async Task Read_GivenInvalidIdentifier_ShouldReturnNull()
    {
      // Arrange
      var identifier = Guid.NewGuid();
      _dbContextMock.Setup(x => x.ConfigSettings.FindAsync(identifier)).ReturnsAsync((ConfigSetting)null);

      // Act
      var result = await _configDataRepo.Read(identifier);

      // Assert
      Assert.IsNull(result);
    }

    [TestMethod]
    public async Task Create_GivenValidModuleConfig_ShouldReturnNewIdentifier()
    {
      // Arrange
      var moduleConfig = new ModuleConfig
      {
        ModuleId = "module1",
        AdapterType = "adapter1",
        Settings = new Dictionary<string, JsonDocument>()
      };
      var tenantId = Guid.NewGuid().ToString();

      _dbContextMock.Setup(x => x.ConfigSettings.AddAsync(It.IsAny<ConfigSetting>(), It.IsAny<CancellationToken>()));
                   

      // Act
      var result = await _configDataRepo.Create(moduleConfig, tenantId);

      // Assert
      Assert.AreNotEqual(Guid.Empty, result);
    }

    [TestMethod]
    public async Task Update_GivenValidModuleConfig_ShouldReturnTrue()
    {
      // Arrange
      var identifier = Guid.NewGuid();
      var moduleConfig = new ModuleConfig
      {
        Identifier = identifier,
        ModuleId = "module1",
        AdapterType = "adapter1",
        Settings = new Dictionary<string, JsonDocument>()
      };
      var tenantId = Guid.NewGuid().ToString();
      var configSetting = new ConfigSetting
      {
        Identifier = identifier,
        ModuleId = "module1",
        TenantId = Guid.Parse(tenantId),
        ConfigData = "{}"
      };

      _dbContextMock.Setup(x => x.ConfigSettings.FirstOrDefault(It.IsAny<Func<ConfigSetting, bool>>()))
                    .Returns(configSetting);

      // Act
      var result = await _configDataRepo.Update(moduleConfig, tenantId);

      // Assert
      Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task Delete_GivenValidIdentifier_ShouldReturnTrue()
    {
      // Arrange
      var identifier = Guid.NewGuid();
      var configSetting = new ConfigSetting
      {
        Identifier = identifier,
        ModuleId = "module1",
        TenantId = Guid.NewGuid(),
        ConfigData = "{}"
      };
      _dbContextMock.Setup(x => x.ConfigSettings.FindAsync(identifier)).ReturnsAsync(configSetting);

      // Act
      var result = await _configDataRepo.Delete(identifier);

      // Assert
      Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task ReadModuleConfig_shouldReturnValidConfig()
    {
      //arrange
      string moduleId = "test-client";
      string tenantId = Guid.NewGuid().ToString();
      var configSetting = new ConfigSetting();

      //setup
      _dbContextMock.Setup(x=>x.ConfigSettings.Where());

      //Act
      var result = await _configDataRepo.ReadModuleConfig(moduleId, tenantId);

      //Assert
      Assert.IsNotNull(result);
    }
  }
}
