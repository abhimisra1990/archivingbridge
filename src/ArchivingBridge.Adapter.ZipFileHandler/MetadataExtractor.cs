#region Using Directives

using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO.Compression;
using System.Text;
using System.Xml;
using ArchivingBridge.Adapter.RestoreHandler;
using ArchivingBridge.Adapter.RestoreHandler.DataContracts;
using ArchivingBridge.Contracts.Model.Configuration;

#if BundlingWithService
  using System.Security.AccessControl;
  using Bosch.OpCon.MES.ArchivingControl;
  using Bosch.OpCon.MES.ArchivingControl.Configuration;
  using Bosch.OpCon.MES.ArchivingControl.Contract;
#endif //BundlingWithService

#endregion Using Directives

namespace ArchivingBridge.Adapter.ZipFileHandler
{
  /// <summary>
  /// Class <see cref="MetadataExtractor"/> implements an extractor for quality data zip files.
  /// </summary>
  public class MetadataExtractor
  {
    #region Private Var(s)

    private IxarAttributes _ixarAttributes;
    private List<string> _listCreatedDirectories;
    private Dictionary<string, ArchivingItem> _archivingItems;
    private List<string> _filesWithDuplicateNames;
    private List<Tuple<ZipMetadata, bool>> _bundledZipMetaDataList;
    private long _numberOfCreatedDirectories;
    private long _countArchives;
    private ulong _countCacheFiles;
    private int _bundleSize;
    private Stopwatch _stopWatch;
    private static string _qualityDataDirectory = string.Empty;
    private static string _ciInputShare = string.Empty;

    private static readonly object InternalLock = new object();

    private readonly InternalLogWriter _printer;

    #endregion Private Var(s)

    #region Constants

    private const string ConfigFileNameIxattr = "./config/IXATTR.Settings.xml";

    private const string BundleSize = "Bundle.Size";
    private const string BundleDatabasetable = "Bundle.DatabaseTable";

    private const string AttrUniquepartId = "UNIQUEPART_ID";

    private const string AttrProduct = "PRODUCT";
    private const string AttrPackageId = "PACKAGE_ID";
    private const string AttrOrderId = "ORDER_ID";
    private const string AttrPartAttribute = "PART_ATTRIBUTE";
    private const string AttrTypeNumber = "TYPE_NUMBER";
    private const string AttrTypeVariant = "TYPE_VARIANT";
    private const string AttrBatch = "BATCH";
    private const string AttrSerialNumber = "SERIAL_NUMBER";
    private const string AttrSerialNumberDateUtc = "SERIAL_NUMBER_DATE_UTC";
    private const string AttrLastKnownProcNo = "LASTKNOWN_PROC_NO";
    private const string AttrLastKnownLocation = "LASTKNOWNLOCATION";
    private const string AttrPartClass = "PART_CLASS";
    private const string AttrRelease = "RELEASE";
    private const string AttrResultDateUtc = "RESULT_DATE_UTC";
    private const string AttrPackagingResultDateUtc = "PACKAGING_RESULT_DATE_UTC";
    private const string AttrResultState = "RESULT_STATE";

    private const string SettingsKeyIxattrDatabaselink = "IXATTR.DATABASETABLENAME";
    private const string SettingsKeyIxattrDocformat = "IXATTR.DOCFORMAT";
    private const string SettingsKeyIxattrArchdate = "IXATTR.ARCHDATE";
    private const string SettingsKeyIxattrDocid = "IXATTR.DOCID";
    private const string SettingsKeyIxattrArchivid = "IXATTR.ARCHIVID";
    private const string SettingsKeyIxattrDatetimeformat = "IXATTR.DATETIMEFORMAT";

    private const string SettingsKeyIxarCiProdArchiveTimeOutMinutes = "Ixar.CiProdArchiveTimeOutMinutes";
    private const string SettingsKeyIxarVerifyArchiveFiles = "Ixar.VerifyArchiveFiles";
    private const string SettingsKeyIxarExportSystemKey = "Ixar.ExportSystemKey";
    private const string SettingsKeyIxarRestorePoint = "Ixar.RestorePoint";
    private const string SettingsKeyIxarArchiveName = "Ixar.ArchiveName";
    //private const string SettingsKeyIxarTableNameTOpcon = "Ixar.TableNameTOpcon";
    private const string SettingsKeyIxarTableNameUniquePartsParse = "Ixar.TableNameUniquePartsParse";
    //private const string SettingsKeyIxarUniquePartsParseAddHours = "Ixar.UniquePartsParseAddHours";
    private const string SettingsKeyIxarConnectionString = "Ixar.ConnectionString";
    private const string SettingsKeyIxarTempDir = "Ixar.TempDir";

    private const string SettingsKeyCommandsDoctype = "COMMANDS.DOCTYPE";
    private const string SettingsKeyCommandsRetentionPeriod = "COMMANDS.RETENTION_PERIOD";
    private const string SettingsKeyCommandsArchivid = "COMMANDS.ARCHIVID";

    private const string SettingsKeyQddSource = "QualityDataDirectory.Source";
    private const string SettingsKeyQddSourceCache = "QualityDataDirectory.SourceCache";
    private const string SettingsKeyQddDestination = "QualityDataDirectory.Destination";
    private const string SettingsKeyQddDestinationRawdataSuccessful = "QualityDataDirectory.Destination.RawData.Successful";
    private const string SettingsKeyQddDestinationRawdataFailed = "QualityDataDirectory.Destination.RawData.Failed";
    private const string SettingsKeyQddCiInputShare = "QualityDataDirectory.CiInputShare";
    private const string SettingsKeyQddDestinationCiProcessSuccessful = "QualityDataDirectory.Destination.CiProcess.Successful";
    private const string SettingsKeyQddDestinationCiProcessFailed = "QualityDataDirectory.Destination.CiProcess.Failed";

    private const string TestFName = "QdeTestFile1.tst";
    private const string TempArchiveFolder = "QdZipParserTempFolder";
    private const string LogSource = "QDE.ArchivingProcess";
    private const string ProcessedDir = "Processed";
    private const int MaxProcesses = 2;
    private const string ViewNameTNexeed = "V_NEXEED_ARC";

    private const string SettingsKeyLogDirectory = "Log.ExtractionResultDirectory";
    private const string SettingsKeyLogNamePrefix = "Log.ExtractionResultNamePrefix";

#if BundlingWithService
    // For Bundling with ArchivingService
    private static readonly string IxarArchiveTempPath = AppSettings.GetValue<string>("IxarArchiveTempFolder", "T");
    private static readonly int ArchivingOptionsZipBundlesMaxCount = AppSettings.GetValue<int>("ZipBundlesMaxCount");
    private static readonly int ArchivingOptionsZipBundlesMaxSize = AppSettings.GetValue<int>("ZipBundlesMaxSize");
    private static readonly string ArchivingOptionsZipBundlesTempPath = AppSettings.GetValue<string>("ZipBundlesTempPath");
  
    private static readonly string BundlingSystemName = AppSettings.GetValue<string>("BundlingSystemName");
#endif //BundlingWithService

    //private const string SettingsKeyQualityDataDirectory = "QualityDataDirectory.Source";

    #endregion Constants

    #region Properties

    ///// <summary>
    ///// Gets or sets the current configuration.
    ///// </summary>
    //public static ConfigurationProvider Configuration => ConfigurationProvider.Instance;

    ///// <summary>
    ///// Gets or sets the archiving processes per data system.
    ///// </summary>
    ///// <remarks>
    ///// The <see cref="Dictionary{TKey,TValue}"/>'s key represents the data system key where 
    ///// the value is the list of all current archiving processes for the respective data system.
    ///// </remarks>
    //private static Dictionary<string, BlockingCollection<ArchivingProcess>> ProcessesList { get; } = new Dictionary<string, BlockingCollection<ArchivingProcess>>();

    ///// <summary>
    ///// Gets or sets the history (e.g. the status progression) to the archiving processes per data system.
    ///// </summary>
    ///// <remarks>
    ///// The <see cref="Dictionary{TKey,TValue}"/>'s key represents the data system key where 
    ///// the value is the list of all current archiving history elements (active and completed) 
    ///// for the respective data system.
    ///// </remarks>
    //private static Dictionary<string, List<ArchivingHistoryElement>> ProcessesHistory { get; } = new Dictionary<string, List<ArchivingHistoryElement>>();

