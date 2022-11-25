#region Using Directives

using System.IO.Compression;

#endregion Using Directives

namespace ArchivingBridge.Adapter.ZipFileHandler
{
  /// <summary>Class <see cref="ZipMetadata"/> implements a zip meta data container class.</summary>
  public class ZipMetadata
  {
    #region Public Properties

    /// <summary>Gets the zip archive.</summary>
    /// <value>The zip archive.</value>
    public ZipArchive? ZipArchive { get; private set; }

    /// <summary>
    /// Gets the zip data.
    /// </summary>
    /// <value>
    /// The zip data.
    /// </value>
    public byte[] ZipData { get; }

    /// <summary>Gets the XML file entry.</summary>
    /// <value>The XML file entry.</value>
    public ZipArchiveEntry? XmlFileEntry { get; private set; }

    /// <summary>
    /// Gets the name of the archive.
    /// </summary>
    /// <value>
    /// The name of the archive.
    /// </value>
    public string ArchiveName { get; }

    /// <summary>Gets the zip path.</summary>
    /// <value>The zip path.</value>
    public string ZipPath { get; }

    #endregion Public Properties

    #region Contructor(s)

    /// <summary>
    /// Initializes a new instance of the <see cref="ZipMetadata"/> class.
    /// </summary>
    /// <param name="archiveName">Name of the archive.</param>
    /// <param name="zipData">The zip data.</param>
    public ZipMetadata(string archiveName, byte[] zipData)
    {
      ArchiveName = archiveName;
      ZipData = zipData;
      InitZipMetadata(archiveName, new MemoryStream(zipData));
    }

    ///// <summary>Initializes a new instance of the <see cref="ZipMetadata"/> class.</summary>
    ///// <param name="zipPath">The zip path.</param>
    //public ZipMetadata(string zipPath)
    //{
    //  ZipPath = zipPath;
    //  InitZipMetadata();
    //}

    #endregion Contructor(s)

    #region Public Methods

    /// <summary>Determines whether is successfully created.</summary>
    /// <returns>
    ///   <c>true</c> if is successfully created; otherwise, <c>false</c>.</returns>
    public bool IsSuccessfullyCreated()
    {
      return ((ZipArchive != null) && (XmlFileEntry != null));
    }

    ///// <summary>Res the open zip archive for read.</summary>
    //public void ReOpenZipForRead()
    //{
    //  ZipArchive?.Dispose();

    //  InitZipMetadata();
    //}

    #endregion Public Methods

    #region Private Methods

    private void InitZipMetadata(string archiveName, Stream stream)
    {
      ZipArchive = new ZipArchive(stream);

      var nameOfSearchedFile = $"{archiveName}.xml";

      foreach (var entry in ZipArchive.Entries)
      {
        if (entry.Name.Equals(nameOfSearchedFile, StringComparison.OrdinalIgnoreCase))
        {
          XmlFileEntry = entry;
          return;
        }
      }

      foreach (var entry in ZipArchive.Entries)
      {
        if (!entry.Name.EndsWith(".xml") || entry.Name.EndsWith("META.xml") || entry.Name.Equals("Teilinfo.xml"))
          continue;

        XmlFileEntry = entry;
      }

      if (XmlFileEntry == null)
        InternalLogWriter.LogInstance.WriteLine($"!!!!! No XML found in archive {archiveName} !!!!!");
    }

    /// <summary>Initializes the zip metadata.</summary>
    private void InitZipMetadata()
    {
      ZipArchive = ZipFile.OpenRead(ZipPath);

      var archiveName = Path.GetFileNameWithoutExtension(ZipPath);
      var nameOfSearchedFile = archiveName + ".xml";

      foreach (var entry in ZipArchive.Entries)
      {
        if (entry.Name.Equals(nameOfSearchedFile, StringComparison.OrdinalIgnoreCase))
        {
          XmlFileEntry = entry;
          return;
        }
      }

      foreach (var entry in ZipArchive.Entries)
      {
        if (!entry.Name.EndsWith(".xml") || entry.Name.EndsWith("META.xml") || entry.Name.Equals("Teilinfo.xml"))
          continue;

        XmlFileEntry = entry;
      }

      if (XmlFileEntry == null)
        InternalLogWriter.LogInstance.WriteLine($"!!!!! No XML found in archive {archiveName} !!!!!");
    }

    #endregion Private Methods
  }
}
