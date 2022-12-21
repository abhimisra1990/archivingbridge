#region Using Directives

using System.Diagnostics;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Xml;
using Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive.Shared.Configuration;
using Bosch.Nexeed.ArchivingBridge.Model.Export;

using Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler;
using Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.DataContracts;
using MediatR;
using Microsoft.Extensions.Logging;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using ArchivingBridge.Adapter.ZipFileHandler.Model;

using ZfhConstants = ArchivingBridge.Adapter.ZipFileHandler.Constants.Constants;

#endregion Using Directives

namespace Bosch.Nexeed.ArchivingBridge.Adapter.ZipFileHandler
{
  /// <summary>
  /// Class <see cref="MetadataExtractor"/> implements an extractor for quality data zip files.
  /// </summary>
  public class MetadataExtractor
  {
    #region Private Var(s)

    private IxarAttributes _ixarAttributes;
    private List<string> _listCreatedDirectories;
    private List<Tuple<ZipMetadata, bool>> _bundledZipMetaDataList;
    private long _numberOfCreatedDirectories;
    private long _countArchives;
    private int _bundleSize;
    private Stopwatch _stopWatch;
    private static string _moduleSourceDirectory = string.Empty;
    private static string _ciInputShare = string.Empty;
    private string _bundlesCachePath = string.Empty;
    private string _workingPath = string.Empty;
    private string _identifierPropertyName = String.Empty;
    private string _identifierColumnName = String.Empty;
    private string _datePropertyName = String.Empty;
    private string _dateColumnName = String.Empty;

    private static readonly object InternalLock = new object();

    private readonly ILogger _logger;
    private readonly IMediator _mediator;

    //private readonly InternalLogWriter _printer;

    #endregion Private Var(s)

    #region Constants

    private const int ThreadSleepMilliseconds = 15000;
    private const uint DefaultTimeoutInMinutes = 60;

    //private const string BundleSize = "Bundle.Size";
    //private const string BundleProductPrefix = "Bundle.ProductPrefix";

    #region Legacy Handling With Inner XML File

    // TODO: Remove if not used any more

    private const string XmlAttrUniquepartId = "UNIQUEPART_ID";
    private const string XmlAttrProduct = "PRODUCT";
    private const string XmlAttrPackageId = "PACKAGE_ID";
    private const string XmlAttrOrderId = "ORDER_ID";
    private const string XmlAttrPartAttribute = "PART_ATTRIBUTE";
    private const string XmlAttrTypeNumber = "TYPE_NUMBER";
    private const string XmlAttrTypeVariant = "TYPE_VARIANT";
    private const string XmlAttrBatch = "BATCH";
    private const string XmlAttrSerialNumber = "SERIAL_NUMBER";
    private const string XmlAttrSerialNumberDateUtc = "SERIAL_NUMBER_DATE_UTC";
    private const string XmlAttrLastKnownProcNo = "LASTKNOWN_PROC_NO";
    private const string XmlAttrLastKnownLocation = "LASTKNOWNLOCATION";
    private const string XmlAttrPartClass = "PART_CLASS";
    private const string XmlAttrRelease = "RELEASE";
    private const string XmlAttrResultDateUtc = "RESULT_DATE_UTC";
    private const string XmlAttrPackagingResultDateUtc = "PACKAGING_RESULT_DATE_UTC";
    private const string XmlAttrResultState = "RESULT_STATE";
    private const string XmlAttrProgressDateUtc = "PROGESS_DATE_UTC";

    #endregion Legacy Handling With Inner XML File
    
    //#region Legacy Handling With Config XML File

    //// TODO: Remove if not used any more

    //private const string SettingsKeyIxattrDbAccessTableName = "IXATTR.DATABASEACCESSTABLENAME";
    //private const string SettingsKeyIxattrDbTableName = "IXATTR.DATABASETABLENAME";
    //private const string SettingsKeyIxattrDocformat = "IXATTR.DOCFORMAT";
    //private const string SettingsKeyIxattrArchdate = "IXATTR.ARCHDATE";
    //private const string SettingsKeyIxattrDocid = "IXATTR.DOCID";
    //private const string SettingsKeyIxattrArchivid = "IXATTR.ARCHIVID";
    //private const string SettingsKeyIxattrDatetimeformat = "IXATTR.DATETIMEFORMAT";

    //private const string SettingsKeyIxarCiProdArchiveTimeOutMinutes = "Ixar.CiProdArchiveTimeOutMinutes";
    ////private const string SettingsKeyIxarVerifyArchiveFiles = "Ixar.VerifyArchiveFiles";
    ////private const string SettingsKeyIxarExportSystemKey = "Ixar.ExportSystemKey";
    //private const string SettingsKeyIxarRestorePoint = "Ixar.RestorePoint";
    //private const string SettingsKeyIxarArchiveName = "Ixar.ArchiveName";
    ////private const string SettingsKeyIxarTableNameUniquePartsParse = "Ixar.TableNameUniquePartsParse";
    //private const string SettingsKeyIxarConnectionString = "Ixar.ConnectionString";
    //private const string SettingsKeyIxarIdentifierPropertyName = "Ixar.IdentifierPropertyName";
    //private const string SettingsKeyIxarIdentifierColumnName = "Ixar.IdentifierColumnName";
    //private const string SettingsKeyIxarDatePropertyName = "Ixar.DatePropertyName";
    //private const string SettingsKeyIxarDateColumnName = "Ixar.DateColumnName";
    
