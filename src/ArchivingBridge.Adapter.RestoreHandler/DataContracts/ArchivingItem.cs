using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using System.Globalization;

namespace ArchivingBridge.Adapter.RestoreHandler.DataContracts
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

    /// <summary>Gets or sets the result date.</summary>
    /// <value>The result date.</value>
    public string? ResultDate { get; set; }

    /// <summary>Gets the result date as <see cref="DateTime"/>.</summary>
    /// <value>The result date as <see cref="DateTime"/>.</value>
    public DateTime? ResultDateDt
    {
      get
      {
        var resDate = ResultDate.Replace('T', ' ');
        if (DateTime.TryParse(resDate, out DateTime resultDateDt))
          return resultDateDt;
        else
          return null;
      }
    }

    public Guid ConfigKey { get; set; }

    /// <summary>Gets or sets the name of the archive.</summary>
    /// <value>The name of the archive.</value>
    public string ArchiveName { get; set; }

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
    /// Initializes a new instance of the <see cref="ArchivingItem"/> class.
    /// </summary>
    /// <param name="identifier">The identifier.</param>
    /// <param name="resultDate">The result date.</param>
    /// <param name="archiveName">Name of the archive.</param>
    public ArchivingItem(string identifier, DateTime? resultDate, string archiveName)
    {
      Identifier = identifier;

      if (resultDate.HasValue)
      {
        ResultDate = resultDate.Value.ToString(CultureInfo.InvariantCulture);
      }

      ArchiveName = archiveName;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ArchivingItem"/> class.
    /// </summary>
    /// <param name="identifier">The identifier.</param>
    /// <param name="resultDate">The result date.</param>
    /// <param name="docId">The document identifier.</param>
    /// <param name="archiveName">Name of the archive.</param>
    public ArchivingItem(string identifier, DateTime resultDate, string docId, string archiveName)
    : this(identifier, resultDate, archiveName)
    {
      DocId = docId;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ArchivingItem" /> class.
    /// </summary>
    /// <param name="exportDataRecord">The export buffer item.</param>
    public ArchivingItem(ExportDataRecord exportDataRecord)
    : this(exportDataRecord.Identifier.ToString(), exportDataRecord.ArchivingDate?.DateTime, $"{Guid.NewGuid().ToString()}.zip")
    {
      ZipContent = exportDataRecord.ContentData;
      ConfigKey = exportDataRecord.ConfigKey;
    }

    #endregion Constructor(s)

    #region Overriden Methods

    /// <summary>Returns a <see cref="System.String"/> that represents this instance.</summary>
    /// <returns>A <see cref="System.String"/> that represents this instance.</returns>
    public override string ToString()
    {
      return $"{Identifier}, {ResultDate}, {DocId}, {ArchiveName}";
    }

    #endregion Overriden Methods
  }
}
