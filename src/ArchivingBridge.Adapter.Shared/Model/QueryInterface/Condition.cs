using System.Text.Json.Serialization;
using ArchivingBridge.Adapter.Shared.Exceptions;

namespace ArchivingBridge.Adapter.Shared.Model.QueryInterface
{
  public class Condition
  {
    #region Enums

    /// <summary>
    /// Enumeration <see cref="ComparerType"/> lists all valid comparer types.
    /// </summary>
    public enum ComparerType
    {
      Invalid = -1,

      // ==
      Equal = 0,

      // !=
      NotEqual,

      // >
      GreaterThan,

      // >=
      GreaterThanOrEqual,

      // <
      LowerThan,

      // <=
      LowerThanOrEqual,

      // IN
      In,

      // NOT IN
      NotIn,

      // LIKE
      Like
    }

    /// <summary>
    /// Enumeration <see cref="CombinatorType"/> lists all valid combinator types.
    /// </summary>
    public enum CombinatorType
    {
      Invalid = -1,

      // AND
      And = 0,
      
      // OR
      Or
    }

    #endregion Enums

    #region Properties

    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("field")]
    public string FieldName { get; set; }

    [JsonPropertyName("comparer")]
    public string Comparer { get; set; }

    [JsonPropertyName("value")]
    public string Value { get; set; }

    [JsonPropertyName("values")]
    public string[]? Values { get; set; }

    [JsonPropertyName("combinator")]
    public string Combinator { get; set; }

    [JsonPropertyName("cRef")]
    public string CReference { get; set; }

    [JsonPropertyName("conditions")]
    public Condition[]? Conditions { get; set; }

    #endregion Properties

    #region Public Methods

    public CombinatorType GetCombinatorType()
    {
      CombinatorType combinatorType;

      switch (Combinator.ToUpperInvariant())
      {
        case "AND":
        {
          combinatorType = CombinatorType.And;
          break;
        }
        case "OR":
        {
          combinatorType = CombinatorType.Or;
          break;
        }
        default:
        {
          throw new InvalidCombinatorException($"Provided combinator \"{Combinator}\" for condition {Id} is invalid.");
          break;
        }
      }

      return combinatorType;
    }

    public ComparerType GetComparerType()
    {
      ComparerType comparerType;

      switch (Comparer.ToUpperInvariant())
      {
        case "==":
        {
          comparerType = ComparerType.Equal;
          break;
        }
        case "!=":
        {
          comparerType = ComparerType.NotEqual;
          break;
        }
        case ">":
        {
          comparerType = ComparerType.GreaterThan;
          break;
        }
        case ">=":
        {
          comparerType = ComparerType.GreaterThanOrEqual;
          break;
        }
        case "<":
        {
          comparerType = ComparerType.LowerThan;
          break;
        }
        case "<=":
        {
          comparerType = ComparerType.LowerThanOrEqual;
          break;
        }
        case "IN":
        {
          comparerType = ComparerType.In;
          break;
        }
        case "NOT IN":
        {
          comparerType = ComparerType.NotIn;
          break;
        }
        case "LIKE":
        {
          comparerType = ComparerType.Like;
          break;
        }
        default:
        {
          throw new InvalidComparerException($"Provided comparer \"{Comparer}\" for condition {Id} is invalid.");
          break;
        }
      }

      return comparerType;
    }

    #endregion Public Methods

  }
}
