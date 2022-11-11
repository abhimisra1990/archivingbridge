using System.ComponentModel;
using System.Globalization;
using System.Net;
using System.Net.Cache;
using System.Transactions;
using System.Xml;

using ArchivingBridge.Adapter.RestoreHandler.CustomEventArgs;
using ArchivingBridge.Adapter.RestoreHandler.DataContracts;
using ArchivingBridge.Adapter.RestoreHandler.Security;
using ArchivingBridge.Adapter.RestoreHandler.Diagnostics;

using ICSharpCode.SharpZipLib.Zip;

namespace ArchivingBridge.Adapter.RestoreHandler
{
  #region Delegates

  public delegate void RestorePart(object? sender, RestorePartDataEventArgs e);
  public delegate void RestoreBinary(object? sender, RestoreBinaryDataEventArgs e);
  public delegate void ProgressCounterChanged(object? sender, ProgressCounterChangedEventArgs e);
  public delegate void ProgressCompleted(object? sender, EventArgs e);
  public delegate void ThreadStarted(object? sender, EventArgs e);

  public delegate void HasErrorOccurred(object? sender, ErrorOccurredAventArgs<Exception> e);
  public delegate void DisplayErrorOccurred(object? sender, ErrorOccurredAventArgs<Exception> e);

  #endregion Delegates

  public class RestoreHandler
  {
    #region Events

    /// <summary>
    /// Fired when a PartData should be imported
    /// </summary>
    public event RestorePart? OnRestorePart;

    /// <summary>
    /// Fired when a BinaryData should be imported
    /// </summary>
    public event RestoreBinary? OnRestoreBinary;

    /// <summary>
    /// Fired when a item was processed
    /// </summary>
    public event ProgressCounterChanged? OnProgressCounterChanged;

    /// <summary>
    /// Fired when the complete Import Process is finished
    /// </summary>
    public event ProgressCompleted? OnProgressCompleted;

    /// <summary>
    /// Fired when an error occurred
    /// </summary>
    public event HasErrorOccurred? OnErrorOccurred;

    /// <summary>
    /// Fired when an info occurred
    /// </summary>
    public event HasErrorOccurred? OnInfoOccurred;

    /// <summary>
    /// Fired when an Display error occurred
    /// </summary>
    public event DisplayErrorOccurred? OnDisplayErrorOccurred;

    /// <summary>
    /// Fired when the Thread is startet
    /// </summary>
    public event ThreadStarted? OnThreadStarted;

    #endregion Events

    #region Constants

    /// <summary>
    /// Trace category
    /// </summary>
    private const string TRACE_CATEGORY = "ArchivingControl.ArchivingService";

    /// <summary>
    /// Meta Extension
    /// </summary>
    private const string META_EXTENSION = "_META.XML";

    /// <summary>
    /// XML extension .xml
    /// </summary>
    private const string EXTENSION_XML = ".XML";

    /// <summary>
    /// Zip Extension .zip
    /// </summary>
    private const string EXTENSION_ZIP = ".ZIP";

    /// <summary>
    /// XML-TAG for Archive Export
    /// </summary>
    private const string XMLTAG_ARCHIVE_EXPORT = "ARCHIVE_EXPORT";


    /// <summary>
    /// XML-TAG for Signature
    /// </summary>
    private const string XMLTAG_SIGNATURE = "SIGNATURE";

    /// <summary>
    /// User defined Oracle error - xml parsing error
    /// </summary>
    private const int ERROR_PARSING_DOCUMENT = 20000;

    /// <summary>
    /// User defined Oracle error - part allready exists in database
    /// </summary>
    private const int ERROR_DATA_EXISTS = 20001;

    /// <summary>
    /// User defined Oracle error - blob insert failed
    /// </summary>
    private const int ERROR_BLOB_FAILURE = 20002;

    /// <summary>
    /// OK Path
    /// </summary>
    private const string TAG_OK = "OK";

    /// <summary>
    /// NOK Path
    /// </summary>
    private const string TAG_NOK = "NOK";

    /// <summary>
    /// BLANK
    /// </summary>
    private const string BLANK = "";

    /// <summary>
    /// Double Backslahs
    /// </summary>
    private const string DOUBLE_BACKSLASH = "\\";

    /// <summary>
    /// Data Path
    /// </summary>
    private const string DATA_PATH = "\\_Data";

    /// <summary>
    /// Devider Userdomain
    /// </summary>
    private const string DEVIDER_USERDOMAIN = @"\";

    /// <summary>
    /// Default domain
    /// </summary>
    private const string DEFAULT_DOMAIN = ".";

    /// <summary>
    /// New Line
    /// </summary>
    private const string NEW_LINE = "\r\n";

    #endregion Constants

    #region Private Members

    private ProcessLog? _lastProcessLog;

    /// <summary>
    /// Connection String
    /// </summary>
    private readonly string _systemKey;

    /// <summary>
    /// Error occured
    /// </summary>
    private bool _hasErrorOccured;

    /// <summary>
    /// Restore options
    /// </summary>
    private readonly RestoreOptions _restOptions;

    /// <summary>
    /// Signature
    /// </summary>
    private string? _signature;

    /// <summary>
    /// List of process logs
    /// </summary>
    private List<ProcessLog> _processLogs = new();

    /// <summary>
    /// Plugin culture
    /// </summary>
    private string? _threadCulture;

    /// <summary>
    /// Background worker
    /// </summary>
    private BackgroundWorker? _workers;

    /// <summary>
    /// List of DocId´s to import
    /// </summary>
    private List<string>? _listDocId;

    /// <summary>
    /// Name of the iXarRestorePoint
    /// </summary>
    private string? _ixarRestorePoint;

    /// <summary>
    /// Name of the iXarArchive
    /// </summary>
    private string? _ixarArchiveName;

    #endregion Private Members

    #region Properties

    /// <summary>
    /// Get/Set ProcessLogs
    /// </summary>
    public List<ProcessLog> ProcessLogs => _processLogs;

    /// <summary>
    /// Get/Set HasErrorOccurred
    /// </summary>
    private bool HasErrorOccurred
    {
      get => _hasErrorOccured;
      set => _hasErrorOccured = value;
    }

    /// <summary>
    /// Plugin culture
    /// </summary>
    public string? ThreadCulture
    {
      get => _threadCulture;
      set => _threadCulture = value;
    }

    #endregion Properties

    #region Constructor(s)

    /// <summary>
    /// Creates a new instance
    /// </summary>
    /// <param name="systemKey">The SystemKey</param>
    /// <param name="restoreOptions">The Restore Options</param>
    private RestoreHandler(string systemKey, RestoreOptions restoreOptions)
    {
      _systemKey = systemKey;
      _restOptions = restoreOptions;
    }

    /// <summary>
    /// Creates a new instance
    /// </summary>
    /// <param name="systemKey">The SystemKey</param>
    /// <param name="restoreOptions">The Restore Options</param>
    /// <param name="listDocId">The DocId´s to restore</param>
    /// <param name="ixarRestorePoint">The name of the iXar Restore Point</param>
    /// <param name="ixarArchiveName">The name of the iXar archive</param>
    public RestoreHandler(string systemKey, RestoreOptions restoreOptions, List<string> listDocId, string ixarRestorePoint, string ixarArchiveName) : this(systemKey, restoreOptions)
    {
      _listDocId = listDocId;
      _ixarRestorePoint = ixarRestorePoint;
      _ixarArchiveName = ixarArchiveName;
    }

    #endregion Constructor(s)

    #region Private Callback Methods