    #endregion Properties

    #region Constructor(s)

    public MetadataExtractor(ModuleConfig moduleConfig)
    {

    }

    /// <summary>Initializes a new instance of the <see cref="MetadataExtractor"/> class.</summary>
    /// <param name="dictConfigData">The dictionary configuration data.</param>
    /// <exception cref="MetadataExtractor">The directory {qualityDataDirectory}</exception>
    public MetadataExtractor(Dictionary<string, string> dictConfigData)
    {
      InternalLogWriter.LogInstance.WriteLine();
      InternalLogWriter.LogInstance.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss zzz"));

      _qualityDataDirectory = dictConfigData[SettingsKeyQddSource];
      if (!Directory.Exists(_qualityDataDirectory))
        throw new ArgumentException($"The directory {_qualityDataDirectory} for the key {SettingsKeyQddSource} does not exist!");

      //if (new List<string>(Directory.EnumerateFiles(_qualityDataDirectory)).Count == 0)
      //  throw new ArgumentException($"The directory {_qualityDataDirectory} for the key {SettingsKeyQualityDataDirectory} is empty.");

      var qualityDataDestDirectory = dictConfigData[SettingsKeyQddDestination];
      if (!Directory.Exists(qualityDataDestDirectory))
        throw new ArgumentException($"The directory {qualityDataDestDirectory} for the key {SettingsKeyQddDestination} does not exist!");

      if (!CanWriteToPath(qualityDataDestDirectory))
        throw new ArgumentException($"The directory {qualityDataDestDirectory} for the key {SettingsKeyQddDestination} does not allow write access.");

      _ciInputShare = dictConfigData[SettingsKeyQddCiInputShare];
      if (!Directory.Exists(_ciInputShare))
        throw new ArgumentException($"The directory {_ciInputShare} for the key {SettingsKeyQddCiInputShare} does not exist or access is denied!");

      if (!CanWriteToPath(_ciInputShare))
        throw new ArgumentException($"The directory {_ciInputShare} for the key {SettingsKeyQddCiInputShare} does not allow write access.");

      _ixarAttributes = new IxarAttributes(dictConfigData);
      _listCreatedDirectories = new List<string>();

      _bundleSize = int.Parse(_ixarAttributes.GetSettings(BundleSize));

      _archivingItems = new Dictionary<string, ArchivingItem>();

      _filesWithDuplicateNames = new List<string>();

      _bundledZipMetaDataList = new List<Tuple<ZipMetadata, bool>>();

      _printer = new InternalLogWriter(false);
      _printer.SetLogFilePath(dictConfigData[SettingsKeyLogDirectory]);
      _printer.SetLogFileNamePrefix(dictConfigData[SettingsKeyLogNamePrefix]);
      _printer.WriteLogFNameInfoToConsole("results");
      _printer.WriteLine();
      _printer.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss zzz"));
    }

    #endregion Constructor(s)

    #region Public Methods

    /// <summary>Extracts the specified directory path.</summary>
    /// <param name="directoryPath">The directory path.</param>
    public void Extract(string directoryPath)
    {
      InternalLogWriter.LogInstance.WriteLine("Step 1: Extraction started:");

      // Performance measurements
      //var threadMeasure = new Thread(MeasureThroughput);
      _countArchives = 0;
      //threadMeasure.Start();

      _stopWatch = new Stopwatch();
      _stopWatch.Start();
      var cachePath = _ixarAttributes.GetSettings(SettingsKeyQddSourceCache);

      InternalLogWriter.LogInstance.WriteLine("Step 2: Start to move files to cache.");

      InternalLogWriter.LogInstance.WriteLine($"Start to move files from \"{directoryPath}\" to cache path \"{cachePath}\".");

      if (!Directory.Exists(cachePath))
        Directory.CreateDirectory(cachePath);
      _countCacheFiles = 0;
      MoveToCache(directoryPath, cachePath);

      InternalLogWriter.LogInstance.WriteLine("Step 3: Finished moving files to cache.");

      InternalLogWriter.LogInstance.WriteLine("Finished moving files to cache.");

      //ImportWithServiceBaseMethods(directoryPath);
      ExtractRecursive(cachePath);

      //short.TryParse(_ixarAttributes.GetSettings(SettingsKeyIxarUniquePartsParseAddHours), out var hoursAddUpp);

      var ciProdArchiveAccessor = new CiProdArchiveHandler(_ixarAttributes.GetSettings(SettingsKeyIxarConnectionString))
      {
        IxarRestorePoint = _ixarAttributes.GetSettings(SettingsKeyIxarRestorePoint),
        IxarArchiveName = _ixarAttributes.GetSettings(SettingsKeyIxarArchiveName),
        TableNameUniquePartsParse = _ixarAttributes.GetSettings(SettingsKeyIxarTableNameUniquePartsParse),
        TableNameTOpcon = ViewNameTNexeed,
        DateTimeFormat = _ixarAttributes.GetSettings(SettingsKeyIxattrDatetimeformat) /*,
        HoursAddUniquePartParse = hoursAddUpp */
      };

      //if (!ArchiveProcessSuccessfullyFinished(ciProdArchiveAccessor))
      //{
      //  InternalLogWriter.LogInstance.WriteLine("Not all parts could be archived.");
      //}
      //else
      //{
      //  InternalLogWriter.LogInstance.WriteLine("Archiving process successfully finished.");
      //}

      if (_ixarAttributes.GetSettings(SettingsKeyIxarVerifyArchiveFiles).ToUpper() == "TRUE")
        VerifyArchiveFiles(ciProdArchiveAccessor);
      _stopWatch.Stop();

      Thread.Sleep(250);
      LogMeasurement();

      InternalLogWriter.LogInstance.WriteLine("Step 7: Extraction finished.");

      _countArchives = 0;
    }

    /// <summary>Extracts the files</summary>
    public void Extract()
    {
      InternalLogWriter.LogInstance.WriteLine($"Start to create CI production archive compatible files from source directory \"{_qualityDataDirectory}\".");

      Extract(_qualityDataDirectory);

      InternalLogWriter.LogInstance.WriteLine($"Creation for directory \"{_qualityDataDirectory}\" finished.");
    }

    #endregion Public Methods

    #region Protected Methods

    ///// <summary>Measures the throughput.</summary>
    //protected void MeasureThroughput()
    //{
    //  Thread.Sleep(100);

    //  while (_stopWatch.IsRunning)
    //  {
    //    LogMeasurement();
    //    Thread.Sleep(100);
    //  }
    //}

    /// <summary>Logs the measurement.</summary>
    protected void LogMeasurement()
    {
      // Calculate throughput
      var elapsedMilliseconds = _stopWatch.ElapsedMilliseconds;
      var archivesPerTime = (_countArchives / ((double)elapsedMilliseconds / 1000));
      InternalLogWriter.LogInstance.WriteLine($"Totally {_countArchives} archives in {elapsedMilliseconds} ms. Rate: {archivesPerTime} archives/sec");
    }

    //#region Import With Service Base Methods

    ///// <summary>Imports zip archive using the service base methods.</summary>
    ///// <param name="directoryPath">The directory path.</param>
    //protected void ImportWithServiceBaseMethods(string directoryPath)
    //{
    //  var archivingOptions = new ArchivingOptions
    //  {
    //    Compress = true,
    //    ExcludeBinaryData = false,
    //    ExcludeMetaData = false,
    //    ExportFolderStructure = directoryPath,
    //    FlatFolder = false,
    //    TestMode = true,
    //    ZipBundles = true,
    //    ZipBundlesMaxCount = 1000,
    //    ZipBundlesMaxSize = 100,
    //    ZipBundlesTempPath = _ixarAttributes.GetSettings(SettingsKeyIxarTempDir),
    //    ZipNameIdentifierOnly = false
    //  };

