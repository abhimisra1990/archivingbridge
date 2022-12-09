using Bosch.Nexeed.ArchivingBridge.Model.Export;
using System.Text.Json;
using Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.Helpers;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.DataContracts
{
  public class ArchivingItem
  {
    #region Properties

    /// <summary>Gets or sets the doc id.</summary>
    /// <value>The doc id.</value>
    public string? DocId { get; set; }

    /// <summary>Gets or sets the identifier.</summary>
    /// <value>The identifier.</value>
    public string Identifier { get; set; }

    /// <summary>
    /// Gets or sets the identifier date.
    /// </summary>
    /// <value>
    /// The identifier date.
    /// </value>
    public DateTime IdDate { get; set; }

    ///// <summary>Gets or sets the result date.</summary>
    ///// <value>The result date.</value>
    //public string? ResultDate { get; set; }

    ///// <summary>Gets the result date as <see cref="DateTime"/>.</summary>
    ///// <value>The result date as <see cref="DateTime"/>.</value>
    //public DateTime? ResultDateDt
    //{
    //  get
    //  {
    //    var resDate = ResultDate.Replace('T', ' ');
    //    if (DateTime.TryParse(resDate, out DateTime resultDateDt))
    //      return resultDateDt;
    //    else
    //      return null;
    //  }
    //}

    /// <summary>
    /// Gets or sets the record identifier.
    /// </summary>
    /// <value>
    /// The record identifier.
    /// </value>
    public Guid RecordId { get; set; }

    public Guid ConfigKey { get; set; }

    /// <summary>Gets or sets the name of the archive.</summary>
    /// <value>The name of the archive.</value>
    public string ArchiveName { get; set; }

    /// <summary>
    /// Gets or sets the name of the unique identifier.
    /// </summary>
    /// <value>
    /// The name of the unique identifier.
    /// </value>
    public string UniqueIdentifierName { get; set; }

    /// <summary>
    /// Gets or sets the name of the unique date.
    /// </summary>
    /// <value>
    /// The name of the unique date.
    /// </value>
    public string UniqueDateName { get; set; }

    /// <summary>
    /// Gets or sets the meta information.
    /// </summary>
    /// <value>
    /// The meta information.
    /// </value>
    public JsonDocument MetaInfo { get; set; }

    /// <summary>
    /// Gets or sets the content of the zip.
    /// </summary>
    /// <value>
    /// The content of the zip.
    /// </value>
    public byte[]? ZipContent { get; set; } = null;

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
    //: this(exportDataRecord.Identifier.ToString(), $"{Guid.NewGuid()}.zip", uniqueDateName)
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

      var uniqueIdentifierJson = JsonHelper.GetJsonValue(MetaInfo.RootElement, UniqueIdentifierName);

      if (uniqueIdentifierJson != null)
      {
        var idValue = uniqueIdentifierJson.Value.ToString();

        if (!String.IsNullOrWhiteSpace(idValue))
        {
          Identifier = idValue;
        }
        else
        {
          throw new JsonException($"Property \"{UniqueIdentifierName}\" does not contain a valid identifier string: \"{idValue}\".");
        }
      }
      else
      {
        throw new JsonException($"Property \"{UniqueIdentifierName}\" is missing in meta data information.");
      }

      #endregion Unique Identifier

      #region Unique Date

      var uniqueDateJson = JsonHelper.GetJsonValue(MetaInfo.RootElement, UniqueDateName);

      if (uniqueDateJson != null)
      {
        if (DateTime.TryParse(uniqueDateJson.Value.ToString(), out var idDate))
        {
          IdDate = idDate;
        }
        else
        {
          throw new JsonException($"Property \"{UniqueDateName}\" does not contain a valid date time value string: \"{uniqueDateJson.Value}\".");
        }
      }
      else
      {
        throw new JsonException($"Property \"{UniqueDateName}\" is missing in meta data information.");
      }

      #endregion Unique Date
    }

    #endregion Private Methods
  }
}
