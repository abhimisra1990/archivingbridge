using Bosch.Nexeed.ArchivingBridge.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem;
using Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem.Extensions;
using Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem.Shared.Configuration;
using Bosch.Nexeed.ArchivingBridge.Shared;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace ArchivingBridge.Adapter.FileSystem.Test
{
  [TestClass]
  public class FileSystemExtensionsTest
  {
    private static readonly FileSystemConfig _fileSystemConfigCorrect = new()
    {
      ArchiveRootPath = "/mnt/nas1",
      TempDataPath = "/mnt/temp_data",
      ExportWorkers = 1,
      Name = "filesystem",
      PathPattern = "{year(progress_date)}/{month(progress_date)}/{day(progress_date)}/{hour(progress_date)}",
      UniqueIdentifierPropertyName = "uniquepart_id",
      UniqueDatePropertyName = "progress_date"
    };

    [ClassInitialize]
    public static void ClassInitialize(TestContext context)
    { }

    [TestMethod]
    public void AddFileSystemAdapter_ShouldRegister_FileSystemAdapter_AsTransient()
    {
      // Arrange
      var services = new ServiceCollection();

      // Register a mock ILoggerFactory to satisfy the dependency
      services.AddSingleton<ILoggerFactory>(Mock.Of<ILoggerFactory>());

      // Register a mock ILogger<FileSystemAdapter> to satisfy the dependency
      services.AddSingleton(Mock.Of<ILogger<FileSystemAdapter>>());

      // Register a mock IMediator to satisfy the dependency
      services.AddSingleton(Mock.Of<IMediator>());

      // Register a mock IDatasourceConfig to satisfy the dependency
      services.AddSingleton(Mock.Of<IDatasourceConfig>());

      services.AddSingleton(Mock.Of<IDelayProvider>());

      // Act
      services.AddFileSystemAdapter();

      // Assert
      var serviceProvider = services.BuildServiceProvider();
      var service = serviceProvider.GetService<FileSystemAdapter>();

      Assert.IsNotNull(service, "FileSystemAdapter should be registered in the service collection.");

      var service1 = serviceProvider.GetService<FileSystemAdapter>();
      var service2 = serviceProvider.GetService<FileSystemAdapter>();

      Assert.AreNotSame(service1, service2, "FileSystemAdapter should be registered as a transient service.");
    }

    [TestMethod]
    public void GetJsonAttributeNamePositiveTest1()
    {
      // Arrange
      var fileSystemConfig = _fileSystemConfigCorrect;

      // Act
      var jsonAttributeName = fileSystemConfig.GetType().GetJsonAttributeName(nameof(fileSystemConfig.UniqueIdentifierPropertyName));

      // Assert
      Assert.AreEqual(jsonAttributeName, "uniqueIdentifierPropertyName");
    }

    [TestMethod]
    public void GetJsonAttributeNamePositiveTest2()
    {
      // Arrange
      var fileSystemConfig = _fileSystemConfigCorrect;

      // Act
      var jsonAttributeName = fileSystemConfig.GetType().GetJsonAttributeName(nameof(fileSystemConfig.PathPattern));

      // Assert
      Assert.AreEqual(jsonAttributeName, "pathPattern");
    }

    [TestMethod]
    public void GetJsonAttributeNameNegativeTest1()
    {
      // Arrange
      var fileSystemConfig = _fileSystemConfigCorrect;

      // Act
      var jsonAttributeName = fileSystemConfig.GetType().GetJsonAttributeName("NonExistent");

      // Assert
      Assert.AreEqual(jsonAttributeName, null);
    }
  }
}