    //  try
    //  {
    //    if (!Directory.Exists(archivingOptions.ZipBundlesTempPath))
    //    {
    //      Directory.CreateDirectory(archivingOptions.ZipBundlesTempPath);
    //      Thread.Sleep(1000);
    //    }
    //  }
    //  catch (Exception exc)
    //  {
    //    InternalLogWriter.LogInstance.WriteLine($"Could not create temporary zip bundle folder \"{archivingOptions.ZipBundlesTempPath}\" - \"{exc.Message}\".");
    //    throw;
    //  }

    //  DataServicesManager.Instance.Initialize();

    //  var name = Guid.NewGuid().ToString();
    //  var systemKey = _ixarAttributes.GetSettings(SettingsKeyIxarExportSystemKey);
    //  var archivingState = StartBackupProcess(systemKey, archivingOptions, name);
    //  if (archivingState.Running)
    //  {
    //    // Wait for backup process completion
    //    while (!ProcessesList[systemKey].IsCompleted)
    //    {
    //      Thread.Sleep(5000);
    //    }
    //  }
    //}

    //private void ImportWithService(string directoryPath)
    //{
    //  var acsWrapper = new ArchivingControlServiceWrapper();

    //  acsWrapper.BackupClient.Options.ExportFolderStructure = directoryPath;
    //  acsWrapper.BackupClient.Options.ExcludeBinaryData = false;
    //  acsWrapper.BackupClient.Options.ExcludeMetaData = false;
    //  acsWrapper.BackupClient.Options.TestMode = true;
    //  acsWrapper.BackupClient.Options.ZipBundles = true;
    //  acsWrapper.BackupClient.Options.ZipBundlesMaxCount = 1000;
    //  acsWrapper.BackupClient.Options.ZipBundlesMaxSize = 100;
    //  acsWrapper.BackupClient.Options.ZipBundlesTempPath = Path.Combine(Path.GetTempPath(), TempArchiveFolder);
    //  acsWrapper.BackupClient.Options.ZipNameIdentifierOnly = false;

    //  var archivingState = acsWrapper.BackupClient.Start(_ixarAttributes.GetSettings(SettingsKeyIxarExportSystemKey));
    //  if (archivingState.Running)
    //  {
    //    //
    //  }
    //}

    //protected static void LoadConfiguration()
    //{
    //  //Get the path to the configuraiton file as configured
    //  var configFile = ConfigurationProvider.GetConfigurationFilePath();

    //  //Load the configuration from the currently validated file
    //  Configuration.Load(configFile);
    //}

    ///// <summary>
    ///// Starts a new archiving process to backup data for the provided system.
    ///// </summary>
    ///// <param name="systemKey">The data system key.</param>
    ///// <param name="options">The archiving options.</param>
    ///// <param name="name">The optional name of the archiving process name.</param>
    ///// <returns>Returns the current <see cref="ArchivingState"/> representing the process initialization and start.</returns>
    ///// <exception cref="ArgumentNullException">
    ///// Occurs if any of the provided arguments is <c>null</c>.
    ///// </exception>
    ///// <exception cref="ArgumentException">
    ///// Occurs if the provided system key is not configured.
    ///// </exception>
    ///// <exception cref="ArchivingException">
    ///// Occurs if the maximum of running archiving processes has exceeded for the current system 
    ///// or if the process event could not be initialized and started.
    ///// </exception>
    ///// <exception cref="Exception">
    ///// Occurs if the archiving process initialization or start throws an unexpected exception type.
    ///// </exception>
    //protected ArchivingState StartBackupProcess(string systemKey, ArchivingOptions options, string name)
    //{
    //  if (systemKey == null)
    //    throw new ArgumentNullException("systemKey");
    //  if (options == null)
    //    throw new ArgumentNullException("options");

    //  //LoadConfiguration();
    //  Configuration.Load(@"config\ArchivingControl.Config.xml");

    //  if (options.ZipBundles)
    //  {
    //    using (var impersonator = new MimicHandler())
    //    {
    //      var target = Configuration.GetDataSystemByKey(systemKey).Targets[0];

    //      // Requires to authenticate with another user/password?
    //      if (target.RequiresAuthentication)
    //      {
    //        // Impersonate the user account as configured
    //        ArchivingHandler.SplitUserAndDomain(target.User, out var user, out var domain);
    //        impersonator.Mimic(user, domain, target.Password, MimicHandler.LoginTypeEnum.NEW_CREDENTIALS_LOGIN);
    //      }

    //      new Bundling().CleanUpPossibleBrokenBundlingOperations(systemKey, options);
    //    }
    //  }

    //  // Get the data system configuration for the current provided key
    //  var dataSystem = Configuration.GetDataSystemByKey(systemKey);
    //  if (dataSystem == null)
    //    throw new ArgumentException($"The provided data system [ {systemKey} ] could not be found in the current configuration.");

    //  // Make sure if there is no processes list existing to add one
    //  if (!ProcessesList.ContainsKey(systemKey))
    //  {
    //    //Add a new data system entry to the actual PROCESS collection
    //    ProcessesList.Add(systemKey, new BlockingCollection<ArchivingProcess>(MaxProcesses));
    //  }

    //  // Make sure that there is a history list existing for the current system
    //  if (!ProcessesHistory.ContainsKey(systemKey))
    //  {
    //    // Add a new data system entry to the HISTORY for current and past processes
    //    ProcessesHistory.Add(systemKey, new List<ArchivingHistoryElement>());
    //  }

    //  // Get the current processes list and validate the maximum
    //  var processes = ProcessesList[systemKey];

    //  if (processes.Count == MaxProcesses)
    //  {
    //    //Check if all parts are archived but the process has not ended
    //    //if yes, cancel all processes and delete ArchivingProcess
    //    if (processes.ElementAt(0).Parts.Count <= 0)
    //    {
    //      InternalLogWriter.LogInstance.WriteLine("Try to cancel processes.");

    //      // No parts existing in list, but process has not ended
    //      // Cancel the Process
    //      processes.ElementAt(0).Cancel();
    //      processes.Take();
    //    }
    //    else
    //    {
    //      var msg = $"The maximum number [ {MaxProcesses} ] of allowed archiving (backup / restore) processes for the current data system [ {systemKey} ] is reached. Process will not be started.";

    //      // EventTracer.Warning(TRACE_CATEGORY, msg);
    //      throw new ArchivingException(ArchivingResultCode.ERR_MAXPROCESSES, msg);
    //    }
    //  }

    //  // Create a new global unique identifier for the current archiving process
    //  var processId = Guid.NewGuid();

    //  // Generate a unique name for the new archiving process
    //  var processName = string.IsNullOrEmpty(name) ? $"Archiving Process '{processId}'[System: {systemKey} ]" : name;

    //  // Instantiate a new archiving process instance

    //  InternalLogWriter.LogInstance.WriteLine("Starting new archiving process.");

    //  var process = new ArchivingProcess(dataSystem, processName, processId)
    //  {
    //    // Set the number of worker threads expected (used maximum)
    //    ThreadsUsed = Configuration.WorkerThreads
    //  };

    //  // Attach to the events of the new process
    //  process.Completed += (ArchivingProcess_Completed);
    //  process.StatusUpdated += (ArchivingProcess_StatusUpdated);

    //  try
    //  {
    //    // Start a new backup process and return the result
    //    var state = process.Start(ArchivingType.Backup, options);

    //    // Add the process to the current processes list and create a new history entry
    //    processes.Add(process);
    //    ProcessesHistory[systemKey].Add(new ArchivingHistoryElement
    //    { ProcessIdentifier = process.Identifier, Status = state });

    //    return state;
    //  }
    //  catch (ArchivingException aExc)
    //  {
    //    InternalLogWriter.LogInstance.WriteLine($"An archiving error occured while exporting data to CI - \"{aExc.Message}\".");
    //    throw;
    //  }
    //  catch (Exception exc)
    //  {
    //    InternalLogWriter.LogInstance.WriteLine($"An error occured while exporting data to CI - \"{exc.Message}\".");
    //    throw;
    //  }
    //}

    ///// <summary>
    ///// Handles the <see cref="ArchivingProcess.StatusUpdated"/> event.
    ///// </summary>
    ///// <param name="sender">Sender object.</param>
    ///// <param name="e">Status indicating argument.</param>
    //protected void ArchivingProcess_StatusUpdated(object sender, GenericEventArgs<ArchivingState> e)
    //{
    //  if (!(sender is ArchivingProcess))
    //    return;

