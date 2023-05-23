using Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.DataContracts;

using ICSharpCode.SharpZipLib.Zip;

namespace ArchivingBridge.Adapter.ProductionArchive.RestoreHandler.Model
{
  internal class ProcessLogInternalData
  {
    /// <summary>
    /// Creates new proclog.
    /// </summary>
    /// <value>
    /// The new proc log.
    /// </value>
    public ProcessLog? NewProcLog { get; set; }

    /// <summary>
    /// Gets or sets the result XML file.
    /// </summary>
    /// <value>
    /// The result XML file.
    /// </value>
    public ZipEntry? ResultXmlFile { get; set; }

    /// <summary>
    /// Gets or sets the checksum file.
    /// </summary>
    /// <value>
    /// The checksum file.
    /// </value>
    public ZipEntry? ChecksumFile { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ProcessLogInternalData"/> class.
    /// </summary>
    public ProcessLogInternalData()
    { }

    /// <summary>
    /// Initializes a new instance of the <see cref="ProcessLogInternalData"/> class.
    /// </summary>
    /// <param name="newProcLog">The new proc log.</param>
    /// <param name="resultXmlFile">The result XML file.</param>
    /// <param name="checksumFile">The checksum file.</param>
    public ProcessLogInternalData(ProcessLog? newProcLog, ZipEntry? resultXmlFile, ZipEntry? checksumFile)
    {
      NewProcLog = newProcLog;
      ResultXmlFile = resultXmlFile;
      ChecksumFile = checksumFile;
    }
  }
}