    /// <summary>
    /// ProductionArchiveWorkers DoWork event
    /// Iterates through all docID´s, checks the files that can be imported and importes the files into DB (over WCF)
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="DoWorkEventArgs"/> instance containing the event data.</param>
    private void ProductionArchiveWorkers_DoWork(object? sender, DoWorkEventArgs e)
    {
      if ((_listDocId == null) ||
          string.IsNullOrWhiteSpace(_ixarRestorePoint) || string.IsNullOrWhiteSpace(_ixarArchiveName))
      {
        return;
      }

      var lastDocId = string.Empty;

      try
      {
        foreach (var docId in _listDocId)
        {
          lastDocId = docId;

          //Get the file from production.archive
          var compId = String.Empty;
          var file = GetFilefromUrl(_ixarRestorePoint, _ixarArchiveName, docId, ref compId);

          if (file != null)
          {
            switch (Path.GetExtension(compId)?.ToUpper())
            {
              case EXTENSION_ZIP:
                ProcessZipFile(file, docId);
                break;
              case EXTENSION_XML:
                ProcessXmlPartFile(file, docId, compId);
                break;
              default:
                OnErrorOccurred?.Invoke(this, new ErrorOccurredAventArgs<Exception>(docId, new Exception(Localization.Resources.Error_FileTypeNotSupported)));
                OnDisplayErrorOccurred?.Invoke(this, new ErrorOccurredAventArgs<Exception>(docId, new Exception(Localization.Resources.Error_FileTypeNotSupported)));
                break;
            }
          }
        }
      }
      catch (Exception ex)
      {
        OnErrorOccurred?.Invoke(this, new ErrorOccurredAventArgs<Exception>(lastDocId, ex));
        OnDisplayErrorOccurred?.Invoke(this, new ErrorOccurredAventArgs<Exception>(lastDocId, ex));
      }
    }