    //  try
    //  {
    //    var process = (ArchivingProcess)sender;

    //    // Get the history element for the current process.
    //    var history = GetSpecificHistory(process.Parent.Key, process.Identifier);

    //    // Synchronize the access to this history element by locking the local member.
    //    lock (InternalLock)
    //    {
    //      if (history != null)
    //      {
    //        // Set the new process status.
    //        history.Status = e.Data;
    //      }
    //    }
    //  }
    //  catch (Exception exc)
    //  {
    //    InternalLogWriter.LogInstance.WriteLine($"An exception occurred inside the internal archive status update method - \"{exc.Message}\"");
    //  }
    //}

    ///// <summary>
    ///// Handles the <see cref="ArchivingProcess.Completed"/> event.
    ///// </summary>
    ///// <param name="sender">Sender object.</param>
    ///// <param name="e">Event arguments.</param>
    //protected void ArchivingProcess_Completed(object sender, EventArgs e)
    //{
    //  if (!(sender is ArchivingProcess))
    //    return;

    //  var process = (ArchivingProcess)sender;
    //  var dataSystem = process.Parent.Key;

    //  var options = (ArchivingOptions)process.Options;

    //  if (options.ZipBundles)
    //  {
    //    using (var impersonator = new MimicHandler())
    //    {
    //      var target = ConfigurationProvider.Instance.GetDataSystemByKey(dataSystem).Targets[0];

    //      // Requires to authenticate with another user / password ?
    //      if (target.RequiresAuthentication)
    //      {
    //        // Impersonate the user account as configured
    //        ArchivingHandler.SplitUserAndDomain(target.User, out var user, out var domain);
    //        impersonator.Mimic(user, domain, target.Password, MimicHandler.LoginTypeEnum.NEW_CREDENTIALS_LOGIN);
    //      }

    //      new Bundling().BundleArchives(dataSystem, options);
    //    }
    //  }

    //  try
    //  {
    //    // Sleep for some time to ensure the final status has been updated 
    //    // in the StatusUpdated event handler for the current archiving process
    //    Thread.Sleep(800);

    //    // Unassign all currently attached events
    //    process.Completed -= (ArchivingProcess_Completed);
    //    process.StatusUpdated -= (ArchivingProcess_StatusUpdated);

    //    // Get the history element for the current process
    //    var history = GetSpecificHistory(dataSystem, process.Identifier);
    //    // Synchronize the access to this history element by locking it
    //    lock (InternalLock)
    //    {
    //      if (history != null)
    //      {
    //        // Log the current status of the got history object
    //        var result = history.Status.Result;
    //        if (result != null)
    //        {
    //          InternalLogWriter.LogInstance.WriteLine(
    //            $"The current archiving process [ {process.Name} ] has been completed.\nResult: {result.ResultCode}\nDescription: {result.Description}\nTime started: {history.Status.TimeStarted}\nTime finished: {result.TimeFinished}");
    //        }

    //        // Set the new process completed state
    //        history.Completed = true;
    //      }
    //    }
    //  }
    //  catch (Exception ex)
    //  {
    //    InternalLogWriter.LogInstance.WriteLine($"An exception occurred inside the internal archive process - \"{ex.Message}\"");
    //  }
    //  finally
    //  {
    //    // Remove the process from the current list
    //    if (ProcessesList.ContainsKey(dataSystem))
    //      ProcessesList[dataSystem].TryTake(out process);
    //  }

    //  InternalLogWriter.LogInstance.WriteLine("Internal archive process completed.");
    //}

    ///// <summary>
    ///// Retrieves the history element for the specified process of the provided system.
    ///// </summary>
    ///// <param name="systemKey">The data system key.</param>
    ///// <param name="processId">The process identifier of the provided data system.</param>
    ///// <returns>Returns the respective <see cref="ArchivingHistoryElement"/> for the provided criteria; otherwise, <c>null</c>.</returns>
    //protected ArchivingHistoryElement GetSpecificHistory(string systemKey, Guid processId)
    //{
    //  if (ProcessesHistory.ContainsKey(systemKey))
    //  {
    //    var history = ProcessesHistory[systemKey];
    //    foreach (var element in history)
    //    {
    //      if (element.ProcessIdentifier == processId)
    //        return element;
    //    }
    //  }

    //  return null;
    //}

    /// <summary>Verifies if the archive process successfully finished.</summary>
    /// <param name="ciProdArchiveAccessor">The ci product archive accessor.</param>
    /// <returns><c>true</c> if the archive process successfully finished; otherwise <c>false</c></returns>
    protected bool ArchiveProcessSuccessfullyFinished(CiProdArchiveHandler ciProdArchiveAccessor)
    {
      bool successfullyFinished;
      var stopWatchTimeOut = new Stopwatch();

      uint ciProdArchiveTimeOutMinutes = 1;

      uint.TryParse(_ixarAttributes.GetSettings(SettingsKeyIxarCiProdArchiveTimeOutMinutes),
        out ciProdArchiveTimeOutMinutes);

      var message = "Preparing archive process comparison.";
      InternalLogWriter.LogInstance.WriteLine(message);

      try
      {
        ciProdArchiveAccessor.RefreshUniquePartsLightTable(_archivingItems.Values);

        var parserSuccessPath = _ixarAttributes.GetSettings(SettingsKeyQddDestinationRawdataSuccessful);
        var ciProcessSuccessPath = _ixarAttributes.GetSettings(SettingsKeyQddDestinationCiProcessSuccessful);
        var ciProcessFailedPath = _ixarAttributes.GetSettings(SettingsKeyQddDestinationCiProcessFailed);

        if (!Directory.Exists(ciProcessFailedPath))
          Directory.CreateDirectory(ciProcessFailedPath);

        if (!Directory.Exists(ciProcessSuccessPath))
          Directory.CreateDirectory(ciProcessSuccessPath);

        // Copy all files related to current bundle to CI process failed directory first.
        foreach (var curUniquePart in _archivingItems.Values)
        {
          var curFName = Path.Combine(parserSuccessPath, curUniquePart.ArchiveName);

          try
          {
            // Copy files to CI process failed directory.
            if (File.Exists(curFName))
              File.Copy(curFName, Path.Combine(ciProcessFailedPath, new FileInfo(curFName).Name), true);
          }
          catch (Exception exc)
          {
            InternalLogWriter.LogInstance.WriteLine($"Error copying parser success files to CI process failed directory: \"{exc.Message}\".");
            throw;
          }
        }

        message = $"Waiting for CI production archive to process files within time out of {ciProdArchiveTimeOutMinutes} minutes.";
        InternalLogWriter.LogInstance.WriteLine($"Step 5: {message}");

        stopWatchTimeOut.Start();

        List<ArchivingItem> failedUniqueParts = null;

        do
        {
          Thread.Sleep(5000);
          failedUniqueParts = new List<ArchivingItem>(ciProdArchiveAccessor.GetFailedUniquePartsList(_archivingItems.Values));

        } while (failedUniqueParts.Any() && (stopWatchTimeOut.Elapsed.TotalMinutes < ciProdArchiveTimeOutMinutes));

        stopWatchTimeOut.Stop();

        var succeededFiles = new List<FileInfo>(new DirectoryInfo(ciProcessFailedPath).GetFiles());
        var succeededFileNames = new List<string>(from sfn in succeededFiles select sfn.Name);

        if (failedUniqueParts.Any())
        {
          _printer.WriteLine("The following parts have not been imported successfully:");

          foreach (var currFailedPart in failedUniqueParts)
          {
            _printer.WriteLine($"Identifier: {currFailedPart.Identifier}," +
                               $"ResultDate: {currFailedPart.ResultDate}, ArchiveName: {currFailedPart.ArchiveName}");

            var failedArchiveName = new FileInfo(currFailedPart.ArchiveName).Name;

            if (succeededFileNames.Contains(failedArchiveName))
              succeededFileNames.Remove(failedArchiveName);
          }
        }

        foreach (var currSucceededFileName in succeededFileNames)
        {
          try
          {
            // Move succeeded files to CI process success directory.
            File.Move(Path.Combine(ciProcessFailedPath, currSucceededFileName), Path.Combine(ciProcessSuccessPath, currSucceededFileName));
          }
          catch (Exception exc)
          {
            InternalLogWriter.LogInstance.WriteLine($"Error moving CI process failed to success directory: \"{exc.Message}\".");
            throw;
          }
        }

        successfullyFinished = !failedUniqueParts.Any();

        _archivingItems.Clear();

        _printer.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss zzz"));
      }
      catch (Exception exc)
      {
        InternalLogWriter.LogInstance.WriteLine($"CI production archive processing error \"{exc.Message}\" occured.");

        successfullyFinished = false;
      }

      message = $"CI production archive processing {(successfullyFinished ? "succeeded" : "failed")}. {(!successfullyFinished ? "\nSee details in result log file." : "")}";
      InternalLogWriter.LogInstance.WriteLine(message);

      return successfullyFinished;
    }

