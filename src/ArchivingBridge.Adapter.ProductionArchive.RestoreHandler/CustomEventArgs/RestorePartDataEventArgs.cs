namespace Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.CustomEventArgs
{
  public class RestorePartDataEventArgs : EventArgs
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
    /// InputStream
    /// </summary>
    private string _inputStream = string.Empty;

    /// <summary>
    /// RestoreOption
    /// </summary>
    private RestoreOptions? _restOptions;
    #endregion

    #region Public Properties
    /// <summary>
    /// SystemKey Property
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
    /// InputStream Property
    /// </summary>
    public string InputStream
    {
      get { return _inputStream; }
      set { _inputStream = value; }
    }

    /// <summary>
    /// RestoreOption Property
    /// </summary>
    public RestoreOptions RestOptions
    {
      get { return _restOptions!; }
      set { _restOptions = value; }
    }

    #endregion

    #region Constructor
    /// <summary>
    /// Creates a new Instance
    /// </summary>
    /// <param name="systemKey">The SystemKey</param>
    /// <param name="fileName">The FileName to Restore</param>
    /// <param name="inputStream">The InputStream</param>
    /// <param name="restOptions">The RestoreOption</param>
    public RestorePartDataEventArgs(string systemKey, string fileName, string inputStream, RestoreOptions restOptions)
    {
      SystemKey = systemKey;
      FileName = fileName;
      InputStream = inputStream;
      RestOptions = restOptions;
    }
    #endregion


  }
}
