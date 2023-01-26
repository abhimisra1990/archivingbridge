using System.Text.Json;

using Bosch.Nexeed.ArchivingBridge.Model.Export;
using Bosch.Nexeed.ArchivingBridge.Adapter.Shared.Helpers;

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

    #endregion Contants

    #region Private Var(s)

    private string _parsedArchivePath;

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
    public string ArchiveName { get; internal set; }

    /// <summary>
    /// Gets the name of the unique identifier.
    /// </summary>
    /// <value>
    /// The name of the unique identifier.
    /// </value>
    public string UniqueIdentifierName { get; }

    /// <summary>
    /// Gets the name of the unique date.
    /// </summary>
    /// <value>
    /// The name of the unique date.
    /// </value>
    public string UniqueDateName { get; }

    /// <summary>
    /// Gets the meta information.
    /// </summary>
    /// <value>
    /// The meta information.
    /// </value>
    public JsonDocument MetaInfo { get; }

    /// <summary>
    /// Gets or sets the content of the zip.
    /// </summary>
    /// <value>
    /// The content of the zip.
    /// </value>
    public byte[]? ZipContent { get; set; } = null;

    /// <summary>
    /// Gets the parsed archive path.
    /// </summary>
    /// <value>
    /// The parsed archive path.
    /// </value>
    public string ParsedArchivePath => _parsedArchivePath;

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
    public ArchivingItem(ExportDataRecord exportDataRecord, string uniqueIdentifierName, string uniqueDateName)
    {
      Identifier = exportDataRecord.Identifier.ToString(); // Identifier will be set to unique identifier value later.
      RecordId = exportDataRecord.Identifier;
      ArchiveName = $"{Guid.NewGuid()}.zip";
      UniqueIdentifierName = uniqueIdentifierName;
      UniqueDateName = uniqueDateName;

      MetaInfo = JsonDocument.Parse(exportDataRecord.ContentMetaInfo!);
      SetFromMetaInfo();

      ZipContent = exportDataRecord.ContentData;
      ConfigKey = exportDataRecord.ConfigKey;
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
    /// <exception cref="JsonException">$"Property \"{UniqueDateName}\" is missing in meta data information.</exception>
    private void SetFromMetaInfo()
    {
      #region Unique Identifier

      var idValue = JsonHelper.GetRequiredStringValue(MetaInfo.RootElement, UniqueIdentifierName);
      if (!string.IsNullOrWhiteSpace(idValue))
      {
        Identifier = idValue;
      }

      #endregion Unique Identifier

      #region Unique Date

      var idDate = JsonHelper.GetRequiredDateValue(MetaInfo.RootElement, UniqueDateName);
      if (idDate.HasValue)
      {
        IdDate = idDate.Value;
      }

      #endregion Unique Date

      #region Path Pattern

      var pathPattern = JsonHelper.GetOptionalStringValue(MetaInfo.RootElement, PathPatternJsonName);
      if (!String.IsNullOrWhiteSpace(pathPattern))
      {
        _parsedArchivePath = ParseAndGetArchivePath(pathPattern);
      }

      #endregion Path Pattern
    }

    private string ParseAndGetArchivePath(string pathPattern)
    {
      var defaultPath = Path.Combine(IdDate.Year.ToString(), IdDate.Month.ToString(), IdDate.Day.ToString(),
        IdDate.Hour.ToString());

      var parsedPath = defaultPath;

      var adapterJson = JsonHelper.GetJsonValue(MetaInfo.RootElement, AdapterJsonName);

      if (adapterJson != null)
      {
        var jsonElements = JsonHelper.GetJsonElementsForSingleLevel(adapterJson.Value);
      }

      return parsedPath;
    }

    #endregion Private Methods
  }
}