    /// <summary>Verifies the archive files.</summary>
    /// <returns><c>true</c>, if successful, otherwise <c>false</c></returns>
    protected bool VerifyArchiveFiles(CiProdArchiveHandler ciProdArchiveAccessor)
    {
      var lastTwentyDocIds = ciProdArchiveAccessor.GetLastTwentyDocIds();

      if (!ciProdArchiveAccessor.VerifyArchiveFiles(lastTwentyDocIds))
      {
        InternalLogWriter.LogInstance.WriteLine($"Import wasn't successful, because verification failed.");
        return false;
      }
      else
      {
        InternalLogWriter.LogInstance.WriteLine($"Import was successful.");
        return true;
      }
    }

    #endregion Import With Service Base Methods

    /// <summary>Moves source files to cache.</summary>
    /// <param name="sourcePath">The source path.</param>
    /// <param name="cachePath">The cache path.</param>
    protected void MoveToCache(string sourcePath, string cachePath)
    {
      var childDirectories = Directory.GetDirectories(sourcePath);
      foreach (var childPath in childDirectories)
        MoveToCache(childPath, cachePath);

      foreach (var curFileName in Directory.EnumerateFiles(sourcePath, "*.zip"))
      {
        InternalLogWriter.LogInstance.WriteLine($"Moving file \"{curFileName}\" to cache (\"{cachePath}\").");

        var fileFNamePrefix = Path.Combine(cachePath, Path.GetFileNameWithoutExtension(new FileInfo(curFileName).Name));
        var fileFName = String.Concat(fileFNamePrefix, ".zip");

        var idx = 0;
        while (File.Exists(fileFName))
        {
          idx++;
          fileFName = $"{fileFNamePrefix}_{idx}.zip";
          _filesWithDuplicateNames.Add(fileFName);
        }

        File.Move(curFileName, fileFName);

        _countCacheFiles++;
        if (_countCacheFiles % 2500 == 0)
          InternalLogWriter.LogInstance.WriteLine($"{_countCacheFiles} files moved to cache.");
      }

      if (!Directory.EnumerateFiles(sourcePath).Any())
      {
        try
        {
          // Delete every directory, except for the root one.
          if (!sourcePath.Equals(_ixarAttributes.GetSettings(SettingsKeyQddSource)))
            Directory.Delete(sourcePath);
        }
        catch (Exception exc)
        {
          InternalLogWriter.LogInstance.WriteLine($"Cannot delete path \"{sourcePath}\", because of \"{exc.Message}\".");
        }
      }
    }

    /// <summary>Extracts the recursive.</summary>
    /// <param name="directoryPath">The directory path.</param>
    protected void ExtractRecursive(string directoryPath)
    {
#if RecursiveEnabled
      var childDirectories = Directory.GetDirectories(directoryPath);
      foreach (var child in childDirectories)
        ExtractRecursive(child);
#endif  // RecursiveEnabled

      var progressStepCount = _bundleSize / 10;
      var zipArchives = Directory.GetFiles(directoryPath, "*.zip");

      InternalLogWriter.LogInstance.WriteLine($"Found {zipArchives.Length} zip archives.");

      var bundleArchiveCount = 0;
      _bundledZipMetaDataList.Clear();

      for (var idx = 0; idx < zipArchives.Length; idx++)
      {
        var archivePath = zipArchives[idx];
        var zipMetadata = new ZipMetadata(archivePath);
        if (!zipMetadata.IsSuccessfullyCreated())
        {
          zipMetadata.ZipArchive?.Dispose();

          InternalLogWriter.LogInstance.WriteLine($"Can not read archive {archivePath} or no xml file found in archive!");
          HandleError(zipMetadata);
        }
        else
        {
          var executedSuccessfully = ExecuteParser(zipMetadata);
          zipMetadata.ZipArchive?.Dispose();

          if (executedSuccessfully)
          {
            _bundledZipMetaDataList.Add(new Tuple<ZipMetadata, bool>(zipMetadata, executedSuccessfully));
            bundleArchiveCount++;
          }
        }

        _countArchives++;

        //if (_countArchives % progressStepCount == 0)
        //  Console.Write(".");

        // If bundle size is reached or last zip archive was processed, check for CI production share consistency
        if ((bundleArchiveCount == _bundleSize) || (idx == (zipArchives.Length - 1)))
        {
          bundleArchiveCount = 0;

          foreach (var currBundledZipMetaData in _bundledZipMetaDataList)
            MoveSourceToCategoryDirectories(currBundledZipMetaData.Item1, currBundledZipMetaData.Item2);

          _bundledZipMetaDataList.Clear();

          InternalLogWriter.LogInstance.WriteLine($"\n{_countArchives} zip archives processed.");

          if (idx == (zipArchives.Length - 1))
            ZipBundles(true);

          CopyDestinationFolderToCiInputShare();

          //short.TryParse(_ixarAttributes.GetSettings(SettingsKeyIxarUniquePartsParseAddHours), out var hoursAddUpp);

          var ciProdArchiveAccessor = new CiProdArchiveHandler(_ixarAttributes.GetSettings(SettingsKeyIxarConnectionString))
          {
            IxarRestorePoint = _ixarAttributes.GetSettings(SettingsKeyIxarRestorePoint),
            IxarArchiveName = _ixarAttributes.GetSettings(SettingsKeyIxarArchiveName),
            TableNameUniquePartsParse = _ixarAttributes.GetSettings(SettingsKeyIxarTableNameUniquePartsParse),
            TableNameTOpcon = ViewNameTNexeed,
            DateTimeFormat = _ixarAttributes.GetSettings(SettingsKeyIxattrDatetimeformat) /*,
            HoursAddUniquePartParse = hoursAddUpp */
          };

          if (!ArchiveProcessSuccessfullyFinished(ciProdArchiveAccessor))
            InternalLogWriter.LogInstance.WriteLine("Step 6: Not all parts could be archived.");
          else
            InternalLogWriter.LogInstance.WriteLine("Step 6: Archiving process successfully finished.");
        }
      }
    }

    /// <summary>Handles the error.</summary>
    /// <param name="zipMetadata">The zip metadata.</param>
    protected void HandleError(ZipMetadata zipMetadata)
    {
      MoveSourceToCategoryDirectories(zipMetadata, false);
    }

    /// <summary>Executes the parser.</summary>
    /// <param name="zipMetadata">The zip metadata.</param>
    /// <returns><c>true</c> if successful; otherwise <c>false</c></returns>
    protected bool ExecuteParser(ZipMetadata zipMetadata)
    {
      var resultExtractor = ExecuteInternal(zipMetadata);

      //MoveSourceToCategoryDirectories(zipMetadata, resultExtractor);

      return resultExtractor;
    }

