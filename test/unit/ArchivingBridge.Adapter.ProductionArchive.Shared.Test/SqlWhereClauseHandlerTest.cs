using ArchivingBridge.Adapter.ProductionArchive.Shared.QueryInterface;
using ArchivingBridge.Adapter.Shared.Model.QueryInterface;
using Microsoft.Extensions.Logging;
using Moq;

namespace ArchivingBridge.Adapter.ProductionArchive.Shared.Test
{
  [TestClass]
  public class SqlWhereClauseHandlerTest
  {

    [ClassInitialize]
    public static void ClassInitialize(TestContext context)
    { }

    [TestMethod]
    public void AssembleWhereClausePositiveTest1()
    {
      // Arrange
      var conditionList = new List<Condition>
      {
        new Condition { Id = "0", Combinator = "OR", CReference = "1", Conditions = new []
          {
            new Condition { Id = "10", FieldName = "uniquepart_id", Comparer = "==", Value = "htup1", Combinator = "AND", CReference = "20" },
            new Condition { Id = "20", FieldName = "uniquepart_id", Comparer = "==", Value = "htup2%", Combinator = "OR", CReference = "30" },
            new Condition { Id = "30", FieldName = "serial_number", Comparer = "IN", Values = new [] { "15022605004341", "15022605004531", "15022605004735" } }
          }
        },
        new Condition { Id = "1", FieldName = "batch", Comparer = "LIKE", Value = "15022605%" }
      };

      var loggerMock = new Mock<ILogger<SqlWhereClauseHandler>>();

      var sqlWhereClauseHandler = new SqlWhereClauseHandler(loggerMock.Object);

      // Act
      var sqlWhereClause = sqlWhereClauseHandler.GetAssembledWhereClause(conditionList);

      // Assert
      Assert.AreEqual("WHERE (((UNIQUEPART_ID = 'htup1') AND (UNIQUEPART_ID = 'htup2%') OR (SERIAL_NUMBER IN ('15022605004341', '15022605004531', '15022605004735'))) OR (BATCH LIKE '15022605%'))", sqlWhereClause);
    }

    [TestMethod]
    public void AssembleWhereClausePositiveTest2()
    {
      // Arrange
      var conditionList = new List<Condition>
      {
        new Condition { Id = "1", FieldName = "serial_number", Comparer = "IN", Values = new [] { "15022605004341", "15022605004531", "15022605004735" } }
      };

      var loggerMock = new Mock<ILogger<SqlWhereClauseHandler>>();

      var sqlWhereClauseHandler = new SqlWhereClauseHandler(loggerMock.Object);

      // Act
      var sqlWhereClause = sqlWhereClauseHandler.GetAssembledWhereClause(conditionList);

      // Assert
      Assert.AreEqual("WHERE ((SERIAL_NUMBER IN ('15022605004341', '15022605004531', '15022605004735')))", sqlWhereClause);
    }
  }
}