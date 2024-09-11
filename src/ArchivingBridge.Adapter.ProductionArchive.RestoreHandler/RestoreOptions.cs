using System.Runtime.Serialization;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler
{
  public class RestoreOptions : IExtensibleDataObject
  {
    #region Properties

    /// <summary>
    /// Gets or sets the ArchiveFlag indicator.
    /// </summary>
    [DataMember]
    public bool ArchiveFlag { get; set; }

    /// <summary>
    /// Gets or sets the DeleteFiles indicator.
    /// </summary>
    [DataMember]
    public bool DeleteFiles { get; set; }

    /// <summary>
    /// Gets or sets the DeleteFiles indicator.
    /// </summary>
    [DataMember]
    public int ImportLevel { get; set; }

    /// <summary>
    /// Gets or sets the MetaFile name.
    /// </summary>
    [DataMember]
    public string MetaFileName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the ChecksumFile name.
    /// </summary>
    [DataMember]
    public string ChecksumFileName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the AbortOnError
    /// </summary>
    [DataMember]
    public bool AbortOnError { get; set; }

    /// <summary>
    /// Gets or sets the ProcessedPath
    /// </summary>
    [DataMember]
    public string ProcessedPath { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the ImportPath
    /// </summary>
    [DataMember]
    public string ImportPath { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the Username
    /// </summary>
    [DataMember]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the Password
    /// </summary>
    [DataMember]
    public string Password { get; set; } = string.Empty;

    #endregion Properties

    #region IExtensibleDataObject Members

    /// <summary>
    /// Gets or sets the structure that contains extra data.
    /// </summary>
    /// <value></value>
    /// <returns>An <see cref="T:System.Runtime.Serialization.ExtensionDataObject"/> that contains data that is not recognized as belonging to the data contract.</returns>
    public ExtensionDataObject? ExtensionData { get; set; }

    #endregion IExtensibleDataObject Members
  }
}
