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

    [TestMethod]
    public void AssembleWhereClausePositiveTest3()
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
        new Condition { Id = "1", FieldName = "batch", Comparer = "LIKE", Value = "15022605%", Combinator = "AND", CReference = "2" },
        new Condition { Id = "2", Conditions = new []
          {
            new Condition { Id = "110", FieldName = "uniquepart_id", Comparer = "!=", Value = "htup5", Combinator = "AND", CReference = "20" },
            new Condition { Id = "30", FieldName = "batch", Comparer = "NOT IN", Values = new [] { "b1502", "b1503", "b1504" } }
          }
        },
      };

      var loggerMock = new Mock<ILogger<SqlWhereClauseHandler>>();

      var sqlWhereClauseHandler = new SqlWhereClauseHandler(loggerMock.Object);

      // Act
      var sqlWhereClause = sqlWhereClauseHandler.GetAssembledWhereClause(conditionList);

      // Assert
      Assert.AreEqual("WHERE (((UNIQUEPART_ID = 'htup1') AND (UNIQUEPART_ID = 'htup2%') OR (SERIAL_NUMBER IN ('15022605004341', '15022605004531', '15022605004735'))) OR (BATCH LIKE '15022605%') AND ((UNIQUEPART_ID <> 'htup5') AND (BATCH NOT IN ('b1502', 'b1503', 'b1504'))))", sqlWhereClause);
    }

    [TestMethod]
    public void AssembleWhereClauseNegativeTest1()
    {
      // Arrange
      var conditionList = new List<Condition>
      {
        new Condition { Id = "1", FieldName = "serial_number", Comparer = "NOT IN", Values = new [] { "15022605004341", "15022605004531", "15022605004735" } }
      };

      var loggerMock = new Mock<ILogger<SqlWhereClauseHandler>>();

      var sqlWhereClauseHandler = new SqlWhereClauseHandler(loggerMock.Object);

      // Act
      var sqlWhereClause = sqlWhereClauseHandler.GetAssembledWhereClause(conditionList);

      // Assert
      Assert.AreNotEqual("WHERE ((SERIAL_NUMBER IN ('15022605004341', '15022605004531', '15022605004735')))", sqlWhereClause);
    }

    [TestMethod]
    public void AssembleWhereClauseSqlInjectionTest1()
    {
      // Arrange
      var conditionList = new List<Condition>
      {
        new Condition { Id = "0", Combinator = "AND", CReference = "1", Conditions = new []
          {
            new Condition { Id = "10", FieldName = "uniquepart_id=''); DROP DATABASE;", Comparer = "==", Value = "htup1", Combinator = "AND", CReference = "20" },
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
      Assert.AreEqual("WHERE (((UNIQUEPART_ID=) DROP DATABASE = 'htup1') AND (UNIQUEPART_ID = 'htup2%') OR (SERIAL_NUMBER IN ('15022605004341', '15022605004531', '15022605004735'))) AND (BATCH LIKE '15022605%'))", sqlWhereClause);
    }

    [TestMethod]
    public void AssembleWhereClauseSqlInjectionTest2()
    {
      // Arrange
      var conditionList = new List<Condition>
      {
        new Condition { Id = "0", Combinator = "AND", CReference = "1", Conditions = new []
          {
            new Condition { Id = "10", FieldName = "uniquepart_id=''); DROP DATABASE;", Comparer = "==", Value = "htup1", Combinator = "AND", CReference = "20" },
            new Condition { Id = "20", FieldName = "uniquepart_id", Comparer = "==", Value = "htup2%'; DROP TABLE Test; --", Combinator = "OR", CReference = "30" },
            new Condition { Id = "30", FieldName = "serial_number", Comparer = "IN", Values = new [] { "15022605004341", "15022605004531", "15022605004735" } }
          }
        },
        new Condition { Id = "1", FieldName = "batch", Comparer = "LIKE", Value = "15022605%' OR LIKE '%' --" }
      };

      var loggerMock = new Mock<ILogger<SqlWhereClauseHandler>>();

      var sqlWhereClauseHandler = new SqlWhereClauseHandler(loggerMock.Object);

      // Act
      var sqlWhereClause = sqlWhereClauseHandler.GetAssembledWhereClause(conditionList);

      // Assert
      Assert.AreEqual("WHERE (((UNIQUEPART_ID=) DROP DATABASE = 'htup1') AND (UNIQUEPART_ID = 'htup2% DROP TABLE Test ') OR (SERIAL_NUMBER IN ('15022605004341', '15022605004531', '15022605004735'))) AND (BATCH LIKE '15022605% OR LIKE % '))", sqlWhereClause);
    }
  }
}