    //private const string SettingsKeyIxarDataTypeMappings = "Ixar.DataTypeMappings";

    //private const string SettingsKeyIxarTempDir = "Ixar.TempDir";

    //private const string SettingsKeyCommandsDoctype = "COMMANDS.DOCTYPE";
    //private const string SettingsKeyCommandsArchivid = "COMMANDS.ARCHIVID";

    //private const string SettingsKeyModuleSource = "QualityDataDirectory.Source";
    //private const string SettingsKeyModuleSourceCache = "QualityDataDirectory.SourceCache";
    //private const string SettingsKeyModuleDestination = "QualityDataDirectory.Destination";
    //private const string SettingsKeyModuleDestinationRawdataSuccessful = "QualityDataDirectory.Destination.RawData.Successful";
    //private const string SettingsKeyModuleDestinationRawdataFailed = "QualityDataDirectory.Destination.RawData.Failed";
    //private const string SettingsKeyModuleCiInputShare = "QualityDataDirectory.CiInputShare";

    //#endregion Legacy Handling With Config XML File

    private const string TestFName = "QdeTestFile1.tst";
    private const string BundlesCacheDir = "BundlesCache";
    private const string ViewNameTNexeed = "V_NEXEED_ARC";

    private const string ZipExtension = ".zip";

    #endregion Constants

    #region Properties

    protected string WorkingDirName { get; } = String.Empty;

    #endregion Properties

    #region Constructor(s)

    /// <summary>
    /// Initializes a new instance of the <see cref="MetadataExtractor" /> class.
    /// </summary>
    /// <param name="prodArchiveConfig">The production archive configuration.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="mediator">The mediator.</param>
    /// <exception cref="System.ArgumentException">The directory {workingTempDirectory} for the key {SettingsKeyIxarTempDir} does not exist!
    /// or
    /// The directory {workingTempDirectory} for the key {SettingsKeyIxarTempDir} does not allow write access.
    /// or
    /// The directory {_ciInputShare} for the key {SettingsKeyModuleCiInputShare} does not exist or access is denied!
    /// or
    /// The directory {_ciInputShare} for the key {SettingsKeyModuleCiInputShare} does not allow write access.</exception>
    public MetadataExtractor(ProdArchiveConfig prodArchiveConfig, ILogger logger, IMediator mediator)
    {
      _logger = logger;
      _mediator = mediator;

      _logger.LogInformation(DateTime.Now.ToString("Extracting meta data started at: yyyy-MM-dd HH:mm:ss zzz."));

      _ixarAttributes = new IxarAttributes(prodArchiveConfig, _logger);

      var workingTempDirectory = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxarTempDir);
      if (!Directory.Exists(workingTempDirectory))
        throw new ArgumentException($"The directory {workingTempDirectory} for the key {ZfhConstants.SettingsKeyIxarTempDir} does not exist!");

      if (!CanWriteToPath(workingTempDirectory))
        throw new ArgumentException($"The directory {workingTempDirectory} for the key {ZfhConstants.SettingsKeyIxarTempDir} does not allow write access.");

      _ciInputShare = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyModuleCiInputShare);
      if (!Directory.Exists(_ciInputShare))
        throw new ArgumentException($"The directory {_ciInputShare} for the key {ZfhConstants.SettingsKeyModuleCiInputShare} does not exist or access is denied!");

      if (!CanWriteToPath(_ciInputShare))
        throw new ArgumentException($"The directory {_ciInputShare} for the key {ZfhConstants.SettingsKeyModuleCiInputShare} does not allow write access.");

      _listCreatedDirectories = new List<string>();

      _bundleSize = int.Parse(_ixarAttributes.GetSettings(ZfhConstants.BundleSize));

      _bundledZipMetaDataList = new List<Tuple<ZipMetadata, bool>>();

