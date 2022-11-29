#region Using Directives

using System.Diagnostics;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Xml;

using Bosch.Nexeed.ArchivingBridge.Model.Export;

using ArchivingBridge.Adapter.RestoreHandler;
using ArchivingBridge.Adapter.RestoreHandler.DataContracts;
using Microsoft.Extensions.Logging;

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
    private static string _moduleSourceDirectory = string.Empty;
    private static string _ciInputShare = string.Empty;
    private string _workingPath = string.Empty;
    private string _identifierColumnName = String.Empty;

    private static readonly object InternalLock = new object();

    private ILogger _logger;

    //private readonly InternalLogWriter _printer;

    #endregion Private Var(s)

    #region Constants

    private const string ConfigFileNameIxattr = "./config/IXATTR.Settings.xml";

    private const string BundleSize = "Bundle.Size";
    private const string BundleProductPrefix = "Bundle.ProductPrefix";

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
    private const string SettingsKeyIxarConnectionString = "Ixar.ConnectionString";
    private const string SettingsKeyIxarTempDir = "Ixar.TempDir";

    private const string SettingsKeyCommandsDoctype = "COMMANDS.DOCTYPE";
    private const string SettingsKeyCommandsArchivid = "COMMANDS.ARCHIVID";

    private const string SettingsKeyModuleSource = "QualityDataDirectory.Source";
    private const string SettingsKeyModuleSourceCache = "QualityDataDirectory.SourceCache";
    private const string SettingsKeyModuleDestination = "QualityDataDirectory.Destination";
    private const string SettingsKeyModuleDestinationRawdataSuccessful = "QualityDataDirectory.Destination.RawData.Successful";
    private const string SettingsKeyModuleDestinationRawdataFailed = "QualityDataDirectory.Destination.RawData.Failed";
    private const string SettingsKeyModuleCiInputShare = "QualityDataDirectory.CiInputShare";
    private const string SettingsKeyModuleDestinationCiProcessSuccessful = "QualityDataDirectory.Destination.CiProcess.Successful";
    private const string SettingsKeyModuleDestinationCiProcessFailed = "QualityDataDirectory.Destination.CiProcess.Failed";

    private const string TestFName = "QdeTestFile1.tst";
    private const string TempArchiveFolder = "QdZipParserTempFolder";
    private const string LogSource = "QDE.ArchivingProcess";
    private const string ProcessedDir = "Processed";
    private const int MaxProcesses = 2;
    private const string ViewNameTNexeed = "V_NEXEED_ARC";

    private const string SettingsKeyLogDirectory = "Log.ExtractionResultDirectory";
    private const string SettingsKeyLogNamePrefix = "Log.ExtractionResultNamePrefix";

    #endregion Constants

    #region Properties

    protected string WorkingDirName { get; } = String.Empty;

    #endregion Properties

    #region Constructor(s)

    public MetadataExtractor(JsonDocument moduleConfigJson, ILogger logger)
    {
      InternalLogWriter.LogInstance.WriteLine();
      InternalLogWriter.LogInstance.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss zzz"));

      _ixarAttributes = new IxarAttributes(moduleConfigJson);

      var workingTempDirectory = _ixarAttributes.GetSettings(SettingsKeyIxarTempDir);
      if (!Directory.Exists(workingTempDirectory))
        throw new ArgumentException($"The directory {workingTempDirectory} for the key {SettingsKeyIxarTempDir} does not exist!");

      if (!CanWriteToPath(workingTempDirectory))
        throw new ArgumentException($"The directory {workingTempDirectory} for the key {SettingsKeyIxarTempDir} does not allow write access.");

      _ciInputShare = _ixarAttributes.GetSettings(SettingsKeyModuleCiInputShare);
      if (!Directory.Exists(_ciInputShare))
        throw new ArgumentException($"The directory {_ciInputShare} for the key {SettingsKeyModuleCiInputShare} does not exist or access is denied!");

      if (!CanWriteToPath(_ciInputShare))
        throw new ArgumentException($"The directory {_ciInputShare} for the key {SettingsKeyModuleCiInputShare} does not allow write access.");

      _listCreatedDirectories = new List<string>();

      _bundleSize = int.Parse(_ixarAttributes.GetSettings(BundleSize));

      _archivingItems = new Dictionary<string, ArchivingItem>();

      _filesWithDuplicateNames = new List<string>();

      _bundledZipMetaDataList = new List<Tuple<ZipMetadata, bool>>();

      WorkingDirName = $"wd_{Guid.NewGuid():N}";

      _workingPath = Path.Combine(workingTempDirectory, WorkingDirName);

      _identifierColumnName = "UNIQUEPART_ID";
    }

    /// <summary>Initializes a new instance of the <see cref="MetadataExtractor"/> class.</summary>
    /// <param name="dictConfigData">The dictionary configuration data.</param>
    /// <exception cref="MetadataExtractor">The directory {qualityDataDirectory}</exception>
    public MetadataExtractor(Dictionary<string, string> dictConfigData)
    {
      InternalLogWriter.LogInstance.WriteLine();
      InternalLogWriter.LogInstance.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss zzz"));

      _moduleSourceDirectory = dictConfigData[SettingsKeyModuleSource];
      if (!Directory.Exists(_moduleSourceDirectory))
        throw new ArgumentException($"The directory {_moduleSourceDirectory} for the key {SettingsKeyModuleSource} does not exist!");

      //if (new List<string>(Directory.EnumerateFiles(_qualityDataDirectory)).Count == 0)
      //  throw new ArgumentException($"The directory {_qualityDataDirectory} for the key {SettingsKeyQualityDataDirectory} is empty.");

      var qualityDataDestDirectory = dictConfigData[SettingsKeyModuleDestination];
      if (!Directory.Exists(qualityDataDestDirectory))
        throw new ArgumentException($"The directory {qualityDataDestDirectory} for the key {SettingsKeyModuleDestination} does not exist!");

      if (!CanWriteToPath(qualityDataDestDirectory))
        throw new ArgumentException($"The directory {qualityDataDestDirectory} for the key {SettingsKeyModuleDestination} does not allow write access.");

      _ciInputShare = dictConfigData[SettingsKeyModuleCiInputShare];
      if (!Directory.Exists(_ciInputShare))
        throw new ArgumentException($"The directory {_ciInputShare} for the key {SettingsKeyModuleCiInputShare} does not exist or access is denied!");

      if (!CanWriteToPath(_ciInputShare))
        throw new ArgumentException($"The directory {_ciInputShare} for the key {SettingsKeyModuleCiInputShare} does not allow write access.");

      _ixarAttributes = new IxarAttributes(dictConfigData);
      _listCreatedDirectories = new List<string>();

      _bundleSize = int.Parse(_ixarAttributes.GetSettings(BundleSize));

      _archivingItems = new Dictionary<string, ArchivingItem>();

      _filesWithDuplicateNames = new List<string>();

      _bundledZipMetaDataList = new List<Tuple<ZipMetadata, bool>>();

      //_printer = new InternalLogWriter(false);
      //_printer.SetLogFilePath(dictConfigData[SettingsKeyLogDirectory]);
      //_printer.SetLogFileNamePrefix(dictConfigData[SettingsKeyLogNamePrefix]);
      //_printer.WriteLogFNameInfoToConsole("results");
      //_printer.WriteLine();
      //_printer.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss zzz"));
    }

    #endregion Constructor(s)

    #region Public Methods


    public void Extract(IEnumerable<ExportDataRecord> exportDataRecordItems)
    {
      InternalLogWriter.LogInstance.WriteLine("Step 1: Extraction started:");

      // Performance measurements
      //var threadMeasure = new Thread(MeasureThroughput);
      _countArchives = 0;
      //threadMeasure.Start();

      _stopWatch = new Stopwatch();
      _stopWatch.Start();

      InternalLogWriter.LogInstance.WriteLine("Step 2: Extracting archiving items.");

      var archivingItems = new List<ArchivingItem>();

      foreach (var exportDataRecordItem in exportDataRecordItems)
      {
        archivingItems.Add(new ArchivingItem(exportDataRecordItem));
      }

      ExtractMultiple(archivingItems);

      //short.TryParse(_ixarAttributes.GetSettings(SettingsKeyIxarUniquePartsParseAddHours), out var hoursAddUpp);

      //var ciProdArchiveAccessor = new CiProdArchiveHandler(_ixarAttributes.GetSettings(SettingsKeyIxarConnectionString))
      //{
      //  IxarRestorePoint = _ixarAttributes.GetSettings(SettingsKeyIxarRestorePoint),
      //  IxarArchiveName = _ixarAttributes.GetSettings(SettingsKeyIxarArchiveName),
      //  TableNameUniquePartsParse = _ixarAttributes.GetSettings(SettingsKeyIxarTableNameUniquePartsParse),
      //  TableNameTOpcon = ViewNameTNexeed,
      //  DateTimeFormat = _ixarAttributes.GetSettings(SettingsKeyIxattrDatetimeformat) /*,
      //  HoursAddUniquePartParse = hoursAddUpp */
      //};

      //if (_ixarAttributes.GetSettings(SettingsKeyIxarVerifyArchiveFiles).ToUpper() == "TRUE")
      //  VerifyArchiveFiles(ciProdArchiveAccessor);
      //_stopWatch.Stop();

      Thread.Sleep(250);
      LogMeasurement();

      InternalLogWriter.LogInstance.WriteLine("Step 4: Extraction finished.");

      _countArchives = 0;
    }

    ///// <summary>Extracts the specified directory path.</summary>
    ///// <param name="directoryPath">The directory path.</param>
    //public void Extract(string directoryPath)
    //{
    //  InternalLogWriter.LogInstance.WriteLine("Step 1: Extraction started:");

    //  // Performance measurements
    //  //var threadMeasure = new Thread(MeasureThroughput);
    //  _countArchives = 0;
    //  //threadMeasure.Start();

    //  _stopWatch = new Stopwatch();
    //  _stopWatch.Start();
    //  var cachePath = _ixarAttributes.GetSettings(SettingsKeyModuleSourceCache);

    //  InternalLogWriter.LogInstance.WriteLine("Step 2: Start to move files to cache.");

    //  InternalLogWriter.LogInstance.WriteLine($"Start to move files from \"{directoryPath}\" to cache path \"{cachePath}\".");

    //  if (!Directory.Exists(cachePath))
    //    Directory.CreateDirectory(cachePath);
    //  _countCacheFiles = 0;
    //  MoveToCache(directoryPath, cachePath);

    //  InternalLogWriter.LogInstance.WriteLine("Step 3: Finished moving files to cache.");

    //  InternalLogWriter.LogInstance.WriteLine("Finished moving files to cache.");

    //  //ImportWithServiceBaseMethods(directoryPath);
    //  ExtractRecursive(cachePath);

    //  //short.TryParse(_ixarAttributes.GetSettings(SettingsKeyIxarUniquePartsParseAddHours), out var hoursAddUpp);

    //  var ciProdArchiveAccessor = new CiProdArchiveHandler(_ixarAttributes.GetSettings(SettingsKeyIxarConnectionString))
    //  {
    //    IxarRestorePoint = _ixarAttributes.GetSettings(SettingsKeyIxarRestorePoint),
    //    IxarArchiveName = _ixarAttributes.GetSettings(SettingsKeyIxarArchiveName),
    //    TableNameUniquePartsParse = _ixarAttributes.GetSettings(SettingsKeyIxarTableNameUniquePartsParse),
    //    TableNameTOpcon = ViewNameTNexeed,
    //    DateTimeFormat = _ixarAttributes.GetSettings(SettingsKeyIxattrDatetimeformat) /*,
    //    HoursAddUniquePartParse = hoursAddUpp */
    //  };

    //  //if (!ArchiveProcessSuccessfullyFinished(ciProdArchiveAccessor))
    //  //{
    //  //  InternalLogWriter.LogInstance.WriteLine("Not all parts could be archived.");
    //  //}
    //  //else
    //  //{
    //  //  InternalLogWriter.LogInstance.WriteLine("Archiving process successfully finished.");
    //  //}

    //  if (_ixarAttributes.GetSettings(SettingsKeyIxarVerifyArchiveFiles).ToUpper() == "TRUE")
    //    VerifyArchiveFiles(ciProdArchiveAccessor);
    //  _stopWatch.Stop();

    //  Thread.Sleep(250);
    //  LogMeasurement();

    //  InternalLogWriter.LogInstance.WriteLine("Step 7: Extraction finished.");

    //  _countArchives = 0;
    //}

    ///// <summary>Extracts the files</summary>
    //public void Extract()
    //{
    //  InternalLogWriter.LogInstance.WriteLine($"Start to create CI production archive compatible files from source directory \"{_qualityDataDirectory}\".");

    //  Extract(_qualityDataDirectory);

    //  InternalLogWriter.LogInstance.WriteLine($"Creation for directory \"{_qualityDataDirectory}\" finished.");
    //}

    protected void ExtractMultiple(IList<ArchivingItem> archivingItems)
    {
      var verifiedArchivingItems = new List<ArchivingItem>();
      var progressStepCount = _bundleSize / 10;

      InternalLogWriter.LogInstance.WriteLine($"Preparing {archivingItems.Count} zip archives to export to production archive.");

      var bundleArchiveCount = 0;
      _bundledZipMetaDataList.Clear();

      for (var idx = 0; idx < archivingItems.Count; idx++)
      {
        var archiveName = archivingItems[idx].ArchiveName;
        var zipMetadata = new ZipMetadata(archiveName, archivingItems[idx].ZipContent!);
        if (!zipMetadata.IsSuccessfullyCreated())
        {
          zipMetadata.ZipArchive?.Dispose();

          InternalLogWriter.LogInstance.WriteLine($"Invalid archive {archiveName} or no xml file found in archive!");
          HandleError(zipMetadata);
        }
        else
        {
          var executedSuccessfully = ExecuteParser(zipMetadata);
          zipMetadata.ZipArchive?.Dispose();

          if (executedSuccessfully)
          {
            verifiedArchivingItems.Add(archivingItems[idx]);

            _bundledZipMetaDataList.Add(new Tuple<ZipMetadata, bool>(zipMetadata, executedSuccessfully));
            bundleArchiveCount++;
          }
        }

        _countArchives++;

        //if (_countArchives % progressStepCount == 0)
        //  Console.Write(".");

        // If bundle size is reached or last zip archive was processed, check for CI production share consistency
        if ((bundleArchiveCount == _bundleSize) || (idx == (archivingItems.Count - 1)))
        {
          bundleArchiveCount = 0;

          //foreach (var currBundledZipMetaData in _bundledZipMetaDataList)
          //  MoveSourceToCategoryDirectories(currBundledZipMetaData.Item1, currBundledZipMetaData.Item2);

          _bundledZipMetaDataList.Clear();

          InternalLogWriter.LogInstance.WriteLine($"\n{_countArchives} zip archives processed.");

          if (idx == (archivingItems.Count - 1))
            ZipBundles(true);

          CopyDestinationFolderToCiInputShare(_workingPath, _ixarAttributes.GetSettings(SettingsKeyModuleCiInputShare));

          Directory.Delete(_workingPath, true);

          //ExtractToCiInputShare(verifiedArchivingItems, _ixarAttributes.GetSettings(SettingsKeyModuleCiInputShare));

          //short.TryParse(_ixarAttributes.GetSettings(SettingsKeyIxarUniquePartsParseAddHours), out var hoursAddUpp);

          var ciProdArchiveAccessor = new CiProdArchiveHandler(_ixarAttributes.GetSettings(SettingsKeyIxarConnectionString), _identifierColumnName)
          {
            IxarRestorePoint = _ixarAttributes.GetSettings(SettingsKeyIxarRestorePoint),
            IxarArchiveName = _ixarAttributes.GetSettings(SettingsKeyIxarArchiveName),
            //TableNameUniquePartsParse = _ixarAttributes.GetSettings(SettingsKeyIxarTableNameUniquePartsParse),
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

    #endregion Public Methods

    #region Protected Methods

    /// <summary>Copies the destination folder files to ci input share.</summary>
    protected void CopyDestinationFolderToCiInputShare(string zipBundlesDir, string ciInputShare)
    {
      try
      {
        foreach (var currFile in Directory.GetFiles(zipBundlesDir))
        {
          InternalLogWriter.LogInstance.WriteLine($"Copying created file \"{new FileInfo(currFile).Name}\" to \"{ciInputShare}\".");
          File.Copy(currFile, Path.Combine(ciInputShare, new FileInfo(currFile).Name), true);

          // Create corresponding empty ".log" file to show, that zip file can be processed. 
          var streamWriterLog = File.CreateText(Path.Combine(ciInputShare, string.Concat(Path.GetFileNameWithoutExtension(new FileInfo(currFile).Name), ".log")));
          streamWriterLog.Close();
        }
      }
      catch (Exception exc)
      {
        InternalLogWriter.LogInstance.WriteLine($"Could not copy zip files from \"{zipBundlesDir}\" to CI Input Share \"{ciInputShare}\", because of \"{exc.Message}\".");
        throw;
      }
    }

    protected void ExtractToCiInputShare(IList<ArchivingItem> verifiedArchivingItems, string ciInputShare)
    {
      foreach (var currArchivingItem in verifiedArchivingItems)
      {
        InternalLogWriter.LogInstance.WriteLine($"Extracting zip file \"{currArchivingItem.ArchiveName}\" to \"{ciInputShare}\".");

        try
        {
          var zipFileStream = File.Create(Path.Combine(ciInputShare, $"{currArchivingItem.ArchiveName}.zip"));
          zipFileStream.Write(currArchivingItem.ZipContent);
          zipFileStream.Flush();

          // Create corresponding empty ".log" file to show, that zip file can be processed. 
          var streamWriterLog = File.CreateText(Path.Combine(ciInputShare, string.Concat(Path.GetFileNameWithoutExtension(currArchivingItem.ArchiveName), ".log")));
          streamWriterLog.Close();
        }
        catch (Exception exc)
        {
          InternalLogWriter.LogInstance.WriteLine(
            $"Could not extract zip file \"{currArchivingItem.ArchiveName}.zip\" to CI Input Share \"{ciInputShare}\", because of \"{exc.Message}\".");
          throw;
        }
      }
    }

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
        //ciProdArchiveAccessor.RefreshUniquePartsLightTable(_archivingItems.Values);

        //var parserSuccessPath = _ixarAttributes.GetSettings(SettingsKeyModuleDestinationRawdataSuccessful);
        //var ciProcessSuccessPath = _ixarAttributes.GetSettings(SettingsKeyModuleDestinationCiProcessSuccessful);
        //var ciProcessFailedPath = _ixarAttributes.GetSettings(SettingsKeyModuleDestinationCiProcessFailed);

        //if (!Directory.Exists(ciProcessFailedPath))
        //  Directory.CreateDirectory(ciProcessFailedPath);

        //if (!Directory.Exists(ciProcessSuccessPath))
        //  Directory.CreateDirectory(ciProcessSuccessPath);

        //// Copy all files related to current bundle to CI process failed directory first.
        //foreach (var curArchivingItem in _archivingItems.Values)
        //{
        //  var curFName = Path.Combine(parserSuccessPath, curArchivingItem.ArchiveName);

        //  try
        //  {
        //    // Copy files to CI process failed directory.
        //    if (File.Exists(curFName))
        //      File.Copy(curFName, Path.Combine(ciProcessFailedPath, new FileInfo(curFName).Name), true);
        //  }
        //  catch (Exception exc)
        //  {
        //    InternalLogWriter.LogInstance.WriteLine($"Error copying parser success files to CI process failed directory: \"{exc.Message}\".");
        //    throw;
        //  }
        //}

        message = $"Waiting for CI production archive to process files within time out of {ciProdArchiveTimeOutMinutes} minutes.";
        InternalLogWriter.LogInstance.WriteLine($"Step 5: {message}");

        stopWatchTimeOut.Start();

        List<ArchivingItem>? failedArchivingItems;

        do
        {
          Thread.Sleep(5000);
          failedArchivingItems = new List<ArchivingItem>(ciProdArchiveAccessor.GetFailedArchivingItems(_archivingItems.Values, ciProdArchiveAccessor.IdentifierColumnName));

        } while (failedArchivingItems.Any() && (stopWatchTimeOut.Elapsed.TotalMinutes < ciProdArchiveTimeOutMinutes));

        stopWatchTimeOut.Stop();

        //var succeededFiles = new List<FileInfo>(new DirectoryInfo(ciProcessFailedPath).GetFiles());
        //var succeededFileNames = new List<string>(from sfn in succeededFiles select sfn.Name);

        if (failedArchivingItems.Any())
        {
          InternalLogWriter.LogInstance.WriteLine("The following parts have not been imported successfully:");

          foreach (var curFailedArchivingItem in failedArchivingItems)
          {
            InternalLogWriter.LogInstance.WriteLine($"Identifier: {curFailedArchivingItem.Identifier}," +
                                                    $"ResultDate: {curFailedArchivingItem.ResultDate}, ArchiveName: {curFailedArchivingItem.ArchiveName}");

            var failedArchiveName = new FileInfo(curFailedArchivingItem.ArchiveName).Name;

            //if (succeededFileNames.Contains(failedArchiveName))
            //  succeededFileNames.Remove(failedArchiveName);
          }
        }

        //foreach (var currSucceededFileName in succeededFileNames)
        //{
        //  try
        //  {
        //    // Move succeeded files to CI process success directory.
        //    File.Move(Path.Combine(ciProcessFailedPath, currSucceededFileName), Path.Combine(ciProcessSuccessPath, currSucceededFileName));
        //  }
        //  catch (Exception exc)
        //  {
        //    InternalLogWriter.LogInstance.WriteLine($"Error moving CI process failed to success directory: \"{exc.Message}\".");
        //    throw;
        //  }
        //}

        successfullyFinished = !failedArchivingItems.Any();

        _archivingItems.Clear();

        //_printer.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss zzz"));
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
          if (!sourcePath.Equals(_ixarAttributes.GetSettings(SettingsKeyModuleSource)))
            Directory.Delete(sourcePath);
        }
        catch (Exception exc)
        {
          InternalLogWriter.LogInstance.WriteLine($"Cannot delete path \"{sourcePath}\", because of \"{exc.Message}\".");
        }
      }
    }

//    /// <summary>Extracts the recursive.</summary>
//    /// <param name="directoryPath">The directory path.</param>
//    protected void ExtractRecursive(string directoryPath)
//    {
//#if RecursiveEnabled
//      var childDirectories = Directory.GetDirectories(directoryPath);
//      foreach (var child in childDirectories)
//        ExtractRecursive(child);
//#endif  // RecursiveEnabled

//      var progressStepCount = _bundleSize / 10;
//      var zipArchives = Directory.GetFiles(directoryPath, "*.zip");

//      InternalLogWriter.LogInstance.WriteLine($"Found {zipArchives.Length} zip archives.");

//      var bundleArchiveCount = 0;
//      _bundledZipMetaDataList.Clear();

//      for (var idx = 0; idx < zipArchives.Length; idx++)
//      {
//        var archivePath = zipArchives[idx];
//        var zipMetadata = new ZipMetadata(archivePath);
//        if (!zipMetadata.IsSuccessfullyCreated())
//        {
//          zipMetadata.ZipArchive?.Dispose();

//          InternalLogWriter.LogInstance.WriteLine($"Can not read archive {archivePath} or no xml file found in archive!");
//          HandleError(zipMetadata);
//        }
//        else
//        {
//          var executedSuccessfully = ExecuteParser(zipMetadata);
//          zipMetadata.ZipArchive?.Dispose();

//          if (executedSuccessfully)
//          {
//            _bundledZipMetaDataList.Add(new Tuple<ZipMetadata, bool>(zipMetadata, executedSuccessfully));
//            bundleArchiveCount++;
//          }
//        }

//        _countArchives++;

//        //if (_countArchives % progressStepCount == 0)
//        //  Console.Write(".");

//        // If bundle size is reached or last zip archive was processed, check for CI production share consistency
//        if ((bundleArchiveCount == _bundleSize) || (idx == (zipArchives.Length - 1)))
//        {
//          bundleArchiveCount = 0;

//          foreach (var currBundledZipMetaData in _bundledZipMetaDataList)
//            MoveSourceToCategoryDirectories(currBundledZipMetaData.Item1, currBundledZipMetaData.Item2);

//          _bundledZipMetaDataList.Clear();

//          InternalLogWriter.LogInstance.WriteLine($"\n{_countArchives} zip archives processed.");

//          if (idx == (zipArchives.Length - 1))
//            ZipBundles(true);

//          CopyDestinationFolderToCiInputShare();

//          //short.TryParse(_ixarAttributes.GetSettings(SettingsKeyIxarUniquePartsParseAddHours), out var hoursAddUpp);

//          var ciProdArchiveAccessor = new CiProdArchiveHandler(_ixarAttributes.GetSettings(SettingsKeyIxarConnectionString))
//          {
//            IxarRestorePoint = _ixarAttributes.GetSettings(SettingsKeyIxarRestorePoint),
//            IxarArchiveName = _ixarAttributes.GetSettings(SettingsKeyIxarArchiveName),
//            TableNameUniquePartsParse = _ixarAttributes.GetSettings(SettingsKeyIxarTableNameUniquePartsParse),
//            TableNameTOpcon = ViewNameTNexeed,
//            DateTimeFormat = _ixarAttributes.GetSettings(SettingsKeyIxattrDatetimeformat) /*,
//            HoursAddUniquePartParse = hoursAddUpp */
//          };

//          if (!ArchiveProcessSuccessfullyFinished(ciProdArchiveAccessor))
//            InternalLogWriter.LogInstance.WriteLine("Step 6: Not all parts could be archived.");
//          else
//            InternalLogWriter.LogInstance.WriteLine("Step 6: Archiving process successfully finished.");
//        }
//      }
//    }

    /// <summary>Handles the error.</summary>
    /// <param name="zipMetadata">The zip metadata.</param>
    protected void HandleError(ZipMetadata zipMetadata)
    {
      //MoveSourceToCategoryDirectories(zipMetadata, false);
    }

    /// <summary>Executes the parser.</summary>
    /// <param name="zipMetadata">The zip metadata.</param>
    /// <returns><c>true</c> if successful; otherwise <c>false</c></returns>
    protected bool ExecuteParser(ZipMetadata zipMetadata)
    {
      var resultInitIxar = InitIxarAttributes(zipMetadata);
      if (!resultInitIxar)
        return false;

      var resultDirectoryCreation = CreateAdditionalArchiveFiles(zipMetadata);
      _numberOfCreatedDirectories++;

      if (resultDirectoryCreation)
        ZipBundles();

      return resultDirectoryCreation;
    }

    /// <summary>Copies the source to category directories.</summary>
    /// <param name="zipMetadata">The zip metadata.</param>
    /// <param name="wasSuccessful">if set to <c>true</c> previous steps were successful.</param>
    protected void MoveSourceToCategoryDirectories(ZipMetadata zipMetadata, bool wasSuccessful)
    {
      var destinationSettingsKey = wasSuccessful ? SettingsKeyModuleDestinationRawdataSuccessful : SettingsKeyModuleDestinationRawdataFailed;

      var zipPath = zipMetadata.ZipPath;
      if (string.IsNullOrEmpty(zipPath) || (zipPath.Length > 255))
      {
        InternalLogWriter.LogInstance.WriteLine($"Zip path \"{zipPath}\" is not provided or too long.");
        return;
      }

      var rootSourceDirectory = _ixarAttributes.GetSettings(SettingsKeyModuleSourceCache);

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

      zipMetadata.ZipArchive!.Dispose();

      var destinationDirectory = Path.Combine(destinationPathRawData, nestedDirectoryPath ?? string.Empty, archiveName);

      File.Move(zipMetadata.ZipPath, destinationDirectory);
    }

    ///// <summary>Executes the specified zip metadata.</summary>
    ///// <param name="zipMetadata">The zip metadata.</param>
    ///// <returns><c>true</c> if successful; otherwise <c>false</c></returns>
    //protected bool ExecuteInternal(ZipMetadata zipMetadata)
    //{
    //  var resultInitIxar = InitIxarAttributes(zipMetadata);
    //  if (!resultInitIxar)
    //    return false;

    //  var resultDirectoryCreation = CreateDirectoryWithFiles(zipMetadata.ZipPath);
    //  _numberOfCreatedDirectories++;

    //  if (resultDirectoryCreation)
    //    ZipBundles();

    //  return resultDirectoryCreation;
    //}

    /// <summary>Initializes the ixar attributes.</summary>
    /// <param name="zipMetadata">The zip metadata.</param>
    /// <returns><c>true</c> if successful; otherwise <c>false</c></returns>
    protected bool InitIxarAttributes(ZipMetadata zipMetadata)
    {
      _ixarAttributes.ClearDynamicData();

      _ixarAttributes.CommandsComp = $"{Path.GetFileNameWithoutExtension(zipMetadata.XmlFileEntry!.Name).Replace(' ', '_')}.zip ZIP {zipMetadata.ArchiveName}";
      //_ixarAttributes.CommandsComp = string.Format("{0}.zip ZIP {0}.zip", Path.GetFileNameWithoutExtension(zipMetadata.XmlFileEntry!.Name).Replace(' ', '_'));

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

      //if (zipMetadata.XmlFileEntry.Name.Contains(" "))
      //{
      //  RenameZipEntry(zipMetadata, zipMetadata.XmlFileEntry.FullName, zipMetadata.XmlFileEntry.FullName.Replace(' ', '_'));
      //}

      //zipMetadata.ZipArchive!.Dispose();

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

    protected bool CreateAdditionalArchiveFiles(ZipMetadata zipMetadata)
    {
      var archiveNameWithoutExtension = Path.GetFileNameWithoutExtension(zipMetadata.ArchiveName);

      var destinationDirectory = Path.Combine(_workingPath, archiveNameWithoutExtension);
      if (Directory.Exists(destinationDirectory))
      {
        InternalLogWriter.LogInstance.WriteLine($"Extraction Failed! Directory '{destinationDirectory}' exists!");
        return false;
      }

      Directory.CreateDirectory(destinationDirectory);

      var newZipPath = Path.Combine(destinationDirectory, zipMetadata.ArchiveName);
      var stream = File.Create(newZipPath);
      stream.Write(zipMetadata.ZipData);
      stream.Close();

      //foreach (var entry in zipArchive.Entries)
      //{
      //  entry.ExtractToFile(Path.Combine(destinationDirectory, entry.Name));
      //}

      _listCreatedDirectories.Add(destinationDirectory);

      using (var streamWriter = File.CreateText(Path.Combine(destinationDirectory, "COMMANDS")))
        streamWriter.Write(GetCommandsFileString());

      using (var streamWriter = File.CreateText(Path.Combine(destinationDirectory, "IXATTR")))
        streamWriter.Write(GetIxattrFileString());

      var fileStream = File.Create(Path.Combine(destinationDirectory, "LOG"));
      fileStream.Close();

      //if (_archivingItems.ContainsKey(_ixarAttributes.GetAttribute(AttrUniquepartId)))
      //{
      //  var destinationPathRawDataFailed = _ixarAttributes.GetSettings(SettingsKeyModuleDestinationRawdataFailed);
      //  if (!Directory.Exists(destinationPathRawDataFailed))
      //    Directory.CreateDirectory(destinationPathRawDataFailed);

      //  File.Move(archivePath, Path.Combine(destinationPathRawDataFailed, new FileInfo(archivePath).Name));

      //  return false;
      //}
      //else
      //{
        _archivingItems.Add(Path.GetFileNameWithoutExtension(zipMetadata.ArchiveName), new ArchivingItem(identifier: _ixarAttributes.GetAttribute(AttrUniquepartId),
          resultDate: DateTime.Parse(_ixarAttributes.GetAttribute(AttrResultDateUtc)), zipMetadata.ArchiveName));

        return true;
      //}
    }

    /// <summary>Creates the directory with files.</summary>
    /// <param name="archivePath">The archive path.</param>
    /// <returns><c>true</c> if successful; otherwise <c>false</c></returns>
    /// <exception cref="ArgumentNullException">archivePath</exception>
    protected bool CreateDirectoryWithFiles(string archivePath)
    {
      if (archivePath == null)
        throw new ArgumentNullException(nameof(archivePath));

      var destinationPath = _ixarAttributes.GetSettings(SettingsKeyModuleDestination);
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
        var destinationPathRawDataFailed = _ixarAttributes.GetSettings(SettingsKeyModuleDestinationRawdataFailed);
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

    ///// <summary>Renames the zip entry.</summary>
    ///// <param name="zipMetadata"> The zip meta data.</param>
    ///// <param name="oldName">The old entry name.</param>
    ///// <param name="newName">The new entry name.</param>
    //internal static void RenameZipEntry(ZipMetadata zipMetadata, string oldName, string newName)
    //{
    //  zipMetadata.ZipArchive?.Dispose();

    //  using (var archive = ZipFile.Open(zipMetadata.ZipPath, ZipArchiveMode.Update))
    //  {
    //    var oldEntry = archive.GetEntry(oldName);
    //    var newEntry = archive.CreateEntry(newName);

    //    using (var oldStream = oldEntry?.Open())
    //    using (var newStream = newEntry.Open())
    //      oldStream?.CopyTo(newStream);

    //    oldEntry?.Delete();
    //  }

    //  zipMetadata.ReOpenZipForRead();
    //}

    #region BUNDLING

    /// <summary>Zips the bundles.</summary>
    /// <param name="skipCondition">if set to <c>true</c> skip condition.</param>
    protected void ZipBundles(bool skipCondition = false)
    {
      if ((!skipCondition && (_numberOfCreatedDirectories % _bundleSize != 0)) || (_listCreatedDirectories.Count == 0))
        return;

      var bundleProductPrefix = _ixarAttributes.GetSettings(BundleProductPrefix);
      var uuid = Guid.NewGuid().ToString();
      uuid = uuid.Replace("-", "");

      var random = new Random();
      for (var idx = 0; idx < 4; idx++)
      {
        var character = (random.Next() % 2 == 0) ? (char)random.Next(65, 90) : (char)random.Next(97, 122);
        uuid += character;
      }

      var bundlePath = Path.Combine(_workingPath, $"{bundleProductPrefix}_{uuid}");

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
      builder.AppendLine($"DOCIDATTR {ixarDatabaseLink}|docid|1|{_ixarAttributes.GetSettings(SettingsKeyIxattrDocid)}|");
      builder.AppendLine($"ARCHIVIDATTR {ixarDatabaseLink}|archivid|1|{_ixarAttributes.GetSettings(SettingsKeyIxattrArchivid)}|");
      builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|docformat|1|{_ixarAttributes.GetSettings(SettingsKeyIxattrDocformat)}|");
      builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|archdate|3|{_ixarAttributes.GetSettings(SettingsKeyIxattrArchdate)}|");
      builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|UNIQUEPART_ID|1|{_ixarAttributes.GetAttribute(AttrUniquepartId)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrSerialNumber)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|SERIAL_NUMBER|1|{_ixarAttributes.GetAttribute(AttrSerialNumber)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrSerialNumberDateUtc)))
      {
        var timeStampString = _ixarAttributes.GetAttribute(AttrSerialNumberDateUtc).Replace('T', ' ').Replace("+", " +");
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|SERIAL_NUMBER_DATE|3|TO_TIMESTAMP_TZ('{timeStampString}', '{dateTimeFormat}')|");
      }

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrOrderId)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|ORDER_ID|1|{_ixarAttributes.GetAttribute(AttrOrderId)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrPartAttribute)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|PART_ATTRIBUTE|1|{_ixarAttributes.GetAttribute(AttrPartAttribute)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrTypeNumber)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|TYPE_NUMBER|1|{_ixarAttributes.GetAttribute(AttrTypeNumber)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrTypeVariant)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|TYPE_VARIANT|1|{_ixarAttributes.GetAttribute(AttrTypeVariant)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrResultDateUtc)))
      {
        var timeStampString = _ixarAttributes.GetAttribute(AttrResultDateUtc).Replace('T', ' ').Replace("+", " +");
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|RESULT_DATE|3|TO_TIMESTAMP_TZ('{timeStampString}', '{dateTimeFormat}')|");
      }

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrResultState)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|RESULT_STATE|1|{_ixarAttributes.GetAttribute(AttrResultState)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrBatch)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|BATCH|1|{_ixarAttributes.GetAttribute(AttrBatch)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrLastKnownProcNo)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|LASTKNOWN_PROC_NO|1|{_ixarAttributes.GetAttribute(AttrLastKnownProcNo)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrLastKnownLocation)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|LASTKNOWNLOCATION|1|{_ixarAttributes.GetAttribute(AttrLastKnownLocation)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrPartClass)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|PART_CLASS|1|{_ixarAttributes.GetAttribute(AttrPartClass)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrRelease)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|RELEASE|1|{_ixarAttributes.GetAttribute(AttrRelease)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrPackageId)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|PACKAGE_ID|1|{_ixarAttributes.GetAttribute(AttrPackageId)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrPackagingResultDateUtc)))
      {
        var timeStampString = _ixarAttributes.GetAttribute(AttrPackagingResultDateUtc).Replace('T', ' ').Replace("+", " +");
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|PACKAGING_RESULT_DATE|3|TO_TIMESTAMP_TZ('{timeStampString}', '{dateTimeFormat}')|");
      }

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(AttrProduct)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|PRODUCT|1|{_ixarAttributes.GetAttribute(AttrProduct)}|");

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

      /// <summary>
      /// Initializes a new instance of the <see cref="IxarAttributes" /> class.
      /// </summary>
      /// <param name="moduleConfigJson">The module configuration json.</param>
      public IxarAttributes(JsonDocument moduleConfigJson)
      {
        _dictDynamicData = new Dictionary<string, string>();
        _dictConfigData = new Dictionary<string, string>();

        FillConfigDataFromModuleConfig(moduleConfigJson);

        FillConfigDataForTesting();
      }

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


      #region Private Methods

      private void FillConfigDataFromModuleConfig(JsonDocument moduleConfigJson)
      {
        var value = moduleConfigJson;
      }

      private void FillConfigDataForTesting()
      {
        _dictConfigData.Add(SettingsKeyIxattrDatabaselink, "T_NEXEED_TEST");
        _dictConfigData.Add(SettingsKeyIxattrDocformat, "application/x-zip-compressed");
        _dictConfigData.Add(SettingsKeyIxattrArchdate, "to_date(sysdate)");
        _dictConfigData.Add(SettingsKeyIxattrDocid, "%s");
        _dictConfigData.Add(SettingsKeyIxattrArchivid, "%s");
        _dictConfigData.Add(SettingsKeyIxattrDatetimeformat, "YYYY-MM-DD HH24:MI:SS.FF TZH:TZM");

        _dictConfigData.Add(SettingsKeyIxarCiProdArchiveTimeOutMinutes, "2880");
        _dictConfigData.Add(SettingsKeyIxarVerifyArchiveFiles, "true");
        _dictConfigData.Add(SettingsKeyIxarExportSystemKey, "Export1");
        _dictConfigData.Add(SettingsKeyIxarRestorePoint, "http://RB-ARC-AS-Q01.de.bosch.com:8080/archive?get&amp;pVersion=0045&amp;contRep={0}&amp;docId={1}");
        _dictConfigData.Add(SettingsKeyIxarArchiveName, "ZM");
        _dictConfigData.Add(SettingsKeyIxarTableNameUniquePartsParse, "UNIQUEPARTS_PARSE");
        _dictConfigData.Add(SettingsKeyIxarConnectionString, "Data Source=ATMO1ORA12.de.bosch.com:1521/NEXEED;Persist Security Info=True;User Id=ARCHIVE_RBEM;Password=Caro11RBEM;Enlist=true;HA events=true;Min Pool Size=10;Decr Pool Size=3;Connection Lifetime=180;Connection Timeout=60;Validate Connection=true");
        _dictConfigData.Add(SettingsKeyIxarTempDir, @"C:\Temp\ArchivingBridgeTest\WorkingTmpDir");

        _dictConfigData.Add(SettingsKeyCommandsDoctype, "application/x-zip-compressed");
        //_dictConfigData.Add(SettingsKeyCommandsRetentionPeriod, ""); <-- Should not be used as it limits the time an archive document is available in prod. archive.
        _dictConfigData.Add(SettingsKeyCommandsArchivid, "ZM");

        _dictConfigData.Add(SettingsKeyModuleSource, @"C:\Temp\ArchivingBridgeTest\Source");
        _dictConfigData.Add(SettingsKeyModuleSourceCache, @"C:\Temp\ArchivingBridgeTest\SourceCache");
        _dictConfigData.Add(SettingsKeyModuleDestination, @"C:\Temp\ArchivingBridgeTest\Destination");
        _dictConfigData.Add(SettingsKeyModuleDestinationRawdataSuccessful, @"C:\Temp\ArchivingBridgeTest\Result\successful");
        _dictConfigData.Add(SettingsKeyModuleDestinationRawdataFailed, @"C:\Temp\ArchivingBridgeTest\Result\failed");
        _dictConfigData.Add(SettingsKeyModuleCiInputShare, @"\\rb-arc-ps-q01.de.bosch.com\Opcon_test_zip");
          
        //_dictConfigData.Add(SettingsKeyModuleCiInputShare, @"C:\Temp\ArchivingBridgeTest\CiInputShare");

        _dictConfigData.Add(BundleSize, "5000");
        _dictConfigData.Add(BundleProductPrefix, "Qd_FeP_Cp4");
      }

      #endregion Private Methods
    }
  }
}