    /// <summary>Copies the source to category directories.</summary>
    /// <param name="zipMetadata">The zip metadata.</param>
    /// <param name="wasSuccessful">if set to <c>true</c> previous steps were successful.</param>
    protected void MoveSourceToCategoryDirectories(ZipMetadata zipMetadata, bool wasSuccessful)
    {
      var destinationSettingsKey = wasSuccessful ? SettingsKeyQddDestinationRawdataSuccessful : SettingsKeyQddDestinationRawdataFailed;

      var zipPath = zipMetadata.ZipPath;
      if (string.IsNullOrEmpty(zipPath) || (zipPath.Length > 255))
      {
        InternalLogWriter.LogInstance.WriteLine($"Zip path \"{zipPath}\" is not provided or too long.");
        return;
      }

      var rootSourceDirectory = _ixarAttributes.GetSettings(SettingsKeyQddSourceCache);

      var nestedDirectoryPath = Path.GetDirectoryName(zipPath)?.TrimEnd(Path.PathSeparator).Substring(Path.GetFullPath(rootSourceDirectory).Length);
      nestedDirectoryPath = nestedDirectoryPath?.TrimStart(Path.PathSeparator);

      var archiveName = Path.GetFileName(zipPath);
      if (string.IsNullOrEmpty(archiveName))
      {
        InternalLogWriter.LogInstance.WriteLine($"Zip path \"{zipPath}\" does not contain a proper file name.");
        return;
      }

      var destinationPathRawData = _ixarAttributes.GetSettings(destinationSettingsKey);
      var destinationPathRawDataDir = Path.Combine(destinationPathRawData, nestedDirectoryPath ?? string.Empty);
      if (!Directory.Exists(destinationPathRawDataDir))
        Directory.CreateDirectory(destinationPathRawDataDir);

      zipMetadata.ZipArchive.Dispose();

      var destinationDirectory = Path.Combine(destinationPathRawData, nestedDirectoryPath ?? string.Empty, archiveName);

      File.Move(zipMetadata.ZipPath, destinationDirectory);
    }

    /// <summary>Copies the destination folder files to ci input share.</summary>
    protected void CopyDestinationFolderToCiInputShare()
    {
      var destDir = _ixarAttributes.GetSettings(SettingsKeyQddDestination);
      var ciInputShare = _ixarAttributes.GetSettings(SettingsKeyQddCiInputShare);

      try
      {
        var processedDir = Path.Combine(destDir, ProcessedDir);

        if (!Directory.Exists(processedDir))
          Directory.CreateDirectory(processedDir);

        foreach (var currFile in Directory.GetFiles(destDir))
        {
          InternalLogWriter.LogInstance.WriteLine($"Copying created file \"{new FileInfo(currFile).Name}\" to \"{ciInputShare}\".");
          File.Copy(currFile, Path.Combine(ciInputShare, new FileInfo(currFile).Name), true);

          // Create corresponding empty ".log" file to show, that zip file can be processed. 
          var streamWriterLog = File.CreateText(Path.Combine(ciInputShare, string.Concat(Path.GetFileNameWithoutExtension(new FileInfo(currFile).Name), ".log")));
          streamWriterLog.Close();

          var successfullyMoved = false;
          var destFPath = Path.Combine(processedDir, new FileInfo(currFile).Name);

          for (var count = 0; !successfullyMoved && (count < 4); count++)
          {
            try
            {
              File.Move(currFile, destFPath);

              successfullyMoved = true;
            }
            catch (Exception exc)
            {
              InternalLogWriter.LogInstance.WriteLine($"Moving file \"{currFile}\" to \"{destFPath}\" failed for try number {count}, because of \"{exc.Message}\".");
              Thread.Sleep(500);
            }
          }
        }
      }
      catch (Exception exc)
      {
        InternalLogWriter.LogInstance.WriteLine($"Could not copy zip files from \"{destDir}\" to CI Input Share \"{ciInputShare}\", because of \"{exc.Message}\".");
        throw;
      }
    }

    /// <summary>Executes the specified zip metadata.</summary>
    /// <param name="zipMetadata">The zip metadata.</param>
    /// <returns><c>true</c> if successful; otherwise <c>false</c></returns>
    protected bool ExecuteInternal(ZipMetadata zipMetadata)
    {
      var resultInitIxar = InitIxarAttributes(zipMetadata);
      if (!resultInitIxar)
        return false;

      var resultDirectoryCreation = CreateDirectoryWithFiles(zipMetadata.ZipPath);
      _numberOfCreatedDirectories++;

      if (resultDirectoryCreation)
        ZipBundles();

      return resultDirectoryCreation;
    }

    /// <summary>Initializes the ixar attributes.</summary>
    /// <param name="zipMetadata">The zip metadata.</param>
    /// <returns><c>true</c> if successful; otherwise <c>false</c></returns>
    protected bool InitIxarAttributes(ZipMetadata zipMetadata)
    {
      _ixarAttributes.ClearDynamicData();

      _ixarAttributes.CommandsComp = string.Format("{0}.zip ZIP {0}.zip", Path.GetFileNameWithoutExtension(zipMetadata.XmlFileEntry.Name).Replace(' ', '_'));
      //_ixarAttributes.CommandsComp = string.Format("{0} XML {0}", zipMetadata.XmlFileEntry.Name);

      var extractFields = GetExtractFields();

      using (var reader = XmlReader.Create(zipMetadata.XmlFileEntry.Open()))
      {
        foreach (var tagFilter in extractFields)
        {
          var tagExists = reader.ReadToFollowing(tagFilter.Key);
          if (!tagExists)
          {
            InternalLogWriter.LogInstance.WriteLine($"Extraction Failed! Tag {tagFilter.Key} does not exist in {zipMetadata.ZipPath}");
            return false;
          }

          foreach (var attributeName in tagFilter.Value)
            _ixarAttributes.AddAttribute(attributeName, reader[attributeName]);
        }
      }

      if (zipMetadata.XmlFileEntry.Name.Contains(" "))
      {
        RenameZipEntry(zipMetadata, zipMetadata.XmlFileEntry.FullName, zipMetadata.XmlFileEntry.FullName.Replace(' ', '_'));
      }

      zipMetadata.ZipArchive.Dispose();

      return true;
    }

    /// <summary>Gets the extract fields.</summary>
    /// <returns>the extract fields</returns>
    protected Dictionary<string, List<string>> GetExtractFields()
    {
      var extractFields = new Dictionary<string, List<string>>
      {
        {"OPCON_DATA", new List<string>()}, {"UNIQUEPART_DATA", new List<string>()}
      };

      extractFields["OPCON_DATA"].Add(AttrProduct);
      extractFields["UNIQUEPART_DATA"].Add(AttrUniquepartId);
      extractFields["UNIQUEPART_DATA"].Add(AttrPackageId);
      extractFields["UNIQUEPART_DATA"].Add(AttrTypeNumber);
      extractFields["UNIQUEPART_DATA"].Add(AttrTypeVariant);
      extractFields["UNIQUEPART_DATA"].Add(AttrSerialNumber);
      extractFields["UNIQUEPART_DATA"].Add(AttrSerialNumberDateUtc);
      extractFields["UNIQUEPART_DATA"].Add(AttrOrderId);
      extractFields["UNIQUEPART_DATA"].Add(AttrPartAttribute);
      extractFields["UNIQUEPART_DATA"].Add(AttrBatch);
      extractFields["UNIQUEPART_DATA"].Add(AttrLastKnownProcNo);
      extractFields["UNIQUEPART_DATA"].Add(AttrLastKnownLocation);
      extractFields["UNIQUEPART_DATA"].Add(AttrPartClass);
      extractFields["UNIQUEPART_DATA"].Add(AttrRelease);
      extractFields["UNIQUEPART_DATA"].Add(AttrResultDateUtc);
      extractFields["UNIQUEPART_DATA"].Add(AttrPackagingResultDateUtc);
      extractFields["UNIQUEPART_DATA"].Add(AttrResultState);

      return extractFields;
    }