      _bundlesCachePath = Path.Combine(_ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxarTempDir), BundlesCacheDir);

      WorkingDirName = $"wd_{Guid.NewGuid():N}";

      _workingPath = Path.Combine(workingTempDirectory, WorkingDirName);

      _identifierPropertyName = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxarIdentifierPropertyName);
      _identifierColumnName = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxarIdentifierColumnName);
      _datePropertyName = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxarDatePropertyName);
      _dateColumnName = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxarDateColumnName);
    }

    #endregion Constructor(s)

    #region Public Methods

    /// <summary>
    /// Processes the specified export data record items.
    /// </summary>
    /// <param name="exportDataRecordItems">The export data record items.</param>
    public void ProcessRecordItems(IEnumerable<ExportDataRecord> exportDataRecordItems)
    {
      _logger.LogInformation("Step 1: Export to prod.Archive started:");

      _countArchives = 0;

      _stopWatch = new Stopwatch();
      _stopWatch.Start();

      _logger.LogInformation("Step 2: Preparing archiving items.");

      var archivingItems = new List<ArchivingItem>();

      try
      {
        foreach (var exportDataRecordItem in exportDataRecordItems)
        {
          archivingItems.Add(new ArchivingItem(exportDataRecordItem, _identifierPropertyName, _datePropertyName));
        }
      }
      catch (JsonException jExc)
      {
        _logger.LogError($"Preparation of archiving items aborted, because of \"{jExc.Message}\".");
      }

      _logger.LogInformation("Step 3: Exporting archiving items.");

      ProcessArchivingItems(archivingItems);

      Thread.Sleep(250);
      LogMeasurement();

      _logger.LogInformation("Step 4: Export to prod.Archive finished.");

      _countArchives = 0;
    }

    /// <summary>
    /// Re-enters the bundle copy process after a premature shutdown (e.g. when updating service).
    /// </summary>
    /// <param name="bundles">The bundles.</param>
    public void ReEnterBundleCopyProcess(IList<ExportDataBundle> bundles)
    {
      var archivingItems = new List<ArchivingItem>();

      foreach (var curBundle in bundles)
      {
        if (curBundle.CustomData != null)
        {
          var bundleCustomData = JsonSerializer.Deserialize<BundleCustomData>(curBundle.CustomData);

          var bundleFName = bundleCustomData!.BundleName;

          if (!string.IsNullOrWhiteSpace(bundleFName))
          {
            var bundleFPath = Path.Combine(_bundlesCachePath, bundleFName);

            MoveSingleBundleFromCacheFolderToCiInputShare(bundleFPath, _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyModuleCiInputShare));

            foreach (var curExportDataRecord in curBundle.ExportDataRecords)
            {
              archivingItems.Add(new ArchivingItem(curExportDataRecord, _identifierPropertyName, _datePropertyName));
            }

            _logger.LogInformation($"Successfully processed abandoned bundle zip file \"{bundleFName}\".");
          }
          else
          {
            _logger.LogWarning($"Bundle zip file name for export data bundle entry \"{curBundle.Identifier}\" is null or empty.");
          }
        }
        else
        {
          _logger.LogWarning($"Export data bundle entry \"{curBundle.Identifier}\" does not contain a bundle zip file name.");
        }
      }

      var ciProdArchiveAccessor = new CiProdArchiveHandler(_logger, _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxarConnectionString), _identifierColumnName, _dateColumnName)
      {
        IxarRestorePoint = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxarRestorePoint),
        IxarArchiveName = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxarArchiveName),
        TableNameTNexeed = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrDbAccessTableName),
        //TableNameTOpcon = ViewNameTNexeed,
        DateTimeFormat = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrDatetimeformat) /*,
        HoursAddUniquePartParse = hoursAddUpp */
      };

      if (!ArchiveProcessSuccessfullyFinished(ciProdArchiveAccessor, archivingItems))
        _logger.LogWarning("[Step 6:] Not all parts could be archived.");
      else
        _logger.LogInformation("[Step 6:] Archiving process successfully finished.");
    }

    #endregion Public Methods

    #region Protected Methods

    /// <summary>
    /// Process list of archiving items.
    /// </summary>
    /// <param name="archivingItems">The archiving items.</param>
    protected void ProcessArchivingItems(IList<ArchivingItem> archivingItems)
    {
      //var verifiedArchivingItems = new List<ArchivingItem>();
      //var progressStepCount = _bundleSize / 10;

      _logger.LogInformation($"Preparing {archivingItems.Count} zip archives to export to production archive.");

      var bundleArchiveCount = 0;
      _bundledZipMetaDataList.Clear();

      var bufferBundleItem = new BufferBundleItem
      {
        BufferItems = new List<Guid>(from ai in archivingItems select ai.RecordId)
      };

      for (var idx = 0; idx < archivingItems.Count; idx++)
      {
        var archiveItem = archivingItems[idx];
        var archiveName = archivingItems[idx].ArchiveName;
        var zipMetadata = new ZipMetadata(_logger, archiveName, archivingItems[idx].ZipContent!);
        if (!zipMetadata.IsSuccessfullyCreated())
        {
          zipMetadata.ZipArchive?.Dispose();

          _logger.LogWarning($"Invalid archive {archiveName} or no xml file found in archive!");
        }
        else
        {
          var createdAddFilesSuccessfully = InitIxarAttributes(zipMetadata, archiveItem);

          if (createdAddFilesSuccessfully)
          {
            createdAddFilesSuccessfully = CreateAdditionalArchiveFiles(zipMetadata, archiveItem, archivingItems);
            _numberOfCreatedDirectories++;

            if (createdAddFilesSuccessfully)
              ZipBundles(bufferBundleItem);

            zipMetadata.ZipArchive?.Dispose();
          }

          if (createdAddFilesSuccessfully)
          {
            //verifiedArchivingItems.Add(archivingItems[idx]);

            _bundledZipMetaDataList.Add(new Tuple<ZipMetadata, bool>(zipMetadata, createdAddFilesSuccessfully));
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
            ZipBundles(bufferBundleItem, true);

          MoveBundlesCacheFolderToCiInputShare(_bundlesCachePath, _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyModuleCiInputShare));

          Directory.Delete(_workingPath, true);

          // Set bundle state to committed.
          CreateOrUpdateExportBundleEntry(bufferBundleItem, ExportBundleState.Committed);

          //short.TryParse(_ixarAttributes.GetSettings(SettingsKeyIxarUniquePartsParseAddHours), out var hoursAddUpp);

          var ciProdArchiveAccessor = new CiProdArchiveHandler(_logger, _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxarConnectionString), _identifierColumnName, _dateColumnName)
          {
            IxarRestorePoint = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxarRestorePoint),
            IxarArchiveName = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxarArchiveName),
            TableNameTNexeed = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrDbAccessTableName),
            //TableNameTOpcon = ViewNameTNexeed,
            DateTimeFormat = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrDatetimeformat) /*,
            HoursAddUniquePartParse = hoursAddUpp */
          };

          if (!ArchiveProcessSuccessfullyFinished(ciProdArchiveAccessor, archivingItems))
            _logger.LogWarning("Step 6: Not all parts could be archived.");
          else
            _logger.LogInformation("Step 6: Archiving process successfully finished.");

          //// Remove export bundle entry in database.
          //_mediator.Send(new ExportBundleDelete
          //{
          //  Identifier = bufferBundleItem.Identifier
          //});
        }
      }
    }

    /// <summary>
    /// Copies the zip files from working directory directory to bundles cache directory.
    /// </summary>
    /// <param name="bundleFilePath">Name of the bundle path.</param>
    /// <param name="bundlesCacheFolder">The bundles cache folder.</param>
    protected void CopyBundleToCacheFolder(string bundleFilePath, string bundlesCacheFolder)
    {
      var bundleFName = new FileInfo(bundleFilePath).Name;

      try
      {
        _logger.LogInformation($"Copying created file \"{bundleFName}\" to \"{bundlesCacheFolder}\".");
        File.Copy(bundleFilePath, Path.Combine(bundlesCacheFolder, bundleFName), true);
      }
      catch (Exception exc)
      {
        _logger.LogError($"Could not copy bundle zip file \"{bundleFilePath}\" to bundles cache folder \"{bundlesCacheFolder}\", because of \"{exc.Message}\".");
        throw;
      }
    }

    /// <summary>
    /// Moves the zip files from bundles cache directory to CI input share.
    /// </summary>
    /// <param name="bundlesCacheFolder">The bundles cache folder.</param>
    /// <param name="ciInputShare">The CI input share.</param>
    protected void MoveBundlesCacheFolderToCiInputShare(string bundlesCacheFolder, string ciInputShare)
    {
      try
      {
        foreach (var currFile in Directory.GetFiles(bundlesCacheFolder))
        {
          _logger.LogInformation($"Copying created file \"{new FileInfo(currFile).Name}\" to \"{ciInputShare}\".");
          File.Copy(currFile, Path.Combine(ciInputShare, new FileInfo(currFile).Name), true);

          // Create corresponding empty ".log" file to show, that zip file can be processed. 
          var streamWriterLog = File.CreateText(Path.Combine(ciInputShare, string.Concat(Path.GetFileNameWithoutExtension(new FileInfo(currFile).Name), ".log")));
          streamWriterLog.Close();

          File.Delete(currFile);
        }
      }
      catch (Exception exc)
      {
        _logger.LogError($"Could not move zip files from \"{bundlesCacheFolder}\" to CI Input Share \"{ciInputShare}\", because of \"{exc.Message}\".");
        throw;
      }
    }

    /// <summary>
    /// Moves the zip files from bundles cache directory to CI input share.
    /// </summary>
    /// <param name="bundleFullPath">The bundle zip file full path.</param>
    /// <param name="ciInputShare">The CI input share.</param>
    protected void MoveSingleBundleFromCacheFolderToCiInputShare(string bundleFullPath, string ciInputShare)
    {
      try
      {
        var bundleFName = new FileInfo(bundleFullPath).Name;

        _logger.LogInformation($"Copying created file \"{bundleFName}\" to \"{ciInputShare}\".");
        File.Move(bundleFullPath, Path.Combine(ciInputShare, bundleFName), true);

        // Create corresponding empty ".log" file to show, that zip file can be processed. 
        var streamWriterLog = File.CreateText(Path.Combine(ciInputShare, string.Concat(Path.GetFileNameWithoutExtension(bundleFName), ".log")));
        streamWriterLog.Close();
      }
      catch (Exception exc)
      {
        _logger.LogError($"Could not move bundle zip file \"{bundleFullPath}\" to CI Input Share \"{ciInputShare}\", because of \"{exc.Message}\".");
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

    /// <summary>
    /// Verifies if the archive process successfully finished.
    /// </summary>
    /// <param name="ciProdArchiveAccessor">The ci product archive accessor.</param>
    /// <param name="archivingItems">The archiving items.</param>
    /// <returns>
    ///   <c>true</c> if the archive process successfully finished; otherwise <c>false</c>
    /// </returns>
    protected bool ArchiveProcessSuccessfullyFinished(CiProdArchiveHandler ciProdArchiveAccessor, IList<ArchivingItem> archivingItems)
    {
      bool successfullyFinished;
      var stopWatchTimeOut = new Stopwatch();

      if (!uint.TryParse(_ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxarCiProdArchiveTimeOutMinutes),
            out uint ciProdArchiveTimeOutMinutes))
      {
        ciProdArchiveTimeOutMinutes = DefaultTimeoutInMinutes;
      }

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
          Thread.Sleep(ThreadSleepMilliseconds);
          failedArchivingItems = new List<ArchivingItem>(ciProdArchiveAccessor.GetFailedArchivingItems(archivingItems, ciProdArchiveAccessor.IdentifierColumnName));

        } while (failedArchivingItems.Any() && (stopWatchTimeOut.Elapsed.TotalMinutes < ciProdArchiveTimeOutMinutes));

        stopWatchTimeOut.Stop();

        if (failedArchivingItems.Any())
        {
          _logger.LogWarning("The following items have not been imported successfully:");

          foreach (var curFailedArchivingItem in failedArchivingItems)
          {
            _logger.LogWarning($"RecordIdentifier: {curFailedArchivingItem.RecordId}, Identifier: {curFailedArchivingItem.Identifier}, " +
                               $"ProgressDate / IdentifierDate: {curFailedArchivingItem.IdDate}, ArchiveName: {curFailedArchivingItem.ArchiveName}");

            var sendRes = _mediator.Send(new BufferItemStateUpdate
            {
              Identifier = curFailedArchivingItem.RecordId,
              ArchivingState = ExportState.Failed,
              Message = $"An archive item with archive name \"{curFailedArchivingItem.ArchiveName}\" has not been imported successfully."
            }).GetAwaiter().GetResult();

            if (!sendRes)
            {
              _logger.LogWarning($"Synchronization with database failed for \"{nameof(BufferItemStateUpdate)}\".");
            }
          }
        }

        var succeededArchivingItems = archivingItems.Where(ai => failedArchivingItems.All(ai2 => ai2.Identifier != ai.Identifier));

        foreach (var curSucceededArchivingItem in succeededArchivingItems)
        {
          var sendRes = _mediator.Send(new BufferItemStateUpdate
          {
            Identifier = curSucceededArchivingItem.RecordId,
            ArchivingState = ExportState.Committed
          }).GetAwaiter().GetResult();

          if (!sendRes)
          {
            _logger.LogWarning($"Synchronization with database failed for \"{nameof(BufferItemStateUpdate)}\".");
          }
        }

        successfullyFinished = !failedArchivingItems.Any();

        //_archivingItems.Clear();

        _logger.LogInformation($"Extraction finished at: {DateTime.Now:yyyy-MM-dd HH:mm:ss zzz}.");
      }
      catch (Exception exc)
      {
        _logger.LogError($"CI production archive processing error \"{exc.Message}\" occurred.");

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

    #endregion Protected Methods


    /// <summary>
    /// Initializes the ixar attributes.
    /// </summary>
    /// <param name="zipMetadata">The zip metadata.</param>
    /// <param name="archiveItem">The archive item.</param>
    /// <returns>
    ///   <c>true</c> if successful; otherwise <c>false</c>
    /// </returns>
    protected bool InitIxarAttributes(ZipMetadata zipMetadata, ArchivingItem archiveItem)
    {
      _ixarAttributes.ClearDynamicJsonData();
      _ixarAttributes.ClearDynamicData();

      var zipFileName = $"{Path.GetFileNameWithoutExtension(zipMetadata.ArchiveName).Replace(' ', '_')}.zip";

      _ixarAttributes.CommandsComp = $"{zipFileName} ZIP {zipFileName}";

      //var extractFields = GetExtractFields();

      foreach (var curJsonProperty in archiveItem.MetaInfo.RootElement.EnumerateObject())
      {
        _ixarAttributes.AddJsonAttribute(curJsonProperty.Name, curJsonProperty.Value);
        _ixarAttributes.AddAttribute(curJsonProperty.Name, curJsonProperty.Value.ToString());
      }

      return true;
    }

    /// <summary>Initializes the ixar attributes.</summary>
    /// <param name="zipMetadata">The zip metadata.</param>
    /// <returns><c>true</c> if successful; otherwise <c>false</c></returns>
    protected bool InitIxarAttributesLegacy(ZipMetadata zipMetadata)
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

      extractFields["OPCON_DATA"].Add(XmlAttrProduct);
      extractFields["UNIQUEPART_DATA"].Add(XmlAttrUniquepartId);
      extractFields["UNIQUEPART_DATA"].Add(XmlAttrPackageId);
      extractFields["UNIQUEPART_DATA"].Add(XmlAttrTypeNumber);
      extractFields["UNIQUEPART_DATA"].Add(XmlAttrTypeVariant);
      extractFields["UNIQUEPART_DATA"].Add(XmlAttrSerialNumber);
      extractFields["UNIQUEPART_DATA"].Add(XmlAttrSerialNumberDateUtc);
      extractFields["UNIQUEPART_DATA"].Add(XmlAttrOrderId);
      extractFields["UNIQUEPART_DATA"].Add(XmlAttrPartAttribute);
      extractFields["UNIQUEPART_DATA"].Add(XmlAttrBatch);
      extractFields["UNIQUEPART_DATA"].Add(XmlAttrLastKnownProcNo);
      extractFields["UNIQUEPART_DATA"].Add(XmlAttrLastKnownLocation);
      extractFields["UNIQUEPART_DATA"].Add(XmlAttrPartClass);
      extractFields["UNIQUEPART_DATA"].Add(XmlAttrRelease);
      extractFields["UNIQUEPART_DATA"].Add(XmlAttrResultDateUtc);
      extractFields["UNIQUEPART_DATA"].Add(XmlAttrPackagingResultDateUtc);
      extractFields["UNIQUEPART_DATA"].Add(XmlAttrResultState);
      extractFields["UNIQUEPART_DATA"].Add(XmlAttrProgressDateUtc);

      return extractFields;
    }

    /// <summary>
    /// Creates the additional archive files.
    /// </summary>
    /// <param name="zipMetadata">The zip metadata.</param>
    /// <param name="archiveItem">The archive item.</param>
    /// <param name="archivingItems">The archiving items.</param>
    /// <returns>
    ///   <c>true</c>, if successful; otherwise <c>false</c>
    /// </returns>
    protected bool CreateAdditionalArchiveFiles(ZipMetadata zipMetadata, ArchivingItem archiveItem, IList<ArchivingItem> archivingItems)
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
        streamWriter.Write(GetIxattrFileContentString());

      var fileStream = File.Create(Path.Combine(destinationDirectory, "LOG"));
      fileStream.Close();

      archivingItems.Add(archiveItem);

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

    /// <summary>
    /// Creates a zip bundle file.
    /// </summary>
    /// <param name="bufferBundleItem">The buffer bundle item.</param>
    /// <param name="skipCondition">if set to <c>true</c> skip condition.</param>
    private void ZipBundles(BufferBundleItem bufferBundleItem, bool skipCondition = false)
    {
      if ((!skipCondition && (_numberOfCreatedDirectories % _bundleSize != 0)) || (_listCreatedDirectories.Count == 0))
        return;

      var bundleProductPrefix = _ixarAttributes.GetSettings(ZfhConstants.BundleProductPrefix);
      var uuid = Guid.NewGuid().ToString();
      uuid = uuid.Replace("-", "");

      var random = new Random();
      for (var idx = 0; idx < 4; idx++)
      {
        var character = (random.Next() % 2 == 0) ? (char)random.Next(65, 90) : (char)random.Next(97, 122);
        uuid += character;
      }

      var bundleName = $"{bundleProductPrefix}_{uuid}";

      var bundlePath = Path.Combine(_workingPath, bundleName);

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

      var bundleZipFPath = $"{bundlePath}{ZipExtension}";

      try
      {
        ZipFile.CreateFromDirectory(bundlePath, bundleZipFPath, CompressionLevel.Fastest, false);
      }
      catch (Exception exc)
      {
        _logger.LogError($"Could not create zip file from \"{bundlePath}\", because of \"{exc.Message}\".");
        throw;
      }

      try
      {
        if (!Directory.Exists(_bundlesCachePath))
        {
          Directory.CreateDirectory(_bundlesCachePath);
        }
      }
      catch (Exception exc)
      {
        _logger.LogError($"Could not create directory \"{_bundlesCachePath}\", because of \"{exc.Message}\".");
        throw;
      }

      CopyBundleToCacheFolder(bundleZipFPath, _bundlesCachePath);

      bufferBundleItem.CustomJsonData = new BundleCustomData
      {
        BundleName = $"{bundleName}{ZipExtension}"
      };

      CreateOrUpdateExportBundleEntry(bufferBundleItem, ExportBundleState.InProgress);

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

    /// <summary>
    /// Creates the or update export bundle entry.
    /// </summary>
    /// <param name="bufferBundleItem">The buffer bundle item.</param>
    /// <param name="exportBundleState">State of the export bundle.</param>
    private void CreateOrUpdateExportBundleEntry(BufferBundleItem bufferBundleItem, ExportBundleState exportBundleState)
    {
      if (!bufferBundleItem.IsCreated)
      {
        _mediator.Send(new ExportBundleCreate
        {
          Identifier = bufferBundleItem.Identifier,
          BufferItems = bufferBundleItem.BufferItems,
          CustomData = JsonSerializer.Serialize(bufferBundleItem.CustomJsonData),
          State = exportBundleState
        }).GetAwaiter().GetResult();

        bufferBundleItem.IsCreated = true;
      }
      else
      {
        var sendRes = _mediator.Send(new ExportBundleUpdate
        {
          Identifier = bufferBundleItem.Identifier,
          BufferItems = bufferBundleItem.BufferItems,
          CustomData = JsonSerializer.Serialize(bufferBundleItem.CustomJsonData),
          State = exportBundleState
        }).GetAwaiter().GetResult();

        if (!sendRes)
        {
          _logger.LogWarning($"Synchronization with database failed for \"{nameof(ExportBundleUpdate)}\".");
        }
      }
    }

    /// <summary>Deletes the files recursively.</summary>
    /// <param name="path">The path.</param>
    private void DeleteFilesRecursively(string path)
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

    /// <summary>
    /// Gets the IXATTR file content string.
    /// </summary>
    /// <returns>the IXATTR file content string.</returns>
    private string GetIxattrFileContentString()
    {
      var ixarDatabaseTable = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrDbTableName);
      var dateTimeFormat = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrDatetimeformat);

      var builder = new StringBuilder();

      builder.AppendLine("NEWDOC");
      builder.AppendLine($"DOCIDATTR {ixarDatabaseTable}|docid|1|{_ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrDocid)}|");
      builder.AppendLine($"ARCHIVIDATTR {ixarDatabaseTable}|archivid|1|{_ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrArchivid)}|");
      builder.AppendLine($"ATTRIBUTES {ixarDatabaseTable}|docformat|1|{_ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrDocformat)}|");
      builder.AppendLine($"ATTRIBUTES {ixarDatabaseTable}|archdate|3|{_ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrArchdate)}|");

      AppendAttributes(builder, ixarDatabaseTable);
      //AppendJsonAttributes(builder, ixarDatabaseTable);

      return builder.ToString();
    }

    /// <summary>
    /// Appends the attributes.
    /// </summary>
    /// <param name="builder">The builder.</param>
    /// <param name="ixarDatabaseTable">The ixar database table.</param>
    private void AppendAttributes(StringBuilder builder, string ixarDatabaseTable)
    {
      var dateTimeFormat = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrDatetimeformat);

      foreach (var curAttribute in _ixarAttributes.Attributes)
      {
        if (!_ixarAttributes.DataTypeMappings.ContainsKey(curAttribute.Key))
        {
          var message = $"Data type for meta data value \"{curAttribute.Key}\" was not provided.";
          _logger.LogError(message);

          throw new InvalidOperationException(message);
        }

        switch (_ixarAttributes.DataTypeMappings[curAttribute.Key])
        {
          //case "1":
          //{
          //  // Value is of type number or string (1).
          //  builder.AppendLine($"ATTRIBUTES {ixarDatabaseTable}|{curAttribute.Key}|1|{curAttribute.Value}|");

          //  break;
          //}
          case "3":
          {
            //TO_TIMESTAMP_TZ('2015-02-26 02:03:53.558167 +00:00', 'YYYY-MM-DD HH24:MI:SS.FF TZH:TZM')
            // Value is ot type date (3).
            if (!DateTime.TryParse(curAttribute.Value, out DateTime dateTime))
            {
              _logger.LogWarning($"Meta data value \"{curAttribute.Key}\" contains no valid date string: \"{curAttribute.Value}\".");
            }
            else
            {
              var timeStampString = dateTime.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss.000000 zzz", CultureInfo.CurrentCulture); //.Replace('T', ' ').Replace("+", " +");
              builder.AppendLine($"ATTRIBUTES {ixarDatabaseTable}|{curAttribute.Key}|3|TO_TIMESTAMP_TZ('{timeStampString}', '{dateTimeFormat}')|");
            }

            break;
          }
          default:
          {
            builder.AppendLine($"ATTRIBUTES {ixarDatabaseTable}|{curAttribute.Key}|{_ixarAttributes.DataTypeMappings[curAttribute.Key]}|{curAttribute.Value}|");
            break;
          }
        }
      }
    }

    /// <summary>
    /// Appends the json attributes.
    /// </summary>
    /// <param name="builder">The builder.</param>
    /// <param name="ixarDatabaseTable">The ixar database table.</param>
    private void AppendJsonAttributes(StringBuilder builder, string ixarDatabaseTable)
    {
      var dateTimeFormat = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrDatetimeformat);

      foreach (var curJsonAttribute in _ixarAttributes.JsonAttributes)
      {
        switch (curJsonAttribute.Value.ValueKind)
        {
          case JsonValueKind.String:
          case JsonValueKind.Number:
          {
            if (curJsonAttribute.Key.EndsWith("_DATE"))
            {
              //TO_TIMESTAMP_TZ('2015-02-26 02:03:53.558167 +00:00', 'YYYY-MM-DD HH24:MI:SS.FF TZH:TZM')
              // Value is ot type date (3).
              if (!DateTime.TryParse(curJsonAttribute.Value.ToString(), out DateTime dateTime))
              {
                _logger.LogWarning($"Meta data value \"{curJsonAttribute.Key}\" contains no valid date string: \"{curJsonAttribute.Value}\".");
              }
              else
              {
                var timeStampString = dateTime.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss.000000 zzz", CultureInfo.CurrentCulture);//.Replace('T', ' ').Replace("+", " +");
                builder.AppendLine($"ATTRIBUTES {ixarDatabaseTable}|{curJsonAttribute.Key}|3|TO_TIMESTAMP_TZ('{timeStampString}', '{dateTimeFormat}')|");
              }
            }
            else
            {
              // Value is of type number or string (1).
              builder.AppendLine($"ATTRIBUTES {ixarDatabaseTable}|{curJsonAttribute.Key}|1|{curJsonAttribute.Value}|");
            }

            break;
          }
          default:
          {
            _logger.LogWarning($"Json value type \"{curJsonAttribute.Value.ValueKind}\" is not supported.");
            break;
          }
        }
      }
    }

    /// <summary>Gets the IXATTR file string.</summary>
    /// <returns>the IXATTR file string</returns>
    protected string GetLegacyIxattrFileString()
    {
      var ixarDatabaseLink = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrDbTableName);
      var dateTimeFormat = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrDatetimeformat);

      var builder = new StringBuilder();

      builder.AppendLine("NEWDOC");
      builder.AppendLine($"DOCIDATTR {ixarDatabaseLink}|docid|1|{_ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrDocid)}|");
      builder.AppendLine($"ARCHIVIDATTR {ixarDatabaseLink}|archivid|1|{_ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrArchivid)}|");
      builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|docformat|1|{_ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrDocformat)}|");
      builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|archdate|3|{_ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrArchdate)}|");
      builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|UNIQUEPART_ID|1|{_ixarAttributes.GetAttribute(XmlAttrUniquepartId)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(XmlAttrSerialNumber)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|SERIAL_NUMBER|1|{_ixarAttributes.GetAttribute(XmlAttrSerialNumber)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(XmlAttrSerialNumberDateUtc)))
      {
        var timeStampString = _ixarAttributes.GetAttribute(XmlAttrSerialNumberDateUtc).Replace('T', ' ').Replace("+", " +");
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|SERIAL_NUMBER_DATE|3|TO_TIMESTAMP_TZ('{timeStampString}', '{dateTimeFormat}')|");
      }

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(XmlAttrOrderId)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|ORDER_ID|1|{_ixarAttributes.GetAttribute(XmlAttrOrderId)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(XmlAttrPartAttribute)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|PART_ATTRIBUTE|1|{_ixarAttributes.GetAttribute(XmlAttrPartAttribute)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(XmlAttrTypeNumber)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|TYPE_NUMBER|1|{_ixarAttributes.GetAttribute(XmlAttrTypeNumber)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(XmlAttrTypeVariant)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|TYPE_VARIANT|1|{_ixarAttributes.GetAttribute(XmlAttrTypeVariant)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(XmlAttrResultDateUtc)))
      {
        var timeStampString = _ixarAttributes.GetAttribute(XmlAttrResultDateUtc).Replace('T', ' ').Replace("+", " +");
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|RESULT_DATE|3|TO_TIMESTAMP_TZ('{timeStampString}', '{dateTimeFormat}')|");
      }

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(XmlAttrResultState)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|RESULT_STATE|1|{_ixarAttributes.GetAttribute(XmlAttrResultState)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(XmlAttrBatch)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|BATCH|1|{_ixarAttributes.GetAttribute(XmlAttrBatch)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(XmlAttrLastKnownProcNo)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|LASTKNOWN_PROC_NO|1|{_ixarAttributes.GetAttribute(XmlAttrLastKnownProcNo)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(XmlAttrLastKnownLocation)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|LASTKNOWNLOCATION|1|{_ixarAttributes.GetAttribute(XmlAttrLastKnownLocation)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(XmlAttrPartClass)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|PART_CLASS|1|{_ixarAttributes.GetAttribute(XmlAttrPartClass)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(XmlAttrRelease)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|RELEASE|1|{_ixarAttributes.GetAttribute(XmlAttrRelease)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(XmlAttrPackageId)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|PACKAGE_ID|1|{_ixarAttributes.GetAttribute(XmlAttrPackageId)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(XmlAttrPackagingResultDateUtc)))
      {
        var timeStampString = _ixarAttributes.GetAttribute(XmlAttrPackagingResultDateUtc).Replace('T', ' ').Replace("+", " +");
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|PACKAGING_RESULT_DATE|3|TO_TIMESTAMP_TZ('{timeStampString}', '{dateTimeFormat}')|");
      }

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(XmlAttrProduct)))
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|PRODUCT|1|{_ixarAttributes.GetAttribute(XmlAttrProduct)}|");

      if (!String.IsNullOrEmpty(_ixarAttributes.GetAttribute(XmlAttrProgressDateUtc)))
      {
        var timeStampString = _ixarAttributes.GetAttribute(XmlAttrProgressDateUtc).Replace('T', ' ').Replace("+", " +");
        builder.AppendLine($"ATTRIBUTES {ixarDatabaseLink}|PROGRESS_DATE|3|TO_TIMESTAMP_TZ('{timeStampString}', '{dateTimeFormat}')|");
      }

      return builder.ToString();
    }

    /// <summary>Gets the commands file string.</summary>
    /// <returns>the commands file string</returns>
    protected string GetCommandsFileString()
    {
      var builder = new StringBuilder();

      builder.AppendFormat("DOCTYPE {0}", _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyCommandsDoctype)).AppendLine();
      //builder.AppendFormat("RETENTION_PERIOD {0}", _ixarAttributes.GetSettings(SettingsKeyCommandsRetentionPeriod)).AppendLine();
      builder.AppendFormat("ARCHIVID {0}", _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyCommandsArchivid)).AppendLine();
      builder.AppendFormat("COMP {0}", _ixarAttributes.CommandsComp).AppendLine();

      return builder.ToString();
    }

    #endregion CREATE IXATTR and COMMANDS String

  }
}
