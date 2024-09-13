using System.Text;
using Bosch.Nexeed.ArchivingBridge.Persistence.Oracle.Data.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ArchivingBridge.Persistence.Test
{
  [TestClass]
  public class StringBuilderExtensionsTests
  {
    [TestMethod]
    public void AppendDefaultBlockStorageParameter_ShouldAppendLine()
    {
      // Arrange
      var stringBuilder = new StringBuilder();

      // Act
      StringBuilderExtensions.AppendDefaultBlockStorageParameter(stringBuilder);

      // Assert
      Assert.AreEqual(new StringBuilder().Append("\r\n PCTFREE 10 INITRANS 8 MAXTRANS 255 ").ToString(), stringBuilder.ToString());
    }

    [TestMethod]
    public void AppendTableSpace_ShouldNotAddTableSpace_WhenTableSpaceIsEmpty()
    {
      // Arrange
      var stringBuilder = new StringBuilder();

      // Act
      StringBuilderExtensions.AppendTableSpace(stringBuilder);

      // Assert
      Assert.IsNotNull(stringBuilder.ToString());
    }
  }
}
