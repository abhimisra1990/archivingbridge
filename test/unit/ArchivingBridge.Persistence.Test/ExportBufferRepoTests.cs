using AutoMapper;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using Bosch.Nexeed.ArchivingBridge.Persistence;
using Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;


namespace ArchivingBridge.Messaging.Test
{
  [TestClass]
  public class ExportBufferRepoTests
  {
    private Mock<ILogger<ExportBufferRepo>> _loggerMock;
    private Mock<IExportBufferDbContext> _dbContextMock;
    private Mock<IMapper> _mapperMock;
    private ExportBufferRepo _exportBufferRepo;

    [TestInitialize]
    public void Setup()
    {
      _loggerMock = new Mock<ILogger<ExportBufferRepo>>();
      _dbContextMock = new Mock<IExportBufferDbContext>();
      _mapperMock = new Mock<IMapper>();
      _exportBufferRepo = new ExportBufferRepo(_loggerMock.Object, _dbContextMock.Object, _mapperMock.Object);
    }

    [TestMethod]
    public async Task UpdateState_ShouldReturnTrue_WhenRecordExists()
    {
      // Arrange
      var recordId = Guid.NewGuid();
      var exportBufferItem = new ExportBufferItem { Identifier = recordId };

      _dbContextMock.Setup(db => db.ExportBuffer.FindAsync(recordId))
                    .ReturnsAsync(exportBufferItem);
      _dbContextMock.Setup(db => db.SaveChangesAsync(default))
                    .ReturnsAsync(1);

      // Act
      var result = await _exportBufferRepo.UpdateState(recordId, ExportState.Committed, "message");

      // Assert
      Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task UpdateState_ShouldReturnFalse_WhenRecordDoesNotExist()
    {
      // Arrange
      var recordId = Guid.NewGuid();

      _dbContextMock.Setup(db => db.ExportBuffer.FindAsync(recordId))
                    .ReturnsAsync((ExportBufferItem)null);

      // Act
      var result = await _exportBufferRepo.UpdateState(recordId, ExportState.Committed, "message");

      // Assert
      Assert.IsFalse(result);
    }

    [TestMethod]
    public async Task UpdateBundle_ShouldReturnTrue_WhenBundleExists()
    {
      // Arrange
      var identifier = Guid.NewGuid();
      var exportBundle = new ExportBundle { Identifier = identifier };

      _dbContextMock.Setup(db => db.ExportBundles.FindAsync(identifier))
                    .ReturnsAsync(exportBundle);
      _dbContextMock.Setup(db => db.SaveChangesAsync(default))
                    .ReturnsAsync(1);

      // Act
      var result = await _exportBufferRepo.UpdateBundle(identifier, ExportBundleState.Committed);

      // Assert
      Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task UpdateBundle_ShouldReturnFalse_WhenBundleDoesNotExist()
    {
      // Arrange
      var identifier = Guid.NewGuid();

      _dbContextMock.Setup(db => db.ExportBundles.FindAsync(identifier))
                    .ReturnsAsync((ExportBundle)null);

      // Act
      var result = await _exportBufferRepo.UpdateBundle(identifier, ExportBundleState.Committed);

      // Assert
      Assert.IsFalse(result);
    }

    [TestMethod]
    public async Task DeleteBundle_ShouldReturnFalse_WhenBundleDoesNotExist()
    {
      // Arrange
      var identifier = Guid.NewGuid();

      _dbContextMock.Setup(db => db.ExportBundles.FindAsync(identifier))
                    .ReturnsAsync((ExportBundle)null);

      // Act
      var result = await _exportBufferRepo.DeleteBundle(identifier);

      // Assert
      Assert.IsFalse(result);
    }

    [TestMethod]
    public async Task DeleteBufferItem_ShouldReturnTrue_WhenItemExists()
    {
      // Arrange
      var identifier = Guid.NewGuid();
      var exportBufferItem = new ExportBufferItem { Identifier = identifier };

      _dbContextMock.Setup(db => db.ExportBuffer.FindAsync(identifier))
                    .ReturnsAsync(exportBufferItem);
      _dbContextMock.Setup(db => db.SaveChangesAsync(default))
                    .ReturnsAsync(1);

      // Act
      var result = await _exportBufferRepo.DeleteBufferItem(identifier);

      // Assert
      Assert.IsTrue(result);
    }
  }
}