    /// <summary>Creates the directory with files.</summary>
    /// <param name="archivePath">The archive path.</param>
    /// <returns><c>true</c> if successful; otherwise <c>false</c></returns>
    /// <exception cref="ArgumentNullException">archivePath</exception>
    protected bool CreateDirectoryWithFiles(string archivePath)
    {
      if (archivePath == null)
        throw new ArgumentNullException(nameof(archivePath));

      var destinationPath = _ixarAttributes.GetSettings(SettingsKeyQddDestination);
      var oldArchiveName = Path.GetFileName(archivePath);
      var archiveName = oldArchiveName.Replace(' ', '_');

      var archiveNameWithoutExtension = Path.GetFileNameWithoutExtension(archiveName);

      var destinationDirectory = Path.Combine(destinationPath, archiveNameWithoutExtension);
      if (Directory.Exists(destinationDirectory))
      {
        InternalLogWriter.LogInstance.WriteLine($"Extraction Failed! Directory '{destinationDirectory}' exists!");
        return false;
      }

      Directory.CreateDirectory(destinationDirectory);

      var newZipPath = Path.Combine(destinationDirectory, archiveName);
      File.Copy(archivePath, newZipPath);

      _listCreatedDirectories.Add(destinationDirectory);

      using (var streamWriter = File.CreateText(Path.Combine(destinationDirectory, "COMMANDS")))
        streamWriter.Write(GetCommandsFileString());

      using (var streamWriter = File.CreateText(Path.Combine(destinationDirectory, "IXATTR")))
        streamWriter.Write(GetIxattrFileString());

      var fileStream = File.Create(Path.Combine(destinationDirectory, "LOG"));
      fileStream.Close();

      if (_archivingItems.ContainsKey(_ixarAttributes.GetAttribute(AttrUniquepartId)))
      {
        var destinationPathRawDataFailed = _ixarAttributes.GetSettings(SettingsKeyQddDestinationRawdataFailed);
        if (!Directory.Exists(destinationPathRawDataFailed))
          Directory.CreateDirectory(destinationPathRawDataFailed);

        File.Move(archivePath, Path.Combine(destinationPathRawDataFailed, new FileInfo(archivePath).Name));

        return false;
      }
      else
      {
        _archivingItems.Add(_ixarAttributes.GetAttribute(AttrUniquepartId),
          new ArchivingItem(identifier: _ixarAttributes.GetAttribute(AttrUniquepartId), resultDate: DateTime.Parse(_ixarAttributes.GetAttribute(AttrResultDateUtc)), archiveName: oldArchiveName));

        return true;
      }
    }

    /// <summary>Determines whether this instance can write to specified path.</summary>
    /// <param name="path">The path.</param>
    /// <returns>
    ///   <c>true</c> if this instance can write to specified path; otherwise, <c>false</c>.</returns>
    protected bool CanWriteToPath(string path)
    {
      var filePath = Path.Combine(path, TestFName);

      try
      {
        var streamWriter = File.CreateText(filePath);
        streamWriter.WriteLine("Test");
        streamWriter.Flush();
        streamWriter.Close();

        Thread.Sleep(500);
      }
      catch (Exception exc)
      {
        return false;
      }

      for (var idx = 0; File.Exists(filePath) && (idx < 4); idx++)
      {
        File.Delete(filePath);

        Thread.Sleep(500);
      }

      return true;
    }

    /// <summary>Renames the zip entry.</summary>
    /// <param name="zipMetadata"> The zip meta data.</param>
    /// <param name="oldName">The old entry name.</param>
    /// <param name="newName">The new entry name.</param>
    internal static void RenameZipEntry(ZipMetadata zipMetadata, string oldName, string newName)
    {
      zipMetadata.ZipArchive?.Dispose();

      using (var archive = ZipFile.Open(zipMetadata.ZipPath, ZipArchiveMode.Update))
      {
        var oldEntry = archive.GetEntry(oldName);
        var newEntry = archive.CreateEntry(newName);

        using (var oldStream = oldEntry?.Open())
        using (var newStream = newEntry.Open())
          oldStream?.CopyTo(newStream);

        oldEntry?.Delete();
      }

      zipMetadata.ReOpenZipForRead();
    }

    #region BUNDLING

#if BundlingWithService

    protected void ZipBundlesWithService(bool skipCondition = false)
    {
      if (!skipCondition && _numberOfCreatedDirectories % ArchivingOptionsZipBundlesMaxCount != 0)
        return;

      CopyFilesFromDestinationToBundling();
      ZipBundleWithArchivingService();
    }

    protected void CopyFilesFromDestinationToBundling()
    {
      string afterExtractionDirectory = _ixarAttributes.GetSettings(SettingsKeyQddDestination);

      //string bundleTempDirectory = _ixarAttributes.GetSettings(SETTINGS_KEY_QDD_DESTINATION_ZIP_BUNDLES);
      string bundleTempDirectory = Path.Combine(ArchivingOptionsZipBundlesTempPath, IxarArchiveTempPath);

      string[] partsToBundle = Directory.GetFileSystemEntries(afterExtractionDirectory);

      Directory.CreateDirectory(bundleTempDirectory);

      foreach (string part in partsToBundle)
      {
        string filename = Path.GetFileName(part);
        Directory.Move(part, Path.Combine(bundleTempDirectory, filename));
      }
    }

    protected void ZipBundleWithArchivingService()
    {
      string configFilePath = ConfigurationProvider.GetConfigurationFilePath();
      ConfigurationProvider.Instance.Load(configFilePath);

      ArchivingOptions options = new ArchivingOptions();
      options.ZipBundles = true;
      options.ZipBundlesMaxCount = ArchivingOptionsZipBundlesMaxCount;
      options.ZipBundlesMaxSize = ArchivingOptionsZipBundlesMaxSize;
      options.ZipBundlesTempPath = ArchivingOptionsZipBundlesTempPath;

      Bundling bundling = new Bundling();
      bundling.CleanUpPossibleBrokenBundlingOperations(BundlingSystemName, options);
    }

#else

    /// <summary>Zips the bundles.</summary>
    /// <param name="skipCondition">if set to <c>true</c> skip condition.</param>
    protected void ZipBundles(bool skipCondition = false)
    {
      if ((!skipCondition && (_numberOfCreatedDirectories % _bundleSize != 0)) || (_listCreatedDirectories.Count == 0))
        return;

      var bundleDatabaseTable = _ixarAttributes.GetSettings(BundleDatabasetable);
      var uuid = Guid.NewGuid().ToString();
      uuid = uuid.Replace("-", "");

      var random = new Random();
      for (var idx = 0; idx < 4; idx++)
      {
        var character = (random.Next() % 2 == 0) ? (char)random.Next(65, 90) : (char)random.Next(97, 122);
        uuid += character;
      }

      var bundleDirectory = _ixarAttributes.GetSettings(SettingsKeyQddDestination);
      var bundlePath = Path.Combine(bundleDirectory, $"{bundleDatabaseTable}_{uuid}");

      if (!Directory.Exists(bundlePath))
      {
        try
        {
          Directory.CreateDirectory(bundlePath);
        }
        catch (Exception exc)
        {
          InternalLogWriter.LogInstance.WriteLine($"Could not create directory \"{bundlePath}\", because of \"{exc.Message}\".");
          throw;
        }
      }

      foreach (var sourceDirectoryPath in _listCreatedDirectories)
      {
        var destDirectoryName = Path.Combine(bundlePath, new DirectoryInfo(sourceDirectoryPath).Name);
        //Path.GetFileName(directoryPath);

        try
        {
          Directory.Move(sourceDirectoryPath, destDirectoryName);
        }
        catch (Exception exc)
        {
          InternalLogWriter.LogInstance.WriteLine($"Could not move directory \"{sourceDirectoryPath}\" to \"{bundlePath}\", because of \"{exc.Message}\".");
          throw;
        }
      }

      try
      {
        ZipFile.CreateFromDirectory(bundlePath, $"{bundlePath}.zip", CompressionLevel.Fastest, false);
      }
      catch (Exception exc)
      {
        InternalLogWriter.LogInstance.WriteLine($"Could not create zip file from \"{bundlePath}\", because of \"{exc.Message}\".");
        throw;
      }

      try
      {
        DeleteFilesRecursively(bundlePath);
        Directory.Delete(bundlePath, true);
      }
      catch (Exception exc)
      {
        InternalLogWriter.LogInstance.WriteLine($"Could not recursively delete directory \"{bundlePath}\", because of \"{exc.Message}\".");
        throw;
      }

      _listCreatedDirectories.Clear();
    }

    /// <summary>Deletes the files recursively.</summary>
    /// <param name="path">The path.</param>
    protected void DeleteFilesRecursively(string path)
    {
      var directories = new DirectoryInfo(path).GetDirectories();
      foreach (var currentDirectory in directories)
        DeleteFilesRecursively(currentDirectory.FullName);

      var files = new DirectoryInfo(path).GetFiles();
      foreach (var currentFile in files)
        currentFile.Delete();
    }

#endif //BundlingWithService

    #endregion BUNDLING

