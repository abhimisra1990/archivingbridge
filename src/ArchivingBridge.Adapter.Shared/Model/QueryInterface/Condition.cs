using System;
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
      var combinatorType = Combinator.ToUpperInvariant() switch
      {
        "AND" => CombinatorType.And,
        "OR" => CombinatorType.Or,

        _ => throw new InvalidCombinatorException($"Provided combinator \"{Combinator}\" for condition {Id} is invalid.")
      };

      return combinatorType;
    }

    public ComparerType GetComparerType()
    {
      ComparerType comparerType = Comparer.ToUpperInvariant() switch
      {
        "==" => ComparerType.Equal,
        "!=" => ComparerType.NotEqual,
        ">" => ComparerType.GreaterThan,
        ">=" => ComparerType.GreaterThanOrEqual,
        "<" => ComparerType.LowerThan,
        "<=" => ComparerType.LowerThanOrEqual,
        "IN" => ComparerType.In,
        "NOT IN" => ComparerType.NotIn,
        "LIKE" => ComparerType.Like,

        _ => throw new InvalidComparerException($"Provided comparer \"{Comparer}\" for condition {Id} is invalid.")
      };

      return comparerType;
    }

    #endregion Public Methods

  }
}
