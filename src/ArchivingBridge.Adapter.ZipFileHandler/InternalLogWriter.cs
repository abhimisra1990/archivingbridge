#region Using Directives

using System.Runtime.CompilerServices;

#endregion Using Directives

namespace ArchivingBridge.Adapter.ZipFileHandler
{
  /// <summary>
  /// Class <see cref="InternalLogWriter"/> implements a writer class used for logging.
  /// </summary>
  public class InternalLogWriter
  {
    #region Constants

    /// <summary>
    /// The maximum log file size
    /// </summary>
    private const int MAX_LOG_FILE_SIZE = 50 * 1024 * 1024; // Max. log file size is 50 MB.

    /// <summary>
    /// The maximum log file count
    /// </summary>
    private const int MAX_LOG_FILE_COUNT = 2;

    /// <summary>
    /// The maximum retry count
    /// </summary>
    private const int MAX_RETRY_COUNT = 25;

    #endregion Constants

    #region Private Var(s)

    private readonly object _lockObj = new object();

    private string? _logFilePath;
    private string? _logFileName;
    private string? _logFileNamePrefix;
    private string? _reason;

    private static InternalLogWriter? _logInstance = null;

    #endregion Private Var(s)

    #region Constructor(s)

    /// <summary>Initializes a new instance of the <see cref="LogWriter"/> class.</summary>
    public InternalLogWriter()
      : this(true)
    { }

    /// <summary>Initializes a new instance of the <see cref="LogWriter"/> class.</summary>
    /// <param name="writeTimeStampPerLine">if set to <c>true</c> time stamp per line shall be written.</param>
    public InternalLogWriter(bool writeTimeStampPerLine)
    {
      SetLogFilePath();

      WriteTimeStampPerLine = writeTimeStampPerLine;
    }

    #endregion Constructor(s)

    #region Public Properties

    /// <summary>Gets the log instance.</summary>
    /// <value>The log instance.</value>
    public static InternalLogWriter LogInstance
    {
      get
      {
        if (_logInstance == null)
          _logInstance = new InternalLogWriter();

        return _logInstance;
      }
    }

    /// <summary>
    /// Gets the log file path.
    /// </summary>
    /// <value>
    /// The log file path.
    /// </value>
    public string LogFilePath => _logFilePath;

    /// <summary>
    /// Gets the name of the log file.
    /// </summary>
    /// <value>
    /// The name of the log file.
    /// </value>
    public string LogFileName => _logFileName;

    /// <summary>
    /// Gets the log file name prefix.
    /// </summary>
    /// <value>
    /// The log file name prefix.
    /// </value>
    public string LogFileNamePrefix => _logFileNamePrefix;

    /// <summary>
    /// Gets the reason.
    /// </summary>
    /// <value>
    /// The reason.
    /// </value>
    private string Reason => _reason;

    /// <summary>Gets or sets a value indicating whether time stamp per line shall be written.</summary>
    /// <value>
    ///   <c>true</c> if time stamp per line shall be written; otherwise, <c>false</c>.</value>
    public bool WriteTimeStampPerLine { get; set; }

    #endregion Public Properties

    #region Public Methods

    /// <summary>Sets the log file name prefix.</summary>
    /// <param name="fileNamePrefix">The file name prefix.</param>
    public void SetLogFileNamePrefix(string fileNamePrefix)
    {
      _logFileNamePrefix = fileNamePrefix;
      SetLogFilePath(_logFilePath);
    }

    /// <summary>Sets the log file path.</summary>
    /// <param name="path">The path.</param>
    public void SetLogFilePath(string? path = null)
    {
      _logFileName = _logFileNamePrefix + DateTime.Now.ToString("yyyy-MM-dd_hh-mm-ss") + ".log";

      var validPath = ((path != null) && Directory.Exists(path));

      _logFilePath = validPath ? path : "./";
    }

    /// <summary>Writes the log file name information to console.</summary>
    /// <param name="reason">The reason.</param>
    public void WriteLogFNameInfoToConsole(string reason)
    {
      _reason = reason;

      Console.WriteLine($"The log file \"{Path.Combine(_logFilePath, _logFileName)}\" is used for {reason}.");
    }

    /// <summary>Writes a line to the printer.</summary>
    /// <param name="message">The message.</param>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void WriteLine(string? message = null)
    {
      if (message == null)
        message = string.Empty;

      if (WriteTimeStampPerLine)
        message = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss zzz}]   {message}";

      using (var streamWriter = File.AppendText(Path.Combine(_logFilePath, _logFileName)))
      {
        streamWriter.WriteLine(message);
      }

      VerifyLogFileSize();
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Verifies the size of the log file.
    /// </summary>
    private void VerifyLogFileSize()
    {
      lock (_lockObj)
      {
        var logFPath = Path.Combine(_logFilePath, _logFileName);
        if (new FileInfo(logFPath).Length > MAX_LOG_FILE_SIZE)
        {
          SetLogFilePath(_logFilePath);
          WriteLogFNameInfoToConsole(_reason);
        }

        var logFiles = new DirectoryInfo(_logFilePath).GetFiles($"{_logFileNamePrefix}2*.log", SearchOption.TopDirectoryOnly);
        if (logFiles.Length > MAX_LOG_FILE_COUNT)
        {
          var sortedLogFileNames = new SortedList<string, FileInfo>();

          foreach (var currLogFile in logFiles)
            sortedLogFileNames.Add(currLogFile.FullName, currLogFile);

          while (sortedLogFileNames.Count > MAX_LOG_FILE_COUNT)
          {
            var currLogFileName = sortedLogFileNames.Keys.First();

            for (var retry = 0; File.Exists(currLogFileName) && (retry < MAX_RETRY_COUNT); retry++)
            {
              if (File.Exists(currLogFileName))
              {
                try
                {
                  File.Delete(currLogFileName);
                  sortedLogFileNames.Remove(currLogFileName);
                }
                finally
                { }
              }
            }
          }
        }
      }
    }

    #endregion Private Methods
  }
}
