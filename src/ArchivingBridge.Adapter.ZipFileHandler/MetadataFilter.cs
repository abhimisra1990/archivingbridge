#region Using Directives

#endregion Using Directives

namespace Bosch.Nexeed.ArchivingBridge.Adapter.ZipFileHandler
{
  /// <summary>
  /// Stores conditions of xml elements consisting of tags, attributes and attribute values.
  /// </summary>
  public class MetadataFilter
  {
    private readonly Dictionary<string, Dictionary<string, HashSet<string>>> _filter;

    /// <summary>
    /// Creates QualityDataFilter.
    /// </summary>
    public MetadataFilter()
    {
      _filter = new Dictionary<string, Dictionary<string, HashSet<string>>>();
    }

    /// <summary>
    /// Adds filter condition with the tuple (tag, attribute, attributeValue).
    /// It is possible to store several attributes of a single tag and also to store
    /// several attribute values of a single attribute.
    /// </summary>
    /// <param name="tag">Tag of the condition.</param>
    /// <param name="attribute">Attribute of the tag.</param>
    /// <param name="attributeValue">Attribute value of the attribute.</param>
    public void AddFilterParameter(string tag, string attribute, string attributeValue)
    {
      if (_filter.ContainsKey(tag))
      {
        if (!_filter[tag].ContainsKey(attribute))
          _filter[tag].Add(attribute, new HashSet<string>());
      }
      else
      {
        Dictionary<string, HashSet<string>> dictAttribute = new Dictionary<string, HashSet<string>>();
        dictAttribute.Add(attribute, new HashSet<string>());
        _filter.Add(tag, dictAttribute);
      }

      _filter[tag][attribute].Add(attributeValue);
    }

    /// <summary>
    /// Returns if the tag is defined in the filter or not.
    /// </summary>
    /// <param name="tag">Tag name.</param>
    /// <returns>True if defined.</returns>
    public bool ContainsTag(string tag)
    {
      return _filter.ContainsKey(tag);
    }

    /// <summary>
    /// Returns all tags in the filter.
    /// </summary>
    /// <returns>List of tags.</returns>
    public List<string> GetTags()
    {
      return new List<string>(_filter.Keys);
    }

    /// <summary>
    /// Returns all attributes in the filter for the provided tag.
    /// </summary>
    /// <param name="tag"></param>
    /// <returns>List of attributes.</returns>
    public List<string> GetAttributes(string tag)
    {
      return new List<string>(_filter[tag].Keys);
    }

    /// <summary>
    /// Returns all attribute values in the filter for the provided tag and attribute name.
    /// </summary>
    /// <param name="tag"></param>
    /// <param name="attribute"></param>
    /// <returns>Set of attribute values.</returns>
    public HashSet<string> GetAttributeValues(string tag, string attribute)
    {
      return new HashSet<string>(_filter[tag][attribute]);
    }
  }
}
