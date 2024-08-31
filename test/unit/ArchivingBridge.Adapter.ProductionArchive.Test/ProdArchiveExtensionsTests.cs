using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive;
using Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive.Extensions;
using Bosch.Nexeed.ArchivingBridge.Shared;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace ArchivingBridge.Adapter.ProductionArchive.Test;

[TestClass]
public class ProdArchiveExtensionsTests
{
  [TestMethod]
  public void AddProductionArchiveAdapter_ShouldRegister_ProductionArchiveAdapter_AsTransient()
  {
    // Arrange
    var services = new ServiceCollection();

    // Register a mock ILoggerFactory to satisfy the dependency
    services.AddSingleton<ILoggerFactory>(Mock.Of<ILoggerFactory>());

    // Register a mock ILogger<ProductionArchiveAdapter> to satisfy the dependency
    services.AddSingleton(Mock.Of<ILogger<ProductionArchiveAdapter>>());

    // Register a mock IMediator to satisfy the dependency
    services.AddSingleton(Mock.Of<IMediator>());

    // Register a mock IDatasourceConfig to satisfy the dependency
    services.AddSingleton(Mock.Of<IDatasourceConfig>());

    services.AddSingleton(Mock.Of<IDelayProvider>());

    // Act
    services.AddProductionArchiveAdapter();

    // Assert
    var serviceProvider = services.BuildServiceProvider();
    var service = serviceProvider.GetService<ProductionArchiveAdapter>();

    Assert.IsNotNull(service, "ProductionArchiveAdapter should be registered in the service collection.");

    var service1 = serviceProvider.GetService<ProductionArchiveAdapter>();
    var service2 = serviceProvider.GetService<ProductionArchiveAdapter>();

    Assert.AreNotSame(service1, service2, "ProductionArchiveAdapter should be registered as a transient service.");
  }

}