    /// <summary>
    /// Workers DoWork event
    /// Iterates through all selected files/folders, checks the files that can be imported and importes the files into DB (over WCF)
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="DoWorkEventArgs"/> instance containing the event data.</param>
    private void Workers_DoWork(object? sender, DoWorkEventArgs e)
    {
      try
      {
        //using (var impersonator = new MimicHandler())
        {
          //if (!String.IsNullOrEmpty(_restOptions.Username) && !String.IsNullOrEmpty(_restOptions.Password))
          //{
          //  //string user, domain;
          //  //SplitUserAndDomain(_restOptions.Username, out user, out domain);
          //  //impersonator.Mimic(user, domain, _restOptions.Password, MimicHandler.LoginTypeEnum.NETWORK_CLEAR_TEXT_LOGIN);
          //}
          if (_threadCulture != null)
          {
            Thread.CurrentThread.CurrentCulture = new CultureInfo(_threadCulture);
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(_threadCulture);
          }

          //Start the Import Process
          if (_restOptions.ImportPath.EndsWith(EXTENSION_ZIP, StringComparison.OrdinalIgnoreCase))
          {
            //Zip Import
            //Check if more than one file is selected
            if (CheckMultipleFilesSelected(_restOptions.ImportPath))
            {
              //Multiple files select
              List<string> selectedFiles = _restOptions.ImportPath.Split('|').ToList();

              foreach (var selectedFile in selectedFiles)
              {
                ProcessSingleZipFile(selectedFile);
              }
            }
            else
            {
              //Import only one file
              ProcessSingleZipFile(_restOptions.ImportPath);
            }
          }
          else
          {
            //Import complete Directory structure, possible with zip-files
            ScanRootDirectory(_restOptions.ImportPath);
          }
        }
      }
      catch (Exception ex)
      {
        if (OnErrorOccurred != null)
          OnErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(ex));
        if (OnDisplayErrorOccurred != null)
          OnDisplayErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(ex));
      }
    }

    private void ProductionArchiveWorkers_RunWorkerCompleted(object? sender, RunWorkerCompletedEventArgs e)
    {
      // If no file is processed, show message
      if (ProcessLogs.Count == 0)
      {
        if (OnInfoOccurred != null)
          OnInfoOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_NoFileFound)));
      }

      if (OnProgressCompleted != null)
        OnProgressCompleted(this, null);

      if (_workers == null)
        return;

      _workers.DoWork -= ProductionArchiveWorkers_DoWork;
      _workers.RunWorkerCompleted -= ProductionArchiveWorkers_RunWorkerCompleted;
      _workers.ProgressChanged -= ProductionArchiveWorkers_ProgressChanged;
      _workers.Dispose();
    }

    /// <summary>
    /// Workers WunWorkerCompleted event
    /// Updates the Datasource of the dbViewImportHistory Grid and shows the Import Log
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="RunWorkerCompletedEventArgs"/> instance containing the event data.</param>
    private void Workers_RunWorkerCompleted(object? sender, RunWorkerCompletedEventArgs e)
    {
      //If no file is processed, show message
      if (ProcessLogs.Count == 0)
      {
        if (OnInfoOccurred != null)
          OnInfoOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_NoFileFound)));
      }

      if (OnProgressCompleted != null)
        OnProgressCompleted(this, null);

      if (_workers == null)
        return;

      _workers.DoWork -= Workers_DoWork;
      _workers.RunWorkerCompleted -= Workers_RunWorkerCompleted;
      _workers.ProgressChanged -= Workers_ProgressChanged;
      _workers.Dispose();
    }

    private void ProductionArchiveWorkers_ProgressChanged(object? sender, ProgressChangedEventArgs e)
    {
      if (OnProgressCounterChanged != null)
        OnProgressCounterChanged(sender, new ProgressCounterChangedEventArgs(_processLogs.Count()));
    }

    /// <summary>
    /// Workers ProgressChanged event
    /// Calls the UpdateTextBox method to display the count of the processed files
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="ProgressChangedEventArgs"/> instance containing the event data.</param>
    private void Workers_ProgressChanged(object? sender, ProgressChangedEventArgs e)
    {
      if (OnProgressCounterChanged != null)
        OnProgressCounterChanged(sender, new ProgressCounterChangedEventArgs(_processLogs.Count()));
    }

    #endregion Private Callback Methods

    #region Private Methods

    /// <summary>
    /// Move files and folder after import
    /// </summary>
    /// <param name="log">Process log to update</param>
    private void MoveFileFolder(ProcessLog log)
    {
      var oldPath = log.Path;
      oldPath = oldPath.Replace(_restOptions.ImportPath, BLANK);
      var OKPath = Path.Combine(_restOptions.ProcessedPath, TAG_OK) + oldPath;
      var NOKPath = Path.Combine(_restOptions.ProcessedPath, TAG_NOK) + oldPath;
      var targetPath = BLANK;

      targetPath = log.ImportSuccessfull ? OKPath : NOKPath;

      if (log.Path.EndsWith(EXTENSION_ZIP, StringComparison.OrdinalIgnoreCase))
      {
        DirectoryInfo dir = new DirectoryInfo(targetPath);
        if (!dir.Exists)
        {
          var dirPath = Path.GetDirectoryName((targetPath));
          //Directory doesn´t exist
          //Create directory
          if (dirPath != null) Directory.CreateDirectory(dirPath);
          File.Copy(log.Path, targetPath, true);
        }
      }
      else  //No File, Folder Operation
      {
        //Copy Complete Folder
        CopyFolder(log.Path, targetPath);
      }
    }

    /// <summary>
    /// Move and delete files and folders after import
    /// </summary>
    /// <param name="log">Process log to update</param>
    private void MoveAndDeleteFileFolder(ProcessLog log)
    {
      var oldPath = log.Path;
      oldPath = oldPath.Replace(_restOptions.ImportPath, BLANK);
      var OKPath = Path.Combine(_restOptions.ProcessedPath, TAG_OK) + oldPath;
      var NOKPath = Path.Combine(_restOptions.ProcessedPath, TAG_NOK) + oldPath;
      var targetPath = BLANK;

      if (log.ImportSuccessfull)
      {
        targetPath = OKPath;
      }
      else
      {
        targetPath = NOKPath;
      }

      if (log.Path.EndsWith(EXTENSION_ZIP, StringComparison.OrdinalIgnoreCase))
      {
        var dir = new DirectoryInfo(targetPath);

        if (!dir.Exists)
        {
          var dirPath = Path.GetDirectoryName(targetPath);

          if (dirPath != null) Directory.CreateDirectory(dirPath);
          File.Copy(log.Path, targetPath, true);

          //Delete the file
          if (DeleteZipFile(log.Path))
            log.Deleted = true;
        }
      }
      else  //No File, Folder Operation
      {
        //Copy Complete Folder and the delete it
        CopyFolder(log.Path, targetPath);
        if (DeleteFolder(log.Path))
          log.Deleted = true;

      }
    }

    /// <summary>
    /// Copy the Complete folder with alle subfolder and files
    /// </summary>
    /// <param name="sourceFolder">The source folder</param>
    /// <param name="targetFolder">The target folder</param>
    private void CopyFolder(string sourceFolder, string targetFolder)
    {
      var ds = new DirectoryInfo(sourceFolder);

      if (!Directory.Exists(targetFolder))
        Directory.CreateDirectory(targetFolder);

      foreach (DirectoryInfo d in ds.GetDirectories())
      {
        CopyFolder(d.FullName, targetFolder + DOUBLE_BACKSLASH + d.Name);
      }

      foreach (FileInfo f in ds.GetFiles())
      {
        f.CopyTo(targetFolder + DOUBLE_BACKSLASH + f.Name, true);
      }
    }

    /// <summary>
    /// PostProcess a single file/folder directly after import
    /// </summary>
    /// <param name="log">The file/folder to process</param>
    private void PostSingleFileProcessing(ProcessLog log)
    {
      try
      {
        if (!String.IsNullOrEmpty(_restOptions.ProcessedPath))
        {
          //Move the files
          if (_restOptions.DeleteFiles)
          {
            MoveAndDeleteFileFolder(log);
          }
          else
          {
            MoveFileFolder((log));
          }
        }
        else //NO ProcessPath is set
        {
          if (_restOptions.DeleteFiles)
          {
            //Delete files without copy
            DeleteFileFolder(log);
          }
        }
      }
      catch (Exception ex)
      {
        if (OnErrorOccurred != null)
          OnErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_FilePath + log.Path + NEW_LINE, ex)));

        HasErrorOccurred = true;
      }
    }

    /// <summary>
    /// Deletes a single file/folder
    /// </summary>
    /// <param name="log"></param>
    private void DeleteFileFolder(ProcessLog log)
    {
      try
      {
        if (_restOptions.DeleteFiles)
        {
          if (log.ImportSuccessfull)
          {
            if (log.Path.EndsWith(EXTENSION_ZIP, StringComparison.OrdinalIgnoreCase))
            {
              if (DeleteZipFile(log.Path))
              {
                log.Deleted = true;
              }
            }
            else
            {
              if (DeleteFolder(log.Path))
              {
                log.Deleted = true;
              }
            }
          }
        }
      }
      catch (Exception ex)
      {
        if (OnErrorOccurred != null)
          OnErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_FilePath + log.Path + NEW_LINE, ex)));
        if (OnDisplayErrorOccurred != null)
          OnDisplayErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_FilePath + log.Path + NEW_LINE, ex)));
      }
    }

    /// <summary>
    /// Scan a directory for importable files (recursiv call)
    /// </summary>
    /// <param name="dir">Directory to scan</param>
    private void ScanDir(DirectoryInfo dir)
    {
      if (_workers is { CancellationPending: true })
        return;

      if ((_restOptions.AbortOnError && HasErrorOccurred == false) || _restOptions.AbortOnError == false)
      {
        try
        {
          //Recursive Method for iterating through all subdirectories

          foreach (var d in dir.GetDirectories())
          {
            //Iterate through all directories
            //Go one level deeper
            ScanDir(d);
          }

          if (_workers is { CancellationPending: true })
            return;

          //Process the currect directory
          switch (CheckZipOrXml(dir))
          {
            case 0:
              //Nothing to Process
              break;
            case 1:
              //XML to Process
              ProcessXMLDir(dir);
              break;
            case 2:
              //Zip to Process
              ProcessZIPDir(dir);
              break;
          }
        }
        catch (Exception ex)
        {
          if (OnErrorOccurred != null)
            OnErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_FilePath + dir + NEW_LINE, ex)));
          if (OnDisplayErrorOccurred != null)
            OnDisplayErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_FilePath + dir + NEW_LINE, ex)));
          HasErrorOccurred = true;
        }
      }
      else
      {
        _workers.CancelAsync();
      }
    }

    /// <summary>
    /// Check the directory for zip or xml file
    /// if xml is available, check if it is a valid Result.xml
    /// </summary>
    /// <param name="dI">Directoy to scan</param>
    /// <returns>indicator for xml = 1, zip = 2 or nothing to process = 0</returns>
    private int CheckZipOrXml(DirectoryInfo dI)
    {
      //Check directory for xml files or zip files and decide Operation XML or Operation ZIP is necessary
      var fileArray = dI.GetFiles();
      var fileList = fileArray.ToList();

      //Check if there are XML files available
      var res = (from a in fileList
                 where a.Name.ToUpper().Contains(EXTENSION_XML)
                 select a);

      if (res.Any())
      {
        //XML files available
        //Check, if one of the XML files is a Result.xml
        bool xmlFound = false;

        foreach (var file in dI.GetFiles("*" + EXTENSION_XML))
        {
          if (ValidateResultXML(file))
          {
            //Valid Result.xml found
            xmlFound = true;
            break;
          }
        }

        if (xmlFound)
        {
          return 1;
        }
      }

      //Check for ZIP files
      var resZip = (from a in fileList
                    where a.Name.ToUpper().Contains(EXTENSION_ZIP)
                    select a);

      if (resZip.Any())
      {
        //Zip files available
        return 2;
      }

      return 0;
    }

    /// <summary>
    /// Validates if the file is a Result.xml
    /// </summary>
    /// <param name="file">File to validate</param>
    /// <returns>true if it is a valid Result.xml</returns>
    private bool ValidateResultXML(FileInfo file)
    {
      //Validates the XML and check if it is a Result.xml file
      var doc = new XmlDocument();
      doc.Load(file.FullName);
      var root = doc.DocumentElement;

      if (root is { Name: XMLTAG_ARCHIVE_EXPORT })
      {
        XmlNodeList nodes = root.SelectNodes(XMLTAG_SIGNATURE);
        if (nodes != null && nodes.Count > 0)
        {
          return true;
        }
      }

      return false;
    }

    /// <summary>
    /// Extracts the filename from the complete path
    /// </summary>
    /// <param name="filename">filename with path</param>
    /// <returns>filename without path</returns>
    private string GetFileName(string filename)
    {
      int pos = filename.LastIndexOf("/");
      if (pos > 0)
      {
        return filename.Substring(pos + 1, filename.Length - pos - 1);
      }

      return filename;
    }

    /// <summary>
    /// Extracts the Guide from the filename
    /// </summary>
    /// <param name="filename">filename with original filnemae</param>
    /// <returns>guid from filename</returns>
    private string ExtractGuidfromFilename(string filename)
    {
      //Return the Guid from the complete Filename
      int pos = filename.LastIndexOf("_");
      int ext = filename.LastIndexOf(".");

      if (pos > 0 && ext > 0)
      {
        return filename.Substring(pos + 1, ext - pos - 1);
      }

      if (ext > 0)
      {
        return filename.Substring(0, filename.Length - ext);
      }

      return filename;
    }

    /// <summary>
    /// Process a directoy with a valid Result.xml
    /// Check signature, get binary files, submit to WCF Service for Import
    /// </summary>
    /// <param name="dI">Directoy to process</param>
    private void ProcessXMLDir(DirectoryInfo dI)
    {
      if (_workers.CancellationPending)
        return;

      Profiler profiler = new Profiler(String.Format("ProcessXMLDir: {0}", dI.FullName));

      //Process the directory with a existing Result.xml
      bool checksumIdentical = false;

      FileInfo? resultXmlFile = null;
      List<FileInfo> binFiles = new List<FileInfo>();
      FileInfo? checksumFile = null;
      ProcessLog newProcLog = new ProcessLog();
      StreamReader? sreader = null;
      FileStream? binStream = null;
      FileStream? checksumstream = null;
      FileStream? tempstream = null;

      try
      {
        foreach (var file in dI.GetFiles())
        {
          //Start ProcessLogging
          newProcLog.Path = dI.FullName.Replace(DATA_PATH, BLANK);

          if (file.Extension.ToUpper() == EXTENSION_XML)
          {
            if (file.Name.ToUpper().EndsWith(META_EXTENSION) || file.Name.ToUpper() == _restOptions.MetaFileName.ToUpper())
            {
              //Meta file --> Ignore
            }
            else
            {
              //Check if it is as real result-file and no Bin file
              if (CheckResultXMLFile(file, ref newProcLog))
              {
                resultXmlFile = file;
              }
              else
              {
                //Bin file, add to list
                binFiles.Add(file);
              }
            }
          }
          else //Extension not XML
          {
            if (file.Name.ToUpper() == _restOptions.ChecksumFileName.ToUpper())
            {
              checksumFile = file;
            }
            else
            {
              //File is bin file
              binFiles.Add(file);
            }
          }
        }

        //All files collected

        //Check bin files and create hash
        if (binFiles.Count > 0)
        {
          profiler.Start("CreateHash");
          newProcLog.BinFilesFound = true;
          newProcLog.BinFilesCount = binFiles.Count;

          //Generate Checksum and compare with checksum.txt
          BinaryFileSigner bfs = new BinaryFileSigner();
          Byte[]? inbuf = null;

          binFiles.Sort((a, b) => string.Compare(a.Name, b.Name));

          //Iterate through all bin files and generate the hash
          foreach (FileInfo fi in binFiles)
          {
            inbuf = null;
            tempstream = new FileStream(fi.FullName, FileMode.Open, FileAccess.Read);
            inbuf = new byte[(int)tempstream.Length];
            tempstream.Read(inbuf, 0, (int)tempstream.Length);
            bfs.AddFiletoHash(inbuf);
            tempstream.Close();
          }

          if (tempstream != null)
          {
            tempstream.Dispose();
          }

          Byte[]? binaryHash = null;
          binaryHash = bfs.GetByteHash();
          inbuf = null;

          //Open checksum.txt
          if (checksumFile != null)
          {
            checksumstream = new FileStream(checksumFile.FullName, FileMode.Open, FileAccess.Read);
            inbuf = new byte[(int)checksumstream.Length];
            checksumstream.Read(inbuf, 0, (int)checksumstream.Length);

            checksumstream.Close();
            checksumstream.Dispose();

            //Check if Hash of binaries are identical to checksum.txt
            if (binaryHash.SequenceEqual(inbuf))
            {
              checksumIdentical = true;
              newProcLog.ChecksumCorrect = true;
            }
          }

          profiler.Stop("CreateHash");
        }

        if ((resultXmlFile != null && newProcLog.SignatureCorrect) && (((binFiles.Count > 0 && checksumIdentical) || binFiles.Count == 0)))
        {
          sreader = new StreamReader(resultXmlFile.FullName);

          using (var scope = new TransactionScope())
          {
            profiler.Start("OnRestorePart");

            if (OnRestorePart != null)
              OnRestorePart(this, new RestorePartDataEventArgs(_systemKey, resultXmlFile.Name, sreader.ReadToEnd(), _restOptions));

            profiler.Stop("OnRestorePart");

            sreader.Close();
            sreader.Dispose();

            if (binFiles.Count > 0)
            {
              Byte[]? binfile = null;

              profiler.AddMessage(String.Format("Binary files count: {0}", binFiles.Count));
              profiler.Start("OnRestoreBinary");

              foreach (var fi in binFiles)
              {
                binStream = new FileStream(fi.FullName, FileMode.Open, FileAccess.Read);
                binfile = new byte[(int)binStream.Length];
                binStream.Read(binfile, 0, (int)binStream.Length);
                binStream.Close();
                binStream.Dispose();

                if (OnRestoreBinary != null)
                  OnRestoreBinary(this, new RestoreBinaryDataEventArgs(_systemKey, ExtractGuidfromFilename(fi.Name), binfile, _restOptions));
              }
              profiler.Stop("OnRestoreBinary");
            }

            scope.Complete();
            newProcLog.ImportSuccessfull = true;
            _workers.ReportProgress(0);
          }
        }
      }
      //catch (FaultException<ArgumentFault> ex)
      //{
      //  newProcLog.ImportSuccessfull = false;
      //  newProcLog.ExceptionOccured = true;
      //  newProcLog.ExceptionMessage = ex.Detail.Message;

      //  if (OnErrorOccurred != null)
      //    OnErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_FilePath + newProcLog.Path + NEW_LINE, ex)));
      //  HasErrorOccurred = true;
      //}
      //catch (FaultException<ArchivingExecutionFault> ex)
      //{
      //  newProcLog.ImportSuccessfull = false;
      //  newProcLog.ExceptionOccured = true;

      //  //Check specific error messages
      //  if (ex.Detail.ErrorNo == ERROR_PARSING_DOCUMENT)
      //    newProcLog.ExceptionMessage = Localization.Resources.Error_Parsing_Document;
      //  else if (ex.Detail.ErrorNo == ERROR_DATA_EXISTS)
      //    newProcLog.ExceptionMessage = Localization.Resources.Error_Data_Exists;
      //  else if (ex.Detail.ErrorNo == ERROR_BLOB_FAILURE)
      //    newProcLog.ExceptionMessage = Localization.Resources.Error_Blob_Failure;
      //  else
      //    newProcLog.ExceptionMessage = ex.Detail.Message;

      //  if (ex.Detail.Message != null)
      //  {
      //    if (OnErrorOccurred != null)
      //      OnErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_FilePath + newProcLog.Path + NEW_LINE + ex.Detail.Message)));
      //  }
      //  else
      //  {
      //    if (OnErrorOccurred != null)
      //      OnErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_FilePath + newProcLog.Path + NEW_LINE, ex)));
      //  }

      //  HasErrorOccurred = true;
      //}
      catch (Exception ex)
      {
        newProcLog.ImportSuccessfull = false;
        newProcLog.ExceptionOccured = true;
        newProcLog.ExceptionMessage = ex.Message;

        if (OnErrorOccurred != null)
          OnErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_FilePath + newProcLog.Path + NEW_LINE, ex)));
        HasErrorOccurred = true;
      }
      finally
      {
        profiler.Start("Finally");

        if (sreader != null)
          sreader.Dispose();
        if (binStream != null)
          binStream.Dispose();
        if (checksumstream != null)
          checksumstream.Dispose();
        if (tempstream != null)
          tempstream.Dispose();

        ProcessLogs.Add(newProcLog);
        PostSingleFileProcessing(newProcLog);
        _workers.ReportProgress(0);

        profiler.Stop("Finally");

        EventTracer.Debug(TRACE_CATEGORY, profiler.ToString());
      }
    }

    /// <summary>
    /// Prozess Directory with zip files
    /// </summary>
    /// <param name="dI">Directory to process</param>
    private void ProcessZIPDir(DirectoryInfo dI)
    {
      //Process the directory with zip-files
      if (_workers.CancellationPending)
        return;

      foreach (var file in dI.GetFiles())
      {
        if (file.Extension.ToUpper() == EXTENSION_ZIP)
        {
          //Zip-File Found, check if is ArchiveExport Zip-File
          ProcessZipFile(file);
        }
      }
    }

    /// <summary>
    /// Restore a single XML Part file
    /// </summary>
    /// <param name="file">the xml part file</param>
    /// <param name="docId">DocId from file</param>
    private void ProcessXmlPartFile(byte[] file, string docId, string compId)
    {
      if (_workers is { CancellationPending: true })
        return;

      ProcessLog newProcLog = new ProcessLog
      {
        Path = docId
      };

      StreamReader? resultXmlStreamReader = null;
      MemoryStream? resultXmlFile = null;

      try
      {
        resultXmlFile = new MemoryStream(file);

        //Check if it is as real result-file
        if (CheckResultXMLFile(resultXmlFile, ref newProcLog))
        {
          if (newProcLog.SignatureCorrect)
          {
            using (var scope = new TransactionScope())
            {
              resultXmlStreamReader = new StreamReader(resultXmlFile);
              resultXmlStreamReader.BaseStream.Position = 0;


              if (OnRestorePart != null)
                OnRestorePart(this, new RestorePartDataEventArgs(_systemKey, compId, resultXmlStreamReader.ReadToEnd(), _restOptions));

              resultXmlStreamReader.Close();
              resultXmlStreamReader.Dispose();

              scope.Complete();

              newProcLog.ImportSuccessfull = true;
              _workers.ReportProgress(0);
            }

          }
          else
          {
            //Signature not correct, error
            if (OnErrorOccurred != null)
              OnErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(String.Format(Localization.Resources.Error_Signature_Incorrect, docId) + NEW_LINE)));
          }
        }
      }
      //catch (FaultException<ArgumentFault> ex)
      //{
      //  newProcLog.ImportSuccessfull = false;
      //  newProcLog.ExceptionOccured = true;
      //  newProcLog.ExceptionMessage = ex.Detail.Message;

      //  if (OnErrorOccurred != null)
      //    OnErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_FilePath + newProcLog.Path + NEW_LINE, ex)));

      //  HasErrorOccurred = true;
      //}
      //catch (FaultException<ArchivingExecutionFault> ex)
      //{
      //  newProcLog.ImportSuccessfull = false;
      //  newProcLog.ExceptionOccured = true;

      //  //Check specific error messages
      //  if (ex.Detail.ErrorNo == ERROR_PARSING_DOCUMENT)
      //    newProcLog.ExceptionMessage = Localization.Resources.Error_Parsing_Document;
      //  else if (ex.Detail.ErrorNo == ERROR_DATA_EXISTS)
      //    newProcLog.ExceptionMessage = Localization.Resources.Error_DataEx;
      //  else if (ex.Detail.ErrorNo == ERROR_BLOB_FAILURE)
      //    newProcLog.ExceptionMessage = Localization.Resources.Error_Blob_Failure;
      //  else
      //    newProcLog.ExceptionMessage = ex.Detail.Message;

      //  if (ex.Detail.Message != null)
      //  {
      //    if (OnErrorOccurred != null)
      //      OnErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_FilePath + newProcLog.Path + NEW_LINE + ex.Detail.Message)));
      //  }
      //  else
      //  {
      //    if (OnErrorOccurred != null)
      //      OnErrorOccurred(this, null);

      //  }

      //  HasErrorOccurred = true;
      //}
      catch (Exception ex)
      {
        newProcLog.ImportSuccessfull = false;
        newProcLog.ExceptionOccured = true;
        newProcLog.ExceptionMessage = ex.Message;
        if (OnErrorOccurred != null)
          OnErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_FilePath + newProcLog.Path + NEW_LINE, ex)));
        HasErrorOccurred = true;
      }
      finally
      {
        if (resultXmlStreamReader != null)
          resultXmlStreamReader.Dispose();
        if (resultXmlFile != null)
          resultXmlFile.Dispose();

        ProcessLogs.Add(newProcLog);
        _workers.ReportProgress(0);
      }
    }

    /// <summary>
    /// Process a zil file stream
    /// Check for valid Archive Importr zip file, Check signature, get binary files, submit to WCF Service for Import
    /// </summary>
    /// <param name="file">File to process</param>
    /// <param name="docId">DocId from file</param>
    private void ProcessZipFile(byte[] file, string docId)
    {
      if (_workers is { CancellationPending: true })
        return;

      // Process as Zip-file
      // Check if it is a ArchiveExport Zip-file
      // Send data to WCF-Services

      ZipEntry? resultXmlFile = null;
      List<ZipEntry> binFiles = new List<ZipEntry>();
      ZipEntry? checksumFile = null;
      bool checksumIdentical = false;

      Stream? binFileStream = null;
      Stream? checksumstream = null;
      Stream? binStream = null;
      StreamReader? sreader = null;

      var newProcLog = new ProcessLog
      {
        Path = docId
      };

      var mfile = new MemoryStream(file);

      try
      {
        using (var importZipFile = new ZipFile(mfile))
        {
          foreach (ZipEntry importZipEntry in importZipFile)
          {
            if (importZipEntry.IsDirectory)
              continue;

            //Iterate flat through the Zip file, ignore folder system
            //Meta check, checksum, Result, others Bin
            if (importZipEntry.Name.ToUpper().Contains(EXTENSION_XML))
            {

              if (importZipEntry.Name.ToUpper().EndsWith(META_EXTENSION) ||
                  importZipEntry.Name.ToUpper() == _restOptions.MetaFileName.ToUpper())
              {
                //Meta file --> Ignore
              }
              else
              {
                //Check if result if not it´s a Bin-file
                if (CheckResultXMLFile(importZipFile.GetInputStream(importZipEntry), ref newProcLog))
                {
                  resultXmlFile = importZipEntry;
                  newProcLog.ResultXmlFound = true;
                }
                else
                {
                  //Bin file, add to list
                  binFiles.Add(importZipEntry);
                }
              }
            }
            else //Extension not XML
            {
              if (GetFileName(importZipEntry.Name).ToUpper() == _restOptions.ChecksumFileName.ToUpper())
              {
                checksumFile = importZipEntry;
              }
              else
              {
                //File is bin file
                binFiles.Add(importZipEntry);
              }
            }
          }

          //All files collected

          //Check bin files and create hash
          if (binFiles.Count > 0)
          {
            newProcLog.BinFilesFound = true;
            newProcLog.BinFilesCount = binFiles.Count;

            //Generate Checksum and compare with checksum.txt
            BinaryFileSigner bfs = new BinaryFileSigner();
            Byte[]? inbuf = null;

            binFiles.Sort((a, b) => string.Compare(a.Name, b.Name));

            foreach (ZipEntry zipEntrybinFile in binFiles)
            {
              inbuf = null;
              binFileStream = importZipFile.GetInputStream(zipEntrybinFile);

              inbuf = new byte[(int)zipEntrybinFile.Size];
              binFileStream.Read(inbuf, 0, (int)zipEntrybinFile.Size);
              bfs.AddFiletoHash(inbuf);
              binFileStream.Close();
              binFileStream.Dispose();
            }

            Byte[]? binaryHash = null;
            binaryHash = bfs.GetByteHash();

            inbuf = null;

            //Open checksum.txt
            if (checksumFile != null)
            {
              checksumstream = importZipFile.GetInputStream(checksumFile);
              inbuf = new byte[(int)checksumFile.Size];
              checksumstream.Read(inbuf, 0, (int)checksumFile.Size);

              checksumstream.Close();
              checksumstream.Dispose();
            }

            if ((inbuf != null) && binaryHash.SequenceEqual(inbuf))
            {
              checksumIdentical = true;
              newProcLog.ChecksumCorrect = true;
            }
          }

          if ((resultXmlFile != null && newProcLog.SignatureCorrect) &&
              (((binFiles.Count > 0 && checksumIdentical) || binFiles.Count == 0)))
          {
            using (var scope = new TransactionScope())
            {
              //Send XML to WCF
              sreader = new StreamReader(importZipFile.GetInputStream(resultXmlFile));

              if (OnRestorePart != null)
                OnRestorePart(this,
                  new RestorePartDataEventArgs(_systemKey, resultXmlFile.Name, sreader.ReadToEnd(), _restOptions));
              sreader.Close();
              sreader.Dispose();

              //Send Binary Data to WCF if available
              if (binFiles.Count > 0)
              {
                foreach (var binFile in binFiles)
                {
                  if (binFile.IsDirectory == false)
                  {
                    binStream = importZipFile.GetInputStream(binFile);
                    var binarray = new byte[(int)binFile.Size];
                    binStream.Read(binarray, 0, (int)binFile.Size);
                    binStream.Close();
                    binStream.Dispose();

                    if (OnRestoreBinary != null)
                      OnRestoreBinary(this,
                        new RestoreBinaryDataEventArgs(_systemKey, ExtractGuidfromFilename(binFile.Name), binarray,
                          _restOptions));
                  }
                }
              }

              scope.Complete();
              newProcLog.ImportSuccessfull = true;
              _workers?.ReportProgress(0);
            }
          }
        }
      }
      //catch (FaultException<ArgumentFault> ex)
      //{
      //  newProcLog.ImportSuccessfull = false;
      //  newProcLog.ExceptionOccured = true;
      //  newProcLog.ExceptionMessage = ex.Detail.Message;

      //  if (OnErrorOccurred != null)
      //    OnErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_FilePath + newProcLog.Path + NEW_LINE, ex)));

      //  HasErrorOccurred = true;
      //}
      //catch (FaultException<ArchivingExecutionFault> ex)
      //{
      //  newProcLog.ImportSuccessfull = false;
      //  newProcLog.ExceptionOccured = true;

      //  //Check specific error messages
      //  if (ex.Detail.ErrorNo == ERROR_PARSING_DOCUMENT)
      //    newProcLog.ExceptionMessage = Localization.Resources.Error_Parsing_Document;
      //  else if (ex.Detail.ErrorNo == ERROR_DATA_EXISTS)
      //    newProcLog.ExceptionMessage = Localization.Resources.Error_DataEx;
      //  else if (ex.Detail.ErrorNo == ERROR_BLOB_FAILURE)
      //    newProcLog.ExceptionMessage = Localization.Resources.Error_Blob_Failure;
      //  else
      //    newProcLog.ExceptionMessage = ex.Detail.Message;

      //  if (ex.Detail.Message != null)
      //  {
      //    if (OnErrorOccurred != null)
      //      OnErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_FilePath + newProcLog.Path + NEW_LINE + ex.Detail.Message)));
      //  }
      //  else
      //  {
      //    if (OnErrorOccurred != null)
      //      OnErrorOccurred(this, null);

      //  }

      //  HasErrorOccurred = true;
      //}
      catch (Exception ex)
      {
        newProcLog.ImportSuccessfull = false;
        newProcLog.ExceptionOccured = true;
        newProcLog.ExceptionMessage = ex.Message;
        if (OnErrorOccurred != null)
          OnErrorOccurred(this,
            new ErrorOccurredAventArgs<Exception>(
              new Exception(Localization.Resources.Error_FilePath + newProcLog.Path + NEW_LINE, ex)));
        HasErrorOccurred = true;
      }
      finally
      {
        if (sreader != null)
          sreader.Dispose();
        if (binFileStream != null)
          binFileStream.Dispose();
        if (checksumstream != null)
          checksumstream.Dispose();
        if (binStream != null)
          binStream.Dispose();
        if (mfile != null)
          mfile.Dispose();

        ProcessLogs.Add(newProcLog);
        _workers?.ReportProgress(0);
      }
    }

    /// <summary>
    /// Process a zip file
    /// Check for valid Archive Importr zip file, Check signature, get binary files, submit to WCF Service for Import
    /// </summary>
    /// <param name="file">File to process</param>
    private void ProcessZipFile(FileInfo file)
    {
      if (_workers.CancellationPending)
        return;

      var profiler = new Profiler($"ProcessZipFile: {file.Name}");

      // Process as Zip-file
      // Check if it is a ArchiveExport Zip-file
      // Send data to WCF-Services
      ZipEntry? resultXmlFile = null;
      List<ZipEntry> binFiles = new List<ZipEntry>();
      ZipEntry? checksumFile = null;
      bool checksumIdentical = false;

      Stream? binFileStream = null;
      Stream? checksumstream = null;
      Stream? binStream = null;
      StreamReader? sreader = null;

      var newProcLog = new ProcessLog
      {
        Path = file.FullName
      };


      try
      {
        using (var importZipFile = new ZipFile(File.OpenRead(file.FullName)))
        {
          profiler.Start("Add files to zip");

          foreach (ZipEntry importZipEntry in importZipFile)
          {
            if (importZipEntry.IsDirectory)
              continue;

            //Iterate flat through the Zip file, ignore folder system
            //Meta check, checksum, Result, others Bin
            if (importZipEntry.Name.ToUpper().Contains(EXTENSION_XML))
            {
              if (importZipEntry.Name.ToUpper().EndsWith(META_EXTENSION) || importZipEntry.Name.ToUpper() == _restOptions.MetaFileName.ToUpper())
              {
                //Meta file --> Ignore
              }
              else
              {
                //Check if result if not it´s a Bin-file
                if (CheckResultXMLFile(importZipFile.GetInputStream(importZipEntry), ref newProcLog))
                {
                  resultXmlFile = importZipEntry;
                  newProcLog.ResultXmlFound = true;
                }
                else
                {
                  //Bin file, add to list
                  binFiles.Add(importZipEntry);
                }
              }
            }
            else //Extension not XML
            {
              if (GetFileName(importZipEntry.Name).ToUpper() == _restOptions.ChecksumFileName.ToUpper())
              {
                checksumFile = importZipEntry;
              }
              else
              {
                //File is bin file
                binFiles.Add(importZipEntry);
              }
            }
          }

          profiler.Stop("Add files to zip");

          //All files collected

          //Check bin files and create hash
          if (binFiles.Count > 0)
          {
            profiler.Start("CreateHash");
            newProcLog.BinFilesFound = true;
            newProcLog.BinFilesCount = binFiles.Count;

            //Generate Checksum and compare with checksum.txt
            BinaryFileSigner bfs = new BinaryFileSigner();
            Byte[]? inbuf = null;

            binFiles.Sort((a, b) => string.Compare(a.Name, b.Name));

            foreach (ZipEntry zipEntrybinFile in binFiles)
            {
              inbuf = null;
              binFileStream = importZipFile.GetInputStream(zipEntrybinFile);

              inbuf = new byte[(int)zipEntrybinFile.Size];
              binFileStream.Read(inbuf, 0, (int)zipEntrybinFile.Size);
              bfs.AddFiletoHash(inbuf);
              binFileStream.Close();
              binFileStream.Dispose();
            }
            Byte[]? binaryHash = null;
            binaryHash = bfs.GetByteHash();

            inbuf = null;

            //Open checksum.txt
            if (checksumFile != null)
            {
              checksumstream = importZipFile.GetInputStream(checksumFile);
              inbuf = new byte[(int)checksumFile.Size];
              checksumstream.Read(inbuf, 0, (int)checksumFile.Size);

              checksumstream.Close();
              checksumstream.Dispose();
            }

            if ((inbuf != null) && binaryHash.SequenceEqual(inbuf))
            {
              checksumIdentical = true;
              newProcLog.ChecksumCorrect = true;
            }

            profiler.Stop("CreateHash");
          }

          if ((resultXmlFile != null && newProcLog.SignatureCorrect) && (((binFiles.Count > 0 && checksumIdentical) || binFiles.Count == 0)))
          {
            using (var scope = new TransactionScope())
            {
              //Send XML to WCF
              sreader = new StreamReader(importZipFile.GetInputStream(resultXmlFile));
              profiler.Start("OnRestorePart");

              OnRestorePart?.Invoke(this, new RestorePartDataEventArgs(_systemKey, resultXmlFile.Name, sreader.ReadToEnd(), _restOptions));

              profiler.Stop("OnRestorePart");

              sreader.Close();
              sreader.Dispose();

              //Send Binary Data to WCF if available
              if (binFiles.Count > 0)
              {
                profiler.AddMessage(String.Format("Binary files count: {0}", binFiles.Count));
                profiler.Start("OnRestoreBinary");
                foreach (var binFile in binFiles)
                {
                  if (binFile.IsDirectory == false)
                  {
                    binStream = importZipFile.GetInputStream(binFile);
                    var binArray = new byte[(int)binFile.Size];
                    binStream.Read(binArray, 0, (int)binFile.Size);
                    binStream.Close();
                    binStream.Dispose();

                    OnRestoreBinary?.Invoke(this, new RestoreBinaryDataEventArgs(_systemKey, ExtractGuidfromFilename(binFile.Name), binArray, _restOptions));
                  }
                }
                profiler.Stop("OnRestoreBinary");
              }

              scope.Complete();
              newProcLog.ImportSuccessfull = true;
              _workers?.ReportProgress(0);
            }
          }
        }
      }
      //catch (FaultException<ArgumentFault> ex)
      //{
      //  newProcLog.ImportSuccessfull = false;
      //  newProcLog.ExceptionOccured = true;
      //  newProcLog.ExceptionMessage = ex.Detail.Message;

      //  if (OnErrorOccurred != null)
      //    OnErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_FilePath + newProcLog.Path + NEW_LINE, ex)));

      //  HasErrorOccurred = true;
      //}
      //catch (FaultException<ArchivingExecutionFault> ex)
      //{
      //  newProcLog.ImportSuccessfull = false;
      //  newProcLog.ExceptionOccured = true;

      //  //Check specific error messages
      //  if (ex.Detail.ErrorNo == ERROR_PARSING_DOCUMENT)
      //    newProcLog.ExceptionMessage = Localization.Resources.Error_Parsing_Document;
      //  else if (ex.Detail.ErrorNo == ERROR_DATA_EXISTS)
      //    newProcLog.ExceptionMessage = Localization.Resources.Error_DataEx;
      //  else if (ex.Detail.ErrorNo == ERROR_BLOB_FAILURE)
      //    newProcLog.ExceptionMessage = Localization.Resources.Error_Blob_Failure;
      //  else
      //    newProcLog.ExceptionMessage = ex.Detail.Message;

      //  if (ex.Detail.Message != null)
      //  {
      //    if (OnErrorOccurred != null)
      //      OnErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_FilePath + newProcLog.Path + NEW_LINE + ex.Detail.Message)));
      //  }
      //  else
      //  {
      //    if (OnErrorOccurred != null)
      //      OnErrorOccurred(this, null);

      //  }

      //  HasErrorOccurred = true;
      //}
      catch (Exception ex)
      {
        newProcLog.ImportSuccessfull = false;
        newProcLog.ExceptionOccured = true;
        newProcLog.ExceptionMessage = ex.Message;
        OnErrorOccurred?.Invoke(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_FilePath + newProcLog.Path + NEW_LINE, ex)));
        HasErrorOccurred = true;
      }
      finally
      {
        profiler.Start("Finally");

        if (sreader != null)
          sreader.Dispose();
        if (binFileStream != null)
          binFileStream.Dispose();
        if (checksumstream != null)
          checksumstream.Dispose();
        if (binStream != null)
          binStream.Dispose();

        ProcessLogs.Add(newProcLog);
        PostSingleFileProcessing(newProcLog);
        _workers?.ReportProgress(0);

        profiler.Stop("Finally");

        EventTracer.Debug(TRACE_CATEGORY, profiler.ToString());
      }
    }


    /// <summary>
    /// Validate if the file is a Result.xml
    /// </summary>
    /// <param name="file">FileInfo file to validate</param>
    /// <param name="procLog">prcoessLog for updating the status</param>
    /// <returns>true if it is a valid Result.xml</returns>
    private bool CheckResultXMLFile(FileInfo file, ref ProcessLog procLog)
    {
      //Validate if the file is a Result or a Meta file
      XmlDocument doc = new XmlDocument();

      try
      {
        doc.Load(file.FullName);
      }
      catch (XmlException)
      {
        // File ist not a valid xml file and will be processed as a binary file
        return false;
      }

      var root = doc.DocumentElement;

      if (root is { Name: XMLTAG_ARCHIVE_EXPORT })
      {
        //File is Result Data file
        procLog.ResultXmlFound = true;

        XmlNodeList nodes = root.SelectNodes(XMLTAG_SIGNATURE);
        if (nodes != null && nodes.Count > 0)
        {
          _signature = nodes[0].InnerText;
          //Remove the Signature Node form XML
          root.RemoveChild(nodes[0]);

          //Create HashCode of XML-file and Compare with Signature in XML file
          string newHash = XmlDocumentSigner.Get(doc);

          if (newHash == _signature)
          {
            procLog.SignatureCorrect = true;
            return true;
          }
          procLog.SignatureCorrect = false;
          return true;
        }

        //NO Signature found
        procLog.SignatureCorrect = false;

        return true;
      }

      return false;
    }

    /// <summary>
    /// Validate if the file is a Result.xml
    /// </summary>
    /// <param name="file">filestream to validate</param>
    /// <param name="procLog">prcoessLog for updating the status</param>
    /// <returns>true if it is a valid Result.xml</returns>
    private bool CheckResultXMLFile(Stream file, ref ProcessLog procLog)
    {
      //Validate if the file is a Result or a Meta file
      var doc = new XmlDocument();

      try
      {
        doc.Load(file);
      }
      catch (XmlException)
      {
        // File ist not a valid xml file and will be processed as a binary file
        return false;
      }

      var root = doc.DocumentElement;

      if (root != null && root.Name == XMLTAG_ARCHIVE_EXPORT)
      {
        //File is Result Data file
        procLog.ResultXmlFound = true;

        XmlNodeList nodes = root.SelectNodes(XMLTAG_SIGNATURE);
        if (nodes != null && nodes.Count > 0)
        {
          _signature = nodes[0].InnerText;
          //Remove the Signature Node form XML
          root.RemoveChild(nodes[0]);

          string newHash = XmlDocumentSigner.Get(doc);
          if (newHash == _signature)
          {
            procLog.SignatureCorrect = true;
            return true;
          }
          procLog.SignatureCorrect = false;
          return true;
        }

        //NO Signature found
        procLog.SignatureCorrect = false;
        return true;
      }

      return false;
    }

    /// <summary>
    /// Delete a complete folder
    /// </summary>
    /// <param name="path">path to delete</param>
    /// <returns>true if successfully</returns>
    private bool DeleteFolder(string path)
    {
      //Deletes the complete folder
      try
      {
        DirectoryInfo dI = new DirectoryInfo(path);
        if (dI.Exists)
        {
          dI.Delete(true);
          return true;
        }
      }
      catch (IOException ex)
      {
        return false;
      }
      catch (System.Security.SecurityException)
      {
        return false;
      }
      catch (Exception)
      {
        return false;
      }

      return false;
    }

    /// <summary>
    /// Check if in the ImportPath are MultipleFiles selected
    /// </summary>
    /// <param name="path">Path to check</param>
    /// <returns>true if multiple files selected</returns>
    private bool CheckMultipleFilesSelected(string path)
    {
      if (path.Contains("|"))
      {
        return true;
      }

      return false;
    }

    /// <summary>
    /// Splits the specified input string into the user and domain definition.
    /// </summary>
    /// <param name="input">Input string containing the user and maybe the 
    /// domain separated by a backslash. (e.g. "DOMAIN\myuser")</param>
    /// <param name="user">Output argument containing the user.</param>
    /// <param name="domain">Output string containg the domain if specified; otherwise <see cref="DEFAULT_DOMAIN"/>.</param>
    private static void SplitUserAndDomain(string input, out string user, out string domain)
    {
      if (input == null)
        throw new ArgumentNullException("input");

      if (input.Contains(DEVIDER_USERDOMAIN))
      {
        string[] userinfo = input.Split(DEVIDER_USERDOMAIN.ToCharArray());
        domain = userinfo[0];
        user = userinfo[1];
      }
      else
      {
        user = input;
        domain = DEFAULT_DOMAIN;
      }
    }

    /// <summary>
    /// Get the file from the production.archive WebService
    /// </summary>
    /// <param name="url">URL of the production.archive WebService</param>
    /// <param name="archive">Name of the archive</param>
    /// <param name="docid">DocID to get</param>
    /// <returns>MemoryStream of the file</returns>
    private byte[]? GetFilefromUrl(string url, string archive, string docid, ref string compId)
    {
      try
      {
        byte[] result;
        byte[] buffer = new byte[4096];

        WebRequest wr = WebRequest.Create(String.Format(url, archive, docid));

        //Disable caching
        HttpRequestCachePolicy noCachePolicy = new HttpRequestCachePolicy(HttpRequestCacheLevel.NoCacheNoStore);
        wr.CachePolicy = noCachePolicy;

        using (WebResponse response = wr.GetResponse())
        {
          compId = response.Headers["X-compId"];
          using (Stream responseStream = response.GetResponseStream())
          {
            using (MemoryStream memoryStream = new MemoryStream())
            {
              int count = 0;
              do
              {
                if (responseStream != null)
                {
                  count = responseStream.Read(buffer, 0, buffer.Length);
                  memoryStream.Write(buffer, 0, count);
                }

              } while (count != 0);

              result = memoryStream.ToArray();
            }
          }
        }
        return result;

      }
      catch (Exception ex)
      {
        OnErrorOccurred?.Invoke(this, new ErrorOccurredAventArgs<Exception>(docid, new Exception(String.Format(Localization.Resources.Error_NoFileFromIxar, docid) + NEW_LINE, ex)));
        OnDisplayErrorOccurred?.Invoke(this, new ErrorOccurredAventArgs<Exception>(docid, new Exception(String.Format(Localization.Resources.Error_NoFileFromIxar, docid) + NEW_LINE, ex)));
        return null;
      }
    }

    #endregion Private Methods

    #region Public Methods

    /// <summary>
    /// Process a single zip file
    /// </summary>
    /// <param name="filePath"></param>
    public void ProcessSingleZipFile(string filePath)
    {
      if ((_restOptions.AbortOnError && HasErrorOccurred == false) || _restOptions.AbortOnError == false)
      {
        try
        {
          FileInfo fI = new FileInfo(filePath);

          ProcessZipFile(fI);
        }
        catch (Exception ex)
        {
          if (OnErrorOccurred != null)
            OnErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_FilePath + filePath + NEW_LINE, ex)));
          if (OnDisplayErrorOccurred != null)
            OnDisplayErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_FilePath + filePath + NEW_LINE, ex)));
          HasErrorOccurred = true;

        }
      }
    }

    /// <summary>
    /// Restore from ProductionArchive
    /// </summary>
    public void StartProductionArchiveThread()
    {
      _threadCulture = Thread.CurrentThread.CurrentUICulture.ToString();

      _workers = new BackgroundWorker();
      _workers.WorkerReportsProgress = true;
      _workers.WorkerSupportsCancellation = true;
      _workers.DoWork += (ProductionArchiveWorkers_DoWork);
      _workers.RunWorkerCompleted += (ProductionArchiveWorkers_RunWorkerCompleted);
      _workers.ProgressChanged += (ProductionArchiveWorkers_ProgressChanged);
      _workers.RunWorkerAsync();

      if (OnThreadStarted != null)
        OnThreadStarted(this, null);
    }

    /// <summary>
    /// Starts the Background worker thread
    /// </summary>
    public void StartThread()
    {
      //Check if ProcessedPath starts with ImportPath
      if (_restOptions.ProcessedPath.StartsWith(_restOptions.ImportPath, StringComparison.OrdinalIgnoreCase))
      {
        throw new Exception(Localization.Resources.Error_ProcessedPathPartofImportPath);
      }

      _threadCulture = Thread.CurrentThread.CurrentUICulture.ToString();

      _workers = new BackgroundWorker();
      _workers.WorkerReportsProgress = true;
      _workers.WorkerSupportsCancellation = true;
      _workers.DoWork += (Workers_DoWork);
      _workers.RunWorkerCompleted += (Workers_RunWorkerCompleted);
      _workers.ProgressChanged += (Workers_ProgressChanged);
      _workers.RunWorkerAsync();

      if (OnThreadStarted != null)
        OnThreadStarted(this, null);
    }

    /// <summary>
    /// Stops the running thread
    /// </summary>
    public void StopThread()
    {
      _workers.CancelAsync();
    }

    /// <summary>
    /// Scan the root directory for importable files
    /// </summary>
    /// <param name="startDirectory">Path to the start directory</param>
    public void ScanRootDirectory(string startDirectory)
    {

      if (_workers.CancellationPending)
        return;

      if ((_restOptions.AbortOnError && HasErrorOccurred == false) || _restOptions.AbortOnError == false)
      {
        try
        {
          DirectoryInfo dI = new DirectoryInfo(startDirectory);

          foreach (var dir in dI.GetDirectories())
          {
            ScanDir(dir);
          }

          if (_workers.CancellationPending)
            return;

          //Process the currect directory
          switch (CheckZipOrXml(dI))
          {
            case 0:
              //Nothing to Process
              break;
            case 1:
              //XML to Process
              ProcessXMLDir(dI);
              break;
            case 2:
              //Zip to Process
              ProcessZIPDir(dI);
              break;
          }
        }
        catch (Exception ex)
        {
          if (OnErrorOccurred != null)
            OnErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_FilePath + startDirectory + NEW_LINE, ex)));
          if (OnDisplayErrorOccurred != null)
            OnDisplayErrorOccurred(this, new ErrorOccurredAventArgs<Exception>(new Exception(Localization.Resources.Error_FilePath + startDirectory + NEW_LINE, ex)));
          HasErrorOccurred = true;
        }
      }
      else
      {
        _workers.CancelAsync();
      }
    }

    /// <summary>
    /// Delete a Single zip file
    /// </summary>
    /// <param name="fileName">fullpath to the file to delete</param>
    /// <returns>true if delete successfully</returns>
    public bool DeleteZipFile(string fileName)
    {
      //Deletes a single Zip-File  
      try
      {
        FileInfo file = new FileInfo(fileName);
        if (file.Exists && !file.IsReadOnly)
        {
          file.Delete();
          return true;
        }
      }
      catch (Exception)
      {
        return false;

      }

      return false;

    }

    /// <summary>
    /// Executes the production archive restore process.
    /// </summary>
    public void ExecuteProductionArchiveRestore()
    {
      var lastDocId = String.Empty;

      try
      {
        foreach (var docId in _listDocId)
        {
          lastDocId = docId;

          // Get the file from production archive.
          var compId = String.Empty;
          var file = GetFilefromUrl(_ixarRestorePoint, _ixarArchiveName, docId, ref compId);

          if (file != null)
          {
            switch (Path.GetExtension(compId)?.ToUpper())
            {
              case EXTENSION_ZIP:
                ProcessZipFile(file, docId);
                break;

              case EXTENSION_XML:
                ProcessXmlPartFile(file, docId, compId);
                break;

              default:
                OnErrorOccurred?.Invoke(this, new ErrorOccurredAventArgs<Exception>(docId, new Exception(Localization.Resources.Error_FileTypeNotSupported)));
                OnDisplayErrorOccurred?.Invoke(this, new ErrorOccurredAventArgs<Exception>(docId, new Exception(Localization.Resources.Error_FileTypeNotSupported)));
                break;
            }
          }
        }
      }
      catch (Exception ex)
      {
        OnErrorOccurred?.Invoke(this, new ErrorOccurredAventArgs<Exception>(lastDocId, ex));
        OnDisplayErrorOccurred?.Invoke(this, new ErrorOccurredAventArgs<Exception>(lastDocId, ex));
      }
    }

    #endregion Public Methods
  }
}
