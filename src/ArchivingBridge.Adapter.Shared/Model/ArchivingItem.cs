using System.Text.Json;
using ArchivingBridge.Adapter.Shared.Exceptions;
using Bosch.Nexeed.ArchivingBridge.Adapter.Shared.Helpers;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.Shared.Model
{
  public class ArchivingItem
  {
    #region Contants

    /// <summary>
    /// The path pattern json name
    /// </summary>
    private const string PathPatternJsonName = "pathPattern";

    /// <summary>
    /// The adapter json name
    /// </summary>
    private const string AdapterJsonName = "adapter";

    /// <summary>
    /// The year prefix
    /// </summary>
    private const string YearPrefix = "year(";

    /// <summary>
    /// The month prefix
    /// </summary>
    private const string MonthPrefix = "month(";

    /// <summary>
    /// The day prefix
    /// </summary>
    private const string DayPrefix = "day(";

    /// <summary>
    /// The hour prefix
    /// </summary>
    private const string HourPrefix = "hour(";

    /// <summary>
    /// The date postfix
    /// </summary>
    private const string DatePostfix = ")";

    #endregion Contants

    #region Private Var(s)
    private readonly ILogger _logger;

    #endregion Private Var(s)

    #region Properties

    /// <summary>
    /// Gets or sets the doc id.
    /// </summary>
    /// <value>
    /// The doc id.
    /// </value>
    public string? DocId { get; set; }

    /// <summary>
    /// Gets the identifier.
    /// </summary>
    /// <value>
    /// The identifier.
    /// </value>
    public string Identifier { get; private set; }

    /// <summary>
    /// Gets the identifier date.
    /// </summary>
    /// <value>
    /// The identifier date.
    /// </value>
    public DateTime IdDate { get; private set; }

    /// <summary>
    /// Gets or sets the record identifier.
    /// </summary>
    /// <value>
    /// The record identifier.
    /// </value>
    public Guid RecordId { get; set; }

    /// <summary>
    /// Gets or sets the configuration key.
    /// </summary>
    /// <value>
    /// The configuration key.
    /// </value>
    public Guid ConfigKey { get; set; }

    /// <summary>
    /// Gets or sets the name of the archive.
    /// </summary>
    /// <value>
    /// The name of the archive.
    /// </value>
    public string ArchiveName { get; internal set; } = string.Empty;

    /// <summary>
    /// Gets the name of the unique identifier.
    /// </summary>
    /// <value>
    /// The name of the unique identifier.
    /// </value>
    public string UniqueIdentifierName { get; } = string.Empty;

    /// <summary>
    /// Gets the name of the unique date.
    /// </summary>
    /// <value>
    /// The name of the unique date.
    /// </value>
    public string UniqueDateName { get; } = string.Empty;

    /// <summary>
    /// Gets the path pattern.
    /// </summary>
    /// <value>
    /// The path pattern.
    /// </value>
    public string PathPattern { get; } = string.Empty;

    /// <summary>
    /// Gets the meta information.
    /// </summary>
    /// <value>
    /// The meta information.
    /// </value>
    public JsonDocument? MetaInfo { get; }

    /// <summary>
    /// Gets or sets the content of the zip.
    /// </summary>
    /// <value>
    /// The content of the zip.
    /// </value>
    public byte[]? ZipContent { get; set; } = null;

    /// <summary>
    /// Gets or sets the content hash.
    /// </summary>
    /// <value>
    /// The content hash.
    /// </value>
    public string? ContentHash { get; set; } 

    /// <summary>
    /// Gets the parsed archive path.
    /// </summary>
    /// <value>
    /// The parsed archive path.
    /// </value>
    public string ParsedArchivePath { get; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether archiving item was successfully archived.
    /// </summary>
    /// <value>
    ///   <c>true</c> if archiving item was successfully archived; otherwise, <c>false</c>.
    /// </value>
    public bool WasSuccessfullyArchived { get; set; }

    /// <summary>
    /// Gets or sets the parent export data bundle.
    /// </summary>
    /// <value>
    /// The parent export data bundle.
    /// </value>
    public ExportDataBundle? ParentExportDataBundle { get; set; }

    #endregion Properties

    #region Constructor(s)

    /// <summary>
    /// Initializes a new instance of the <see cref="ArchivingItem" /> class.
    /// </summary>
    /// <param name="identifier">The identifier.</param>
    /// <param name="archiveName">Name of the archive.</param>
    /// <param name="uniqueDateName">Name of the unique date.</param>
    protected ArchivingItem(string identifier, string archiveName, string uniqueDateName)
    {
      Identifier = identifier;

      UniqueDateName = uniqueDateName;

      ArchiveName = archiveName;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ArchivingItem" /> class.
    /// </summary>
    /// <param name="identifier">The identifier.</param>
    /// <param name="docId">The document identifier.</param>
    /// <param name="archiveName">Name of the archive.</param>
    /// <param name="uniqueDateName">Name of the unique date.</param>
    public ArchivingItem(string identifier, string docId, string archiveName, string uniqueDateName)
    : this(identifier, archiveName, uniqueDateName)
    {
      DocId = docId;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ArchivingItem" /> class.
    /// </summary>
    /// <param name="exportDataRecord">The export buffer item.</param>
    /// <param name="uniqueIdentifierName">Name of the unique identifier.</param>
    /// <param name="uniqueDateName">Name of the unique date.</param>
    public ArchivingItem(ExportDataRecord exportDataRecord, string uniqueIdentifierName, string uniqueDateName, ILogger logger)
    {
      _logger = logger;
      Identifier = exportDataRecord.Identifier.ToString(); // Identifier will be set to unique identifier value later.
      RecordId = exportDataRecord.Identifier;
      ArchiveName = $"{Guid.NewGuid()}.zip";
      UniqueIdentifierName = uniqueIdentifierName;
      UniqueDateName = uniqueDateName;

      MetaInfo = JsonDocument.Parse(exportDataRecord.ContentMetaInfo!);
      SetFromMetaInfo();

      ZipContent = exportDataRecord.ContentData;
      ContentHash = exportDataRecord.ContentHash;

      ConfigKey = exportDataRecord.ConfigKey;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ArchivingItem" /> class.
    /// </summary>
    /// <param name="exportDataRecord">The export buffer item.</param>
    /// <param name="uniqueIdentifierName">Name of the unique identifier.</param>
    /// <param name="uniqueDateName">Name of the unique date.</param>
    /// <param name="pathPattern">The path pattern.</param>
    public ArchivingItem(ExportDataRecord exportDataRecord, string uniqueIdentifierName, string uniqueDateName, string pathPattern, ILogger logger)
      : this(exportDataRecord, uniqueIdentifierName, uniqueDateName, logger)
    {
      PathPattern = pathPattern;
      _logger = logger;
      ParsedArchivePath = ParseAndGetArchivePath(PathPattern);
    }

    #endregion Constructor(s)

    #region Overriden Methods

    /// <summary>
    /// Returns a <see cref="System.String" /> that represents this instance.
    /// </summary>
    /// <returns>
    /// A <see cref="System.String" /> that represents this instance.
    /// </returns>
    public override string ToString()
    {
      return $"{Identifier}, {IdDate}, {DocId}, {ArchiveName}, {UniqueIdentifierName}, {UniqueDateName}";
    }

    #endregion Overriden Methods

    #region Private Methods

    /// <summary>
    /// Sets from meta information.
    /// </summary>
    /// <exception cref="System.Text.Json.JsonException">$"Property \"{UniqueDateName}\" is missing in meta data information.</exception>
    private void SetFromMetaInfo()
    {
      #region Unique Identifier

      var idValue = JsonHelper.GetRequiredStringValue(MetaInfo.RootElement, UniqueIdentifierName, _logger);
      if (!string.IsNullOrWhiteSpace(idValue))
      {
        Identifier = idValue;
      }

      #endregion Unique Identifier

      #region Unique Date

      var idDate = JsonHelper.GetRequiredDateValue(MetaInfo.RootElement, UniqueDateName, _logger);
      if (idDate.HasValue)
      {
        IdDate = idDate.Value;
      }

      #endregion Unique Date
    }

    /// <summary>
    /// Parses and gets the archive path.
    /// </summary>
    /// <param name="pathPattern">The path pattern.</param>
    /// <returns>the archive path</returns>
    private string ParseAndGetArchivePath(string pathPattern)
    {
      var parsedPath = pathPattern;

      var jsonProperties = JsonHelper.GetJsonPropertiesForSingleLevel(MetaInfo!.RootElement);

      var usedPropertyNames = GetPathPatternUsedPropertyNames(pathPattern);

      foreach (var curPropertyName in usedPropertyNames)
      {
        if (jsonProperties.ContainsKey(curPropertyName))
        {
          parsedPath = pathPattern.Replace(curPropertyName, $"\"{jsonProperties[curPropertyName].Value}\"");
        }
        else
        {
          _logger.LogError($"Used path pattern property name \"{curPropertyName}\" was not found in JSON message properties.");
          throw new ParseException($"Used path pattern property name \"{curPropertyName}\" was not found in JSON message properties.");
        }
      }

      // Parse date functions.
      parsedPath = ParseDateFunctions(parsedPath);

      // Remove brackets.
      parsedPath = parsedPath.Replace("{", "").Replace("}", "");

      // Replace '/' with correct directory separator of operating system.
      parsedPath = parsedPath.Replace('/', Path.DirectorySeparatorChar);

      // Remove preceding directory separator if it exists to avoid Path.Combine() issue. 
      if (parsedPath[0] == Path.DirectorySeparatorChar)
      {
        parsedPath = pathPattern.Remove(0);
      }

      _logger.LogInformation("Archive path successfully parsed and generated.");

      return parsedPath;
    }

    /// <summary>
    /// Parses the date functions.
    /// </summary>
    /// <param name="datePattern">The date pattern.</param>
    /// <returns></returns>
    /// <exception cref="ParseException">Invalid date string \"{dateString}\" in JSON message properties found.</exception>
    private string ParseDateFunctions(string datePattern)
    {
      var parsedPattern = datePattern;

      var dateFunctionPrefixes = new[] { YearPrefix, MonthPrefix, DayPrefix, HourPrefix };
      var dateFunctionFormatStrings = new[] { "yyyy", "MM", "dd", "HH" };

      for (var idx = 0; idx < dateFunctionPrefixes.Length; idx++)
      {
        var curDateFunctionPrefix = dateFunctionPrefixes[idx];
        var idxFoundDatePrefix = parsedPattern.IndexOf(curDateFunctionPrefix, StringComparison.CurrentCulture);
        if (idxFoundDatePrefix >= 0)
        {
          var idxFoundDatePostfix = parsedPattern.IndexOf(DatePostfix, idxFoundDatePrefix, StringComparison.CurrentCulture);
          var dateString = parsedPattern.Substring(idxFoundDatePrefix + curDateFunctionPrefix.Length, idxFoundDatePostfix - (idxFoundDatePrefix + curDateFunctionPrefix.Length)).Replace("\"", "");
          if (!DateTime.TryParse(dateString, out var date))
          {
            _logger.LogError($"Invalid date string \"{dateString}\" in JSON message properties found.");
            throw new ParseException($"Invalid date string \"{dateString}\" in JSON message properties found.");
          }
          else
          {
            parsedPattern = parsedPattern.Replace($"{curDateFunctionPrefix}\"{dateString}\"{DatePostfix}", $"{date.ToString(dateFunctionFormatStrings[idx])}");
          }
        }
      }

      _logger.LogInformation("Date functions successfully parsed.");

      return parsedPattern;
    }

    /// <summary>
    /// Gets the property names used inside the path pattern.
    /// </summary>
    /// <param name="pathPattern">The path pattern.</param>
    /// <returns>the property names used inside the path pattern</returns>
    /// <exception cref="JsonPropertyParseException">Character '}}' expected after position {idxFoundOpenBracket}.</exception>
    private IList<string> GetPathPatternUsedPropertyNames(string pathPattern)
    {
      var pathPatternUsedPropertyNames = new List<string>();

      var idxFoundOpenBracket = pathPattern.IndexOf('{');
      while (idxFoundOpenBracket >= 0)
      {
        var idxFoundCloseBracket = pathPattern.IndexOf('}', idxFoundOpenBracket + 1);
        if (idxFoundCloseBracket == -1)
        {
          _logger.LogError($"Character '}}' expected after position {idxFoundOpenBracket}.");
          throw new JsonPropertyParseException(PathPatternJsonName, $"Character '}}' expected after position {idxFoundOpenBracket}.");
        }

        var propertyName = pathPattern.Substring(idxFoundOpenBracket + 1, idxFoundCloseBracket - (idxFoundOpenBracket + 1));

        if (propertyName.Length == 0)
        {
          _logger.LogError($"Property name expected after position {idxFoundOpenBracket}.");
          throw new JsonPropertyParseException(PathPatternJsonName, $"Property name expected after position {idxFoundOpenBracket}.");
        }

        // Remove date function segments to get pure property name.
        propertyName = propertyName.Replace(YearPrefix, "").Replace(MonthPrefix, "").Replace(DayPrefix, "").Replace(HourPrefix, "").Replace(DatePostfix, "");

        if (!pathPatternUsedPropertyNames.Contains(propertyName))
        {
          pathPatternUsedPropertyNames.Add(propertyName);
        }

        idxFoundOpenBracket = pathPattern.IndexOf('{', idxFoundCloseBracket);
      }

      _logger.LogInformation("Path pattern used property names successfully retrieved.");

      return pathPatternUsedPropertyNames;
    }

    #endregion Private Methods
  }
}
