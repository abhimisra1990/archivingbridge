using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ArchivingBridge.Adapter.ProductionArchive.Shared.Exceptions;
using ArchivingBridge.Adapter.Shared.Model.QueryInterface;
using Microsoft.Extensions.Logging;
using static ArchivingBridge.Adapter.Shared.Model.QueryInterface.Condition;

namespace ArchivingBridge.Adapter.ProductionArchive.Shared.QueryInterface
{
  public class SqlWhereClauseHandler
  {
    private const string BdTableAlias = "tnx";

    private readonly ILogger<SqlWhereClauseHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="SqlWhereClauseHandler"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    public SqlWhereClauseHandler(ILogger<SqlWhereClauseHandler> logger)
    {
      _logger = logger;
    }

    public string GetAssembledWhereClause(IEnumerable<Condition> conditions)
    {
      var assembledWhereClause = new StringBuilder();

      var conditionList = new List<Condition>(conditions);

      if (conditionList.Count > 0)
      {
        // TODO: Check to add ArchivId: $"WHERE ({BdTableAlias}.ARCHIVID = :ArchiveId) AND ("
        assembledWhereClause.Append($"WHERE (");

        foreach (var condition in conditionList)
        {
          assembledWhereClause.Append(AssembleWhereClausePart(condition));
        }

        assembledWhereClause.Append(")");
      }

      return assembledWhereClause.ToString();
    }

    private string AssembleWhereClausePart(Condition condition)
    {
      var whereClauseBuilder = new StringBuilder();

      if (condition.Conditions is { Length: > 0 })
      {
        whereClauseBuilder.Append('(');

        foreach (var innerCondition in condition.Conditions)
        {
          whereClauseBuilder.Append($"{AssembleWhereClausePart(innerCondition)}");
        }

        whereClauseBuilder.Append(')');

        if (!string.IsNullOrWhiteSpace(condition.Combinator))
        {
          whereClauseBuilder.Append($" {GetSqlCombinator(condition.GetCombinatorType())} ");
        }
      }
      else
      {
        string singleConditionString;

        if (condition.Values is { Length: > 0 })
        {
          var valuesStringBuilder = new StringBuilder();

          foreach (var value in condition.Values)
          {
            valuesStringBuilder.Append($"'{GetSafeSqlStringValue(value)}', ");
          }

          var values = valuesStringBuilder.ToString();
          values = values.Remove(values.Length - 2); // Remove trailing ", ".

          singleConditionString = $"{GetSafeSqlStringValue(condition.FieldName.ToUpperInvariant())} {GetSqlComparer(condition.GetComparerType())} ({values})";
        }
        else
        {
          singleConditionString = $"{GetSafeSqlStringValue(condition.FieldName.ToUpperInvariant())} {GetSqlComparer(condition.GetComparerType())} '{GetSafeSqlStringValue(condition.Value)}'";
        }

        whereClauseBuilder.Append($"({singleConditionString})");

        if (!string.IsNullOrWhiteSpace(condition.Combinator))
        {
          whereClauseBuilder.Append($" {GetSqlCombinator(condition.GetCombinatorType())} ");
        }
      }

      return whereClauseBuilder.ToString();
    }

    /// <summary>
    /// Gets the corresponding SQL comparer.
    /// </summary>
    /// <param name="comparerType">Type of the comparer.</param>
    /// <returns>the corresponding SQL comparer</returns>
    private string GetSqlComparer(ComparerType comparerType)
    {
      var sqlComparer = comparerType switch
      {
        ComparerType.Equal => "=",
        ComparerType.NotEqual => "<>",
        ComparerType.GreaterThan => ">",
        ComparerType.GreaterThanOrEqual => ">=",
        ComparerType.LowerThan => "<",
        ComparerType.LowerThanOrEqual => "<=",
        ComparerType.In => "IN",
        ComparerType.NotIn => "NOT IN",
        ComparerType.Like => "LIKE",

        _ => throw new UnknownComparerException($"Provided comparer type \"{Enum.GetName(comparerType)}\" is unknown.")
      };

      return sqlComparer;
    }

    /// <summary>
    /// Gets the corresponding SQL combinator.
    /// </summary>
    /// <param name="combinatorType">Type of the combinator.</param>
    /// <returns>the corresponding SQL combinator</returns>
    private string GetSqlCombinator(CombinatorType combinatorType)
    {
      var sqlCombinator = combinatorType switch
      {
        CombinatorType.And => "AND",
        CombinatorType.Or => "OR",

        _ => throw new UnknownCombinatorException($"Provided combinator type \"{Enum.GetName(combinatorType)}\" is unknown.")
      };

      return sqlCombinator;
    }

    /// <summary>
    /// Gets the safe string value.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>the safe string value</returns>
    private string GetSafeSqlStringValue(string value)
    {
      return value.Replace(";", "").Replace("--", "").Replace("/*", "").Replace("'", "").Replace("\"", "");
    }
  }
}
