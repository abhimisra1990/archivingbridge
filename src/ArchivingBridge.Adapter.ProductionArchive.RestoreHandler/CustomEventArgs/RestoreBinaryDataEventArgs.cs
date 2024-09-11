namespace Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.CustomEventArgs
{
  public class RestoreBinaryDataEventArgs : EventArgs
  {
    #region Private Members

    /// <summary>
    /// SystemKey
    /// </summary>
    private string _systemKey = string.Empty;

    /// <summary>
    /// FileName
    /// </summary>
    private string _fileName = string.Empty;

    /// <summary>
    /// BinFile
    /// </summary>
    private byte[] _binFile = new byte[0];

    /// <summary>
    /// RestoreOptions
    /// </summary>
    private RestoreOptions _restOptions = new();

    #endregion Private Members

    #region Public Properties

    /// <summary>
    /// Systemkey Property
    /// </summary>
    public string SystemKey
    {
      get { return _systemKey; }
      set { _systemKey = value; }
    }

    /// <summary>
    /// FileName Property
    /// </summary>
    public string FileName
    {
      get { return _fileName; }
      set { _fileName = value; }
    }

    /// <summary>
    /// BinFile Property
    /// </summary>
    public byte[] BinFile
    {
      get { return _binFile; }
      set { _binFile = value; }
    }

    /// <summary>
    /// RestoreOptions Property
    /// </summary>
    public RestoreOptions RestOptions
    {
      get { return _restOptions; }
      set { _restOptions = value; }
    }

    #endregion Public Properties

    #region Constructor

    /// <summary>
    /// Creates a new Instance
    /// </summary>
    /// <param name="systemKey">The SystemKey</param>
    /// <param name="fileName">The filename to restore</param>
    /// <param name="binFile">The file to restore</param>
    /// <param name="restOptions">The RestoreOptions</param>
    public RestoreBinaryDataEventArgs(string systemKey, string fileName, byte[] binFile, RestoreOptions restOptions)
    {
      SystemKey = systemKey;
      FileName = fileName;
      BinFile = binFile;
      RestOptions = restOptions;
    }

    #endregion Constructor
  }
}