    #region CREATE IXATTR and COMMANDS String

    /// <summary>Gets the IXATTR file string.</summary>
    /// <returns>the IXATTR file string</returns>
    protected string GetIxattrFileString()
    {
      var ixarDatabaseLink = _ixarAttributes.GetSettings(SettingsKeyIxattrDatabaselink);
      var dateTimeFormat = _ixarAttributes.GetSettings(SettingsKeyIxattrDatetimeformat);

      var builder = new StringBuilder();

      builder.AppendLine("NEWDOC");
      builder.AppendFormat("DOCIDATTR {0}|docid|1|{1}|", ixarDatabaseLink, _ixarAttributes.GetSettings(SettingsKeyIxattrDocid));
      builder.AppendFormat("ARCHIVIDATTR {0}|archivid|1|{1}|", ixarDatabaseLink, _ixarAttributes.GetSettings(SettingsKeyIxattrArchivid));
      builder.AppendFormat("ATTRIBUTES {0}|docformat|1|{1}|", ixarDatabaseLink, _ixarAttributes.GetSettings(SettingsKeyIxattrDocformat));
      builder.AppendFormat("ATTRIBUTES {0}|archdate|3|{1}|", ixarDatabaseLink, _ixarAttributes.GetSettings(SettingsKeyIxattrArchdate));
      builder.AppendFormat("ATTRIBUTES {0}|UNIQUEPART_ID|1|{1}|", ixarDatabaseLink, _ixarAttributes.GetAttribute(AttrUniquepartId));

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrSerialNumber)))
        builder.AppendFormat("ATTRIBUTES {0}|SERIAL_NUMBER|1|{1}|", ixarDatabaseLink, _ixarAttributes.GetAttribute(AttrSerialNumber));

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrSerialNumberDateUtc)))
        builder.AppendFormat("ATTRIBUTES {0}|SERIAL_NUMBER_DATE|3|TO_TIMESTAMP_TZ('{1}', '{2}')|", ixarDatabaseLink, _ixarAttributes.GetAttribute(AttrSerialNumberDateUtc).Replace('T', ' ').Replace("+", " +"), dateTimeFormat);

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrOrderId)))
        builder.AppendFormat("ATTRIBUTES {0}|ORDER_ID|1|{1}|", ixarDatabaseLink, _ixarAttributes.GetAttribute(AttrOrderId));

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrPartAttribute)))
        builder.AppendFormat("ATTRIBUTES {0}|PART_ATTRIBUTE|1|{1}|", ixarDatabaseLink, _ixarAttributes.GetAttribute(AttrPartAttribute));

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrTypeNumber)))
        builder.AppendFormat("ATTRIBUTES {0}|TYPE_NUMBER|1|{1}|", ixarDatabaseLink, _ixarAttributes.GetAttribute(AttrTypeNumber));

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrTypeVariant)))
        builder.AppendFormat("ATTRIBUTES {0}|TYPE_VARIANT|1|{1}|", ixarDatabaseLink, _ixarAttributes.GetAttribute(AttrTypeVariant));

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrResultDateUtc)))
        builder.AppendFormat("ATTRIBUTES {0}|RESULT_DATE|3|TO_TIMESTAMP_TZ('{1}', '{2}')|", ixarDatabaseLink, _ixarAttributes.GetAttribute(AttrResultDateUtc).Replace('T', ' ').Replace("+", " +"), dateTimeFormat);

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrResultState)))
        builder.AppendFormat("ATTRIBUTES {0}|RESULT_STATE|1|{1}|", ixarDatabaseLink, _ixarAttributes.GetAttribute(AttrResultState));

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrBatch)))
        builder.AppendFormat("ATTRIBUTES {0}|BATCH|1|{1}|", ixarDatabaseLink, _ixarAttributes.GetAttribute(AttrBatch));

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrLastKnownProcNo)))
        builder.AppendFormat("ATTRIBUTES {0}|LASTKNOWN_PROC_NO|1|{1}|", ixarDatabaseLink, _ixarAttributes.GetAttribute(AttrLastKnownProcNo));

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrLastKnownLocation)))
        builder.AppendFormat("ATTRIBUTES {0}|LASTKNOWNLOCATION|1|{1}|", ixarDatabaseLink, _ixarAttributes.GetAttribute(AttrLastKnownLocation));

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrPartClass)))
        builder.AppendFormat("ATTRIBUTES {0}|PART_CLASS|1|{1}|", ixarDatabaseLink, _ixarAttributes.GetAttribute(AttrPartClass));

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrRelease)))
        builder.AppendFormat("ATTRIBUTES {0}|RELEASE|1|{1}|", ixarDatabaseLink, _ixarAttributes.GetAttribute(AttrRelease));

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrPackageId)))
        builder.AppendFormat("ATTRIBUTES {0}|PACKAGE_ID|1|{1}|", ixarDatabaseLink, _ixarAttributes.GetAttribute(AttrPackageId));

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrPackagingResultDateUtc)))
        builder.AppendFormat("ATTRIBUTES {0}|PACKAGING_RESULT_DATE|3|TO_TIMESTAMP_TZ('{1}', '{2}')|", ixarDatabaseLink, _ixarAttributes.GetAttribute(AttrPackagingResultDateUtc).Replace('T', ' ').Replace("+", " +"), dateTimeFormat);

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrProduct)))
        builder.AppendFormat("ATTRIBUTES {0}|PRODUCT|1|{1}|", ixarDatabaseLink, _ixarAttributes.GetAttribute(AttrProduct));

      return builder.ToString();
    }

    /// <summary>Gets the commands file string.</summary>
    /// <returns>the commands file string</returns>
    protected string GetCommandsFileString()
    {
      var builder = new StringBuilder();

      builder.AppendFormat("DOCTYPE {0}", _ixarAttributes.GetSettings(SettingsKeyCommandsDoctype)).AppendLine();
      //builder.AppendFormat("RETENTION_PERIOD {0}", _ixarAttributes.GetSettings(SettingsKeyCommandsRetentionPeriod)).AppendLine();
      builder.AppendFormat("ARCHIVID {0}", _ixarAttributes.GetSettings(SettingsKeyCommandsArchivid)).AppendLine();
      builder.AppendFormat("COMP {0}", _ixarAttributes.CommandsComp).AppendLine();

      return builder.ToString();
    }

    #endregion CREATE IXATTR and COMMANDS String

    /// <summary>
    /// Class <see cref="IxarAttributes"/> implements the IXAR attributes data class.
    /// </summary>
    internal class IxarAttributes
    {
      #region Member Var(s)

      private Dictionary<string, string> _dictDynamicData;
      private readonly Dictionary<string, string> _dictConfigData;

      #endregion Member Var(s)

      #region Public Properties

      public string CommandsComp { get; set; }

      #endregion Public Properties

      #region Constructor(s)

      /// <summary>Initializes a new instance of the <see cref="IxarAttributes"/> class.</summary>
      /// <param name="dictConfigData">The dictionary configuration data.</param>
      public IxarAttributes(Dictionary<string, string> dictConfigData)
      {
        _dictDynamicData = new Dictionary<string, string>();
        _dictConfigData = dictConfigData;
      }

      #endregion Constructor(s)

      #region Public Methods

      /// <summary>Clears the dynamic attributes data.</summary>
      public void ClearDynamicData()
      {
        _dictDynamicData = new Dictionary<string, string>();
      }

      /// <summary>Adds the attribute.</summary>
      /// <param name="attributeName">Name of the attribute.</param>
      /// <param name="attributeValue">The attribute value.</param>
      public void AddAttribute(string attributeName, string attributeValue)
      {
        _dictDynamicData.Add(attributeName, attributeValue);
      }

      /// <summary>Gets the settings.</summary>
      /// <param name="settingsName">Name of the settings.</param>
      /// <returns>the settings value</returns>
      public string GetSettings(string settingsName)
      {
        return _dictConfigData[settingsName];
      }

      /// <summary>Gets the attribute.</summary>
      /// <param name="attributeName">Name of the attribute.</param>
      /// <returns>the attribute value</returns>
      public string GetAttribute(string attributeName)
      {
        return _dictDynamicData[attributeName];
      }

      #endregion Public Methods
    }
  }
}
