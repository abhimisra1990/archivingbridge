using Bosch.Foundation.Database.EfHelpers.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Config;
using Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Exceptions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ArchivingBridge.Persistence.Test
{
  [TestClass]
  public class DatabaseCreationContextTests
  {
    [TestMethod]
    public void Fill_SetsTableSpaceName()
    {
      // Arrange
      var tableSpaceName = "TestTableSpace";

      // Act
      DatabaseCreationContext.Fill(tableSpaceName);

      // Assert
      Assert.AreEqual(tableSpaceName, DatabaseCreationContext.TableSpaceName);
    }

    [TestMethod]
    [ExpectedException(typeof(TablespaceNotProvidedException))]
    public void Fill_ThrowsException_WhenTableSpaceNameIsNull()
    {
      // Arrange
      string tableSpaceName = null!;

      // Act
      DatabaseCreationContext.Fill(tableSpaceName);
    }

    [TestMethod]
    [ExpectedException(typeof(TablespaceNotProvidedException))]
    public void Fill_ThrowsException_WhenTableSpaceNameIsWhitespace()
    {
      // Arrange
      string tableSpaceName = "   ";

      // Act
      DatabaseCreationContext.Fill(tableSpaceName);
    }
  }
}
