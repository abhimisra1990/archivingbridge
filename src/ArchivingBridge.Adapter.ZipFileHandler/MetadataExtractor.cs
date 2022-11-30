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
    private List<Tuple<ZipMetadata, bool>> _bundledZipMetaDataList;
    private long _numberOfCreatedDirectories;
    private long _countArchives;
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

    private const string SettingsKeyIxattrDbTableName = "IXATTR.DATABASETABLENAME";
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

    private const string TestFName = "QdeTestFile1.tst";
    private const string ViewNameTNexeed = "V_NEXEED_ARC";

    #endregion Constants

    #region Properties

    protected string WorkingDirName { get; } = String.Empty;

    #endregion Properties

    #region Constructor(s)

    /// <summary>
    /// Initializes a new instance of the <see cref="MetadataExtractor"/> class.
    /// </summary>
    /// <param name="moduleConfigJson">The module configuration json.</param>
    /// <param name="logger">The logger.</param>
    /// <exception cref="System.ArgumentException">
    /// The directory {workingTempDirectory} for the key {SettingsKeyIxarTempDir} does not exist!
    /// or
    /// The directory {workingTempDirectory} for the key {SettingsKeyIxarTempDir} does not allow write access.
    /// or
    /// The directory {_ciInputShare} for the key {SettingsKeyModuleCiInputShare} does not exist or access is denied!
    /// or
    /// The directory {_ciInputShare} for the key {SettingsKeyModuleCiInputShare} does not allow write access.
    /// </exception>
    public MetadataExtractor(JsonDocument moduleConfigJson, ILogger logger)
    {
      _logger = logger;

      _logger.LogInformation(DateTime.Now.ToString("Extracting metadate started at: yyyy-MM-dd HH:mm:ss zzz."));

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

      _bundledZipMetaDataList = new List<Tuple<ZipMetadata, bool>>();

      WorkingDirName = $"wd_{Guid.NewGuid():N}";

      _workingPath = Path.Combine(workingTempDirectory, WorkingDirName);

      _identifierColumnName = "UNIQUEPART_ID";
    }

    #endregion Constructor(s)

    #region Public Methods

    /// <summary>
    /// Extracts the specified export data record items.
    /// </summary>
    /// <param name="exportDataRecordItems">The export data record items.</param>
    public void Extract(IEnumerable<ExportDataRecord> exportDataRecordItems)
    {
      _logger.LogInformation("Step 1: Extraction started:");

      _countArchives = 0;

      _stopWatch = new Stopwatch();
      _stopWatch.Start();

      _logger.LogInformation("Step 2: Extracting archiving items.");

      var archivingItems = new List<ArchivingItem>();

      foreach (var exportDataRecordItem in exportDataRecordItems)
      {
        archivingItems.Add(new ArchivingItem(exportDataRecordItem));
      }

      ExtractMultiple(archivingItems);

      Thread.Sleep(250);
      LogMeasurement();

      _logger.LogInformation("Step 3: Extraction finished.");

      _countArchives = 0;
    }

    protected void ExtractMultiple(IList<ArchivingItem> archivingItems)
    {
      var verifiedArchivingItems = new List<ArchivingItem>();
      var progressStepCount = _bundleSize / 10;

      _logger.LogInformation($"Preparing {archivingItems.Count} zip archives to export to production archive.");

      var bundleArchiveCount = 0;
      _bundledZipMetaDataList.Clear();

      for (var idx = 0; idx < archivingItems.Count; idx++)
      {
        var archiveName = archivingItems[idx].ArchiveName;
        var zipMetadata = new ZipMetadata(_logger, archiveName, archivingItems[idx].ZipContent!);
        if (!zipMetadata.IsSuccessfullyCreated())
        {
          zipMetadata.ZipArchive?.Dispose();

          _logger.LogWarning($"Invalid archive {archiveName} or no xml file found in archive!");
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

        // If bundle size is reached or last zip archive was processed, check for CI production share consistency
        if ((bundleArchiveCount == _bundleSize) || (idx == (archivingItems.Count - 1)))
        {
          bundleArchiveCount = 0;

          _bundledZipMetaDataList.Clear();

          _logger.LogInformation($"\n{_countArchives} zip archives processed.");

          if (idx == (archivingItems.Count - 1))
            ZipBundles(true);

          CopyDestinationFolderToCiInputShare(_workingPath, _ixarAttributes.GetSettings(SettingsKeyModuleCiInputShare));

          Directory.Delete(_workingPath, true);

          //short.TryParse(_ixarAttributes.GetSettings(SettingsKeyIxarUniquePartsParseAddHours), out var hoursAddUpp);

          var ciProdArchiveAccessor = new CiProdArchiveHandler(_logger, _ixarAttributes.GetSettings(SettingsKeyIxarConnectionString), _identifierColumnName)
          {
            IxarRestorePoint = _ixarAttributes.GetSettings(SettingsKeyIxarRestorePoint),
            IxarArchiveName = _ixarAttributes.GetSettings(SettingsKeyIxarArchiveName),
            TableNameTNexeed = _ixarAttributes.GetSettings(SettingsKeyIxattrDbTableName),
            //TableNameTOpcon = ViewNameTNexeed,
            DateTimeFormat = _ixarAttributes.GetSettings(SettingsKeyIxattrDatetimeformat) /*,
            HoursAddUniquePartParse = hoursAddUpp */
          };

          if (!ArchiveProcessSuccessfullyFinished(ciProdArchiveAccessor))
            _logger.LogWarning("Step 6: Not all parts could be archived.");
          else
            _logger.LogInformation("Step 6: Archiving process successfully finished.");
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
          _logger.LogInformation($"Copying created file \"{new FileInfo(currFile).Name}\" to \"{ciInputShare}\".");
          File.Copy(currFile, Path.Combine(ciInputShare, new FileInfo(currFile).Name), true);

          // Create corresponding empty ".log" file to show, that zip file can be processed. 
          var streamWriterLog = File.CreateText(Path.Combine(ciInputShare, string.Concat(Path.GetFileNameWithoutExtension(new FileInfo(currFile).Name), ".log")));
          streamWriterLog.Close();
        }
      }
      catch (Exception exc)
      {
        _logger.LogError($"Could not copy zip files from \"{zipBundlesDir}\" to CI Input Share \"{ciInputShare}\", because of \"{exc.Message}\".");
        throw;
      }
    }

    /// <summary>Logs the measurement.</summary>
    protected void LogMeasurement()
    {
      // Calculate throughput
      var elapsedMilliseconds = _stopWatch.ElapsedMilliseconds;
      var archivesPerTime = (_countArchives / ((double)elapsedMilliseconds / 1000));
      _logger.LogInformation($"Totally {_countArchives} archives in {elapsedMilliseconds} ms. Rate: {archivesPerTime} archives/sec");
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
      _logger.LogInformation(message);

      try
      {
        message = $"Waiting for CI production archive to process files within time out of {ciProdArchiveTimeOutMinutes} minutes.";
        _logger.LogInformation($"Step 5: {message}");

        stopWatchTimeOut.Start();

        List<ArchivingItem>? failedArchivingItems;

        do
        {
          Thread.Sleep(5000);
          failedArchivingItems = new List<ArchivingItem>(ciProdArchiveAccessor.GetFailedArchivingItems(_archivingItems.Values, ciProdArchiveAccessor.IdentifierColumnName));

        } while (failedArchivingItems.Any() && (stopWatchTimeOut.Elapsed.TotalMinutes < ciProdArchiveTimeOutMinutes));

        stopWatchTimeOut.Stop();

        if (failedArchivingItems.Any())
        {
          _logger.LogWarning("The following parts have not been imported successfully:");

          foreach (var curFailedArchivingItem in failedArchivingItems)
          {
            _logger.LogWarning($"Identifier: {curFailedArchivingItem.Identifier}," +
                               $"ResultDate: {curFailedArchivingItem.ResultDate}, ArchiveName: {curFailedArchivingItem.ArchiveName}");
          }
        }

        successfullyFinished = !failedArchivingItems.Any();

        _archivingItems.Clear();

        _logger.LogInformation($"Extraction finished at: {DateTime.Now:yyyy-MM-dd HH:mm:ss zzz}.");
      }
      catch (Exception exc)
      {
        _logger.LogError($"CI production archive processing error \"{exc.Message}\" occured.");

        successfullyFinished = false;
      }

      message = $"CI production archive processing {(successfullyFinished ? "succeeded" : "failed")}. {(!successfullyFinished ? "\nSee details in result log file." : "")}";
      _logger.LogInformation(message);

      return successfullyFinished;
    }

    /// <summary>Verifies the archive files.</summary>
    /// <returns><c>true</c>, if successful, otherwise <c>false</c></returns>
    protected bool VerifyArchiveFiles(CiProdArchiveHandler ciProdArchiveAccessor)
    {
      var lastTwentyDocIds = ciProdArchiveAccessor.GetLastTwentyDocIds();

      if (!ciProdArchiveAccessor.VerifyArchiveFiles(lastTwentyDocIds))
      {
        _logger.LogWarning($"Import wasn't successful, because verification failed.");
        return false;
      }
      else
      {
        _logger.LogInformation($"Import was successful.");
        return true;
      }
    }

    #endregion Import With Service Base Methods

    /// <summary>Handles the error.</summary>
    /// <param name="zipMetadata">The zip metadata.</param>
    protected void HandleError(ZipMetadata zipMetadata)
    {
      //TODO: Store ExportState.Failed into export buffer db.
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
            _logger.LogError($"Extraction Failed! Tag {tagFilter.Key} does not exist in {zipMetadata.ArchiveName}");
            return false;
          }

          foreach (var attributeName in tagFilter.Value)
            _ixarAttributes.AddAttribute(attributeName, reader[attributeName]);
        }
      }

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

    /// <summary>
    /// Creates the additional archive files.
    /// </summary>
    /// <param name="zipMetadata">The zip metadata.</param>
    /// <returns><c>true</c>, if successful; otherwise <c>false</c></returns>
    protected bool CreateAdditionalArchiveFiles(ZipMetadata zipMetadata)
    {
      var archiveNameWithoutExtension = Path.GetFileNameWithoutExtension(zipMetadata.ArchiveName);

      var destinationDirectory = Path.Combine(_workingPath, archiveNameWithoutExtension);
      if (Directory.Exists(destinationDirectory))
      {
        _logger.LogError($"Extraction Failed! Directory '{destinationDirectory}' exists!");
        return false;
      }

      Directory.CreateDirectory(destinationDirectory);

      var newZipPath = Path.Combine(destinationDirectory, zipMetadata.ArchiveName);
      var stream = File.Create(newZipPath);
      stream.Write(zipMetadata.ZipData);
      stream.Close();

      _listCreatedDirectories.Add(destinationDirectory);

      using (var streamWriter = File.CreateText(Path.Combine(destinationDirectory, "COMMANDS")))
        streamWriter.Write(GetCommandsFileString());

      using (var streamWriter = File.CreateText(Path.Combine(destinationDirectory, "IXATTR")))
        streamWriter.Write(GetIxattrFileString());

      var fileStream = File.Create(Path.Combine(destinationDirectory, "LOG"));
      fileStream.Close();

      _archivingItems.Add(Path.GetFileNameWithoutExtension(zipMetadata.ArchiveName), new ArchivingItem(identifier: _ixarAttributes.GetAttribute(AttrUniquepartId),
        resultDate: DateTime.Parse(_ixarAttributes.GetAttribute(AttrResultDateUtc)), zipMetadata.ArchiveName));

      return true;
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
          _logger.LogError($"Could not create directory \"{bundlePath}\", because of \"{exc.Message}\".");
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
          _logger.LogError($"Could not move directory \"{sourceDirectoryPath}\" to \"{bundlePath}\", because of \"{exc.Message}\".");
          throw;
        }
      }

      try
      {
        ZipFile.CreateFromDirectory(bundlePath, $"{bundlePath}.zip", CompressionLevel.Fastest, false);
      }
      catch (Exception exc)
      {
        _logger.LogError($"Could not create zip file from \"{bundlePath}\", because of \"{exc.Message}\".");
        throw;
      }

      try
      {
        DeleteFilesRecursively(bundlePath);
        Directory.Delete(bundlePath, true);
      }
      catch (Exception exc)
      {
        _logger.LogError($"Could not recursively delete directory \"{bundlePath}\", because of \"{exc.Message}\".");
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
      var ixarDatabaseLink = _ixarAttributes.GetSettings(SettingsKeyIxattrDbTableName);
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
        _dictConfigData.Add(SettingsKeyIxattrDbTableName, "T_NEXEED_TEST");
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
        _dictConfigData.Add(SettingsKeyIxarConnectionString, "Data Source=rb0orarac35.de.bosch.com:38000/asb1273_RB0ORARAC35.DE.BOSCH.COM;Persist Security Info=True;User Id=T_NEXEED_TEST_USER;Password=ke4w_9w2g4;Enlist=true;HA events=true;Min Pool Size=10;Decr Pool Size=3;Connection Lifetime=180;Connection Timeout=60;Validate Connection=true");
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
