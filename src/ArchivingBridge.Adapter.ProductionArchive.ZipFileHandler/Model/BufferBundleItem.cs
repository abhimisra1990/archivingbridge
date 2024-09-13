using System.Text.Json.Serialization;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.ZipFileHandler.Model
{
  internal class BufferBundleItem
  {
    #region Properties

    /// <summary>
    /// Gets or sets the identifier.
    /// </summary>
    /// <value>
    /// The identifier.
    /// </value>
    public Guid Identifier { get; set; }

    /// <summary>
    /// Gets or sets the buffer items.
    /// </summary>
    /// <value>
    /// The buffer items.
    /// </value>
    public List<Guid>? BufferItems { get; set; }

    /// <summary>
    /// Gets or sets the custom json data.
    /// </summary>
    /// <value>
    /// The custom json data.
    /// </value>
    public BundleCustomData? CustomJsonData { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this instance is created.
    /// </summary>
    /// <value>
    ///   <c>true</c> if this instance is created; otherwise, <c>false</c>.
    /// </value>
    public bool IsCreated { get; set; }

    #endregion Properties

    #region Constructor(s)

    /// <summary>
    /// Initializes a new instance of the <see cref="BufferBundleItem" /> class.
    /// </summary>
    /// <param name="identifier">The identifier.</param>
    public BufferBundleItem(Guid identifier = new Guid())
    {
      Identifier = identifier;
    }

    #endregion Constructor(s)
  }

  internal class BundleCustomData
  {
    /// <summary>
    /// Gets or sets the name of the bundle.
    /// </summary>
    /// <value>
    /// The name of the bundle.
    /// </value>
    [JsonPropertyName("bundleName")]
    public string BundleName { get; set; } = string.Empty;
  }
}
