#region Using Directives

using System.Diagnostics;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive.Shared.Configuration;
using Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler;
using Bosch.Nexeed.ArchivingBridge.Adapter.Shared.Model;
using Bosch.Nexeed.ArchivingBridge.Adapter.ZipFileHandler.Model;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using Bosch.Nexeed.ArchivingBridge.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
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

    private readonly IxarAttributes _ixarAttributes;
    private readonly List<string> _listCreatedDirectories;
    private readonly List<Tuple<ZipMetadata, bool>> _bundledZipMetaDataList;
    private long _numberOfCreatedDirectories;
    private long _countArchives;
    private readonly int _bundleSize;
    private Stopwatch? _stopWatch;
    private readonly string _bundlesCachePath = string.Empty;
    private readonly string _workingPath = string.Empty;
    private readonly string _identifierPropertyName = String.Empty;
    private readonly string _identifierColumnName = String.Empty;
    private readonly string _datePropertyName = String.Empty;
    private readonly string _dateColumnName = String.Empty;

    private readonly ILogger _logger;
    private readonly IMediator _mediator;
    private readonly IDelayProvider _delayProvider;


    #endregion Private Var(s)

    #region Constants

    private const int ThreadSleepMilliseconds = 15000;
    private const uint DefaultTimeoutInMinutes = 60;
    private const int MaxDeleteCount = 4;

    private const string TestFName = "QdeTestFile1.tst";
    private const string BundlesCacheDir = "BundlesCache";

    private const string HashCodeKey = "HASH_CODE";
    private const string Sha256Prefix = "sha256:";

    private const string ZipExtension = ".zip";

    #endregion Constants

    #region Properties

    protected string WorkingDirName { get; }

    protected bool RemoveBundleEntriesFromDb { get; }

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
    /// The directory {ciInputShare} for the key {SettingsKeyModuleCiInputShare} does not exist or access is denied!
    /// or
    /// The directory {ciInputShare} for the key {SettingsKeyModuleCiInputShare} does not allow write access.</exception>
    public MetadataExtractor(ProdArchiveConfig prodArchiveConfig, ILogger logger, IMediator mediator, IDelayProvider delayProvider)
    {
      _logger = logger;
      _mediator = mediator;
      _delayProvider = delayProvider;

      _logger.LogInformation($"Extracting meta data started at: {DateTime.Now:yyyy-MM-dd HH:mm:ss zzz}.");

      _ixarAttributes = new IxarAttributes(prodArchiveConfig, _logger);

      RemoveBundleEntriesFromDb = prodArchiveConfig.RemoveBundleEntriesFromDb;

      var workingTempDirectory = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxarTempDir);

      if (IsPathInvalid(workingTempDirectory))
        throw new ArgumentException($"The directory {workingTempDirectory} for the key {ZfhConstants.SettingsKeyIxarTempDir} is invalid!");

      if (!Directory.Exists(workingTempDirectory))
        throw new ArgumentException($"The directory {workingTempDirectory} for the key {ZfhConstants.SettingsKeyIxarTempDir} does not exist!");

      if (!CanWriteToPath(workingTempDirectory))
        throw new ArgumentException($"The directory {workingTempDirectory} for the key {ZfhConstants.SettingsKeyIxarTempDir} does not allow write access.");

      string ciInputShare = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyModuleCiInputShare);

      if (IsPathInvalid(ciInputShare))
        throw new ArgumentException($"The directory {ciInputShare} for the key {ZfhConstants.SettingsKeyModuleCiInputShare} is invalid!");

      if (!Directory.Exists(ciInputShare))
        throw new ArgumentException($"The directory {ciInputShare} for the key {ZfhConstants.SettingsKeyModuleCiInputShare} does not exist or access is denied!");

      if (!CanWriteToPath(ciInputShare))
        throw new ArgumentException($"The directory {ciInputShare} for the key {ZfhConstants.SettingsKeyModuleCiInputShare} does not allow write access.");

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
    public async Task ProcessRecordItems(IEnumerable<ExportDataRecord> exportDataRecordItems)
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
          _logger.LogDebug($"ContentMetaInfo for {exportDataRecordItem.Identifier} is \"{exportDataRecordItem.ContentMetaInfo}\".");
          _logger.LogDebug($"ContentHash for {exportDataRecordItem.Identifier} is \"{exportDataRecordItem.ContentHash}\".");

          archivingItems.Add(new ArchivingItem(_logger,exportDataRecordItem, _identifierPropertyName, _datePropertyName));
        }
      }
      catch (JsonException jExc)
      {
        _logger.LogError($"Preparation of archiving items aborted, because of \"{jExc.Message}\".");
      }

      _logger.LogInformation("Step 3: Exporting archiving items.");

      await ProcessArchivingItems(archivingItems);

      await _delayProvider.SleepAsync(250);
      LogMeasurement();

      _logger.LogInformation("Step 4: Export to prod.Archive finished.");

      _countArchives = 0;
    }

    /// <summary>
    /// Re-enters the bundle copy process after a premature shutdown (e.g. when updating service).
    /// </summary>
    /// <param name="bundles">The bundles.</param>
    public async Task ReEnterBundleCopyProcess(IList<ExportDataBundle> bundles)
    {
      var archivingItems = new List<ArchivingItem>();

      try
      {
        foreach (var curBundle in bundles)
        {
          try
          {
            if (curBundle.CustomData is null)
            {
              _logger.LogWarning($"Export data bundle entry \"{curBundle.Identifier}\" does not contain a bundle zip file name.");
              continue;
            }

            var bundleCustomData = JsonSerializer.Deserialize<BundleCustomData>(curBundle.CustomData);

            var bundleFName = bundleCustomData!.BundleName;

            if (string.IsNullOrWhiteSpace(bundleFName))
            {
              _logger.LogWarning($"Bundle zip file name for export data bundle entry \"{curBundle.Identifier}\" is null or empty.");
              continue;
            }

            var bundleFPath = Path.Combine(_bundlesCachePath, bundleFName);

            MoveSingleBundleFromCacheFolderToCiInputShare(bundleFPath, _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyModuleCiInputShare));

            foreach (var curExportDataRecord in curBundle.ExportDataRecords!)
            {
              archivingItems.Add(new ArchivingItem(_logger, curExportDataRecord, _identifierPropertyName, _datePropertyName) { ParentExportDataBundle = curBundle });
            }

            _logger.LogInformation($"Successfully processed abandoned bundle zip file \"{bundleFName}\".");
          }
          catch (Exception exc)
          {
            _logger.LogError($"Re-entering bundle copy process of bundle item [{curBundle.Identifier}] failed, because of \"{exc.Message}\" at \"{exc.StackTrace}\".");
            UpdateExportBundleEntry(curBundle.Identifier, curBundle.CustomData, ExportBundleState.Failed);
          }
        }

        var ciProdArchiveAccessor = new CiProdArchiveHandler(_logger, _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxarConnectionString), _identifierColumnName, _dateColumnName)
        {
          IxarRestorePoint = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxarRestorePoint),
          IxarArchiveName = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxarArchiveName),
          TableNameTNexeed = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrDbAccessTableName),
          DateTimeFormat = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrDatetimeformat)
        };

        if (!await ArchiveProcessSuccessfullyFinished(ciProdArchiveAccessor, archivingItems))
        {
          DeleteSuccessfulBundles(bundles, archivingItems);

          _logger.LogWarning("[Step 6:] Not all parts could be archived.");
        }
        else
        {
          foreach (var curBundle in bundles)
          {
            DeleteExportBundleEntry(curBundle.Identifier);
          }

          _logger.LogInformation("[Step 6:] Archiving process successfully finished.");
        }

      }
      catch (Exception exc)
      {
        _logger.LogError($"Re-entering bundle copy process failed, because of \"{exc.Message}\" at \"{exc.StackTrace}\".");
      }
    }

    #endregion Public Methods

    #region Protected Methods

    /// <summary>
    /// Process list of archiving items.
    /// </summary>
    /// <param name="archivingItems">The archiving items.</param>
    protected async Task ProcessArchivingItems(IList<ArchivingItem> archivingItems)
    {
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
          bundleArchiveCount = await AssignArchiveItemToZipBundle(zipMetadata, archiveItem, bufferBundleItem, bundleArchiveCount);
        }

        _countArchives++;

        // If bundle size is reached or last zip archive was processed, check for CI production share consistency
        if ((bundleArchiveCount == _bundleSize) || (idx == (archivingItems.Count - 1)))
        {
          bundleArchiveCount = 0;

          await ProcessCreateBundleAndSendToCiShare(archivingItems, idx, bufferBundleItem);
        }
      }
    }

    /// <summary>
    /// Create additional archive files base on provided zip metadata. If operation was successful new entry is added to zip metadata list
    /// </summary>
    /// <param name="zipMetadata">Zip file metadata</param>
    /// <param name="archiveItem">Item to archive with given zip</param>
    /// <param name="bufferBundleItem">Buffer with all record ids</param>
    /// <param name="bundleArchiveCount">Current bundle size</param>
    /// <returns>New bundle size</returns>
    private async Task<int> AssignArchiveItemToZipBundle(ZipMetadata zipMetadata, ArchivingItem archiveItem,
          BufferBundleItem bufferBundleItem, int bundleArchiveCount)
    {
      var createdAddFilesSuccessfully = InitIxarAttributes(zipMetadata, archiveItem);

      if (createdAddFilesSuccessfully)
      {
        createdAddFilesSuccessfully = CreateAdditionalArchiveFiles(zipMetadata);
        _numberOfCreatedDirectories++;

        if (createdAddFilesSuccessfully)
          await CreateZipBundle(bufferBundleItem);

        zipMetadata.ZipArchive?.Dispose();
      }

      if (createdAddFilesSuccessfully)
      {
        _bundledZipMetaDataList.Add(new Tuple<ZipMetadata, bool>(zipMetadata, createdAddFilesSuccessfully));
        bundleArchiveCount++;
      }

      return bundleArchiveCount;
    }

    /// <summary>
    /// Send created bundle to CI input share. After that the state of bundle will be updated and export entry will be removed.
    /// </summary>
    /// <param name="archivingItems">All items that are currently involved in the archiving process</param>
    /// <param name="idx">Index of last processed item in list</param>
    /// <param name="bufferBundleItem">Bundle with all items that can be send to CI</param>
    private async Task ProcessCreateBundleAndSendToCiShare(IList<ArchivingItem> archivingItems, int idx, BufferBundleItem bufferBundleItem)
    {
      _bundledZipMetaDataList.Clear();

      _logger.LogInformation($"\n{_countArchives} zip archives processed.");

      if (idx == (archivingItems.Count - 1))
        await CreateZipBundle(bufferBundleItem, true);

      var bundleFName = bufferBundleItem.CustomJsonData!.BundleName;

      var bundleFPath = Path.Combine(_bundlesCachePath, bundleFName);

      MoveSingleBundleFromCacheFolderToCiInputShare(bundleFPath,
        _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyModuleCiInputShare));

      // Set bundle state to committed.
      CreateOrUpdateExportBundleEntry(bufferBundleItem, ExportBundleState.Committed);

      _logger.LogInformation($"Successfully processed abandoned bundle zip file \"{bundleFName}\".");

      if (Directory.Exists(_workingPath))
      {
        _logger.LogDebug($"Working path \"{_workingPath}\" already exists, starting to delete it.");
        Directory.Delete(_workingPath, true);
      }

      var ciProdArchiveAccessor = new CiProdArchiveHandler(_logger,
        _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxarConnectionString), _identifierColumnName, _dateColumnName)
      {
        IxarRestorePoint = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxarRestorePoint),
        IxarArchiveName = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxarArchiveName),
        TableNameTNexeed = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrDbAccessTableName),
        DateTimeFormat = _ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrDatetimeformat)
      };

      if (!await ArchiveProcessSuccessfullyFinished(ciProdArchiveAccessor, archivingItems))
      {
        _logger.LogWarning("Step 6: Not all parts could be archived.");
      }
      else
      {
        DeleteExportBundleEntry(bufferBundleItem.Identifier);

        _logger.LogInformation("Step 6: Archiving process successfully finished.");
      }
    }

    /// <summary>
    /// Gets all bundles that contain failed archiving items.
    /// </summary>
    /// <param name="archivingItems">The archiving items.</param>
    /// <returns>bundles that contain failed archiving items</returns>
    private IEnumerable<ExportDataBundle> GetFailedBundles(IEnumerable<ArchivingItem> archivingItems)
    {
      var failedBundles = new List<ExportDataBundle>();

      foreach (var curArchivingItem in archivingItems)
      {
        if (!curArchivingItem.WasSuccessfullyArchived && !failedBundles.Contains(curArchivingItem.ParentExportDataBundle!))
        {
          failedBundles.Add(curArchivingItem.ParentExportDataBundle!);
        }
      }

      return failedBundles;
    }

    /// <summary>
    /// Deletes the bundle entries that were successfully processed and do not contain any failed items.
    /// </summary>
    /// <param name="bundles">The bundles.</param>
    /// <param name="archivingItems">The archiving items.</param>
    private void DeleteSuccessfulBundles(IList<ExportDataBundle> bundles, IEnumerable<ArchivingItem> archivingItems)
    {
      // Retrieve failed bundles that will not be removed from internal AB tables.
      var failedBundles = new List<ExportDataBundle>(GetFailedBundles(archivingItems));

      var bundlesToBeDeleted = new List<ExportDataBundle>();

      foreach (var curBundle in bundles)
      {
        if (!failedBundles.Contains(curBundle))
        {
          bundlesToBeDeleted.Add(curBundle);
        }
      }

      foreach (var curDelBundle in bundlesToBeDeleted)
      {
        DeleteExportBundleEntry(curDelBundle.Identifier);
      }
    }

    /// <summary>
    /// Copies the zip files from working directory directory to bundles cache directory.
    /// </summary>
    /// <param name="bundleFilePath">Name of the bundle path.</param>
    /// <param name="bundlesCacheFolder">The bundles cache folder.</param>
    protected async Task CopyBundleToCacheFolder(string bundleFilePath, string bundlesCacheFolder)
    {
      var bundleFName = new FileInfo(bundleFilePath).Name;

      try
      {
        _logger.LogInformation($"Copying created file \"{bundleFName}\" to \"{bundlesCacheFolder}\".");
        await Task.Run(() => File.Copy(bundleFilePath, Path.Combine(bundlesCacheFolder, bundleFName), true));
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

          SecurelyDeleteFile(currFile);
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
        File.Copy(bundleFullPath, Path.Combine(ciInputShare, bundleFName), true);

        // Create corresponding empty ".log" file to show, that zip file can be processed. 
        var streamWriterLog = File.CreateText(Path.Combine(ciInputShare, string.Concat(Path.GetFileNameWithoutExtension(bundleFName), ".log")));
        streamWriterLog.Close();

        SecurelyDeleteFile(bundleFullPath);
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
      var elapsedMilliseconds = _stopWatch!.ElapsedMilliseconds;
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
    protected async Task<bool> ArchiveProcessSuccessfullyFinished(CiProdArchiveHandler ciProdArchiveAccessor, IList<ArchivingItem> archivingItems)
    {
      bool successfullyFinished;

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

        var failedArchivingItems = await WaitForFailedItems(ciProdArchiveAccessor, archivingItems, ciProdArchiveTimeOutMinutes);

        ProcessFailedArchivingItems(failedArchivingItems);

        var succeededArchivingItems = archivingItems.Where(ai => failedArchivingItems.All(ai2 => ai2.Identifier != ai.Identifier));

        ProcessSucceededArchivingItems(succeededArchivingItems);

        successfullyFinished = !failedArchivingItems.Any();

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

    /// <summary>
    /// Waits for failed items.
    /// </summary>
    /// <param name="ciProdArchiveAccessor">The ci product archive accessor.</param>
    /// <param name="archivingItems">The archiving items.</param>
    /// <param name="ciProdArchiveTimeOutMinutes">The ci product archive time out minutes.</param>
    /// <returns>a list of failed <see cref="ArchivingItem"/> instances, if found</returns>
    private async Task<List<ArchivingItem>> WaitForFailedItems(CiProdArchiveHandler ciProdArchiveAccessor, IList<ArchivingItem> archivingItems, uint ciProdArchiveTimeOutMinutes)
    {
      var stopWatchTimeOut = new Stopwatch();

      stopWatchTimeOut.Start();

      List<ArchivingItem> failedArchivingItems;

      do
      {
        await _delayProvider.SleepAsync(ThreadSleepMilliseconds);
        failedArchivingItems = new List<ArchivingItem>(ciProdArchiveAccessor.GetFailedArchivingItems(archivingItems, ciProdArchiveAccessor.IdentifierColumnName));

      } while (failedArchivingItems.Any() && (stopWatchTimeOut.Elapsed.TotalMinutes < ciProdArchiveTimeOutMinutes));

      stopWatchTimeOut.Stop();

      return failedArchivingItems;
    }

    /// <summary>
    /// Processes the failed archiving items.
    /// </summary>
    /// <param name="failedArchivingItems">The failed archiving items.</param>
    private void ProcessFailedArchivingItems(List<ArchivingItem>? failedArchivingItems)
    {
      if ((failedArchivingItems != null) && failedArchivingItems.Any())
      {
        _logger.LogWarning("The following items have not been imported successfully:");

        foreach (var curFailedArchivingItem in failedArchivingItems)
        {
          _logger.LogWarning($"Archiving item with RecordIdentifier: {curFailedArchivingItem.RecordId}, Identifier: {curFailedArchivingItem.Identifier}, " +
                             $"ProgressDate / IdentifierDate: {curFailedArchivingItem.IdDate}, ArchiveName: {curFailedArchivingItem.ArchiveName} and " +
                             $"ParentExportDataBundle.Identifier: {((curFailedArchivingItem.ParentExportDataBundle != null) ? curFailedArchivingItem.ParentExportDataBundle.Identifier : "(null)")} could not be archived successfully.");

          curFailedArchivingItem.WasSuccessfullyArchived = false;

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
    }

    /// <summary>
    /// Processes the succeeded archiving items.
    /// </summary>
    /// <param name="succeededArchivingItems">The succeeded archiving items.</param>
    private void ProcessSucceededArchivingItems(IEnumerable<ArchivingItem> succeededArchivingItems)
    {
      foreach (var curSucceededArchivingItem in succeededArchivingItems)
      {
        curSucceededArchivingItem.WasSuccessfullyArchived = true;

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

      foreach (var curJsonProperty in archiveItem.MetaInfo!.RootElement.EnumerateObject())
      {
        _ixarAttributes.AddJsonAttribute(curJsonProperty.Name, curJsonProperty.Value);
        _ixarAttributes.AddAttribute(curJsonProperty.Name, curJsonProperty.Value.ToString());
      }

      if (!string.IsNullOrWhiteSpace(archiveItem.ContentHash))
      {
        _logger.LogDebug($"The following hash_code will be added: \"{string.Concat(Sha256Prefix, archiveItem.ContentHash)}\".");
        _ixarAttributes.AddAttribute(HashCodeKey, string.Concat(Sha256Prefix, archiveItem.ContentHash));
      }

      return true;
    }

    /// <summary>
    /// Creates the additional archive files.
    /// </summary>
    /// <param name="zipMetadata">The zip metadata.</param>
    /// <returns>
    ///   <c>true</c>, if successful; otherwise <c>false</c>
    /// </returns>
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
      _logger.LogInformation($"Created directory: {destinationDirectory}");

      var newZipPath = Path.Combine(destinationDirectory, zipMetadata.ArchiveName);
      var stream = File.Create(newZipPath);
      stream.Write(zipMetadata.ZipData);
      stream.Close();
      _logger.LogInformation($"Created zip file: {newZipPath}");

      _listCreatedDirectories.Add(destinationDirectory);

      using (var streamWriter = File.CreateText(Path.Combine(destinationDirectory, "COMMANDS")))
      {
        streamWriter.Write(GetCommandsFileString());
        _logger.LogInformation("Created COMMANDS file");
      }

      using (var streamWriter = File.CreateText(Path.Combine(destinationDirectory, "IXATTR")))
      {
        streamWriter.Write(GetIxattrFileContentString());
        _logger.LogInformation("Created IXATTR file");
      }

      var fileStream = File.Create(Path.Combine(destinationDirectory, "LOG"));
      fileStream.Close();
      _logger.LogInformation("Created LOG file");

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

        _delayProvider.SleepAsync(500);
      }
      catch (Exception exc)
      {
        _logger.LogError(exc, "Error occurred while creating file.");
        return false;
      }

      for (var idx = 0; File.Exists(filePath) && (idx < MaxDeleteCount); idx++)
      {
        try
        {
          File.Delete(filePath);
        }
        catch (Exception exc)
        {
          _logger.LogWarning(exc, "Warning: Failed to delete file.");
        }

        _delayProvider.SleepAsync(500);
      }

      _logger.LogInformation("Can Write to path: {0}", path);

      return true;
    }

    /// <summary>
    /// Securely deletes a file.
    /// </summary>
    /// <param name="filePath">The file path.</param>
    public virtual void SecurelyDeleteFile(string filePath)
    {
      for (var idx = 0; File.Exists(filePath) && (idx < MaxDeleteCount); idx++)
      {
        try
        {
          File.Delete(filePath);
          _delayProvider.SleepAsync(500);
        }
        catch (Exception ex)
        {
          _logger.LogError(ex, $"Error occurred while deleting file: {filePath}");
        }
      }
    }


    /// <summary>
    /// Determines whether the specified path is invalid.
    /// </summary>
    /// <param name="path">The path.</param>
    /// <returns>
    ///   <c>true</c> if the specified path is invalid; otherwise, <c>false</c>.
    /// </returns>
    private bool IsPathInvalid(string path)
    {
      var invalidPaths = new List<string> { "/proc", "/usr", "/sys", "/var", "/root", "/etc", "/bin", "/dev", "/boot" };

      var rootPath = Path.GetPathRoot(path) ?? string.Empty;

      return invalidPaths.Contains(rootPath);
    }

    #region BUNDLING

    /// <summary>
    /// Creates a zip bundle file.
    /// </summary>
    /// <param name="bufferBundleItem">The buffer bundle item.</param>
    /// <param name="skipCondition">if set to <c>true</c> skip condition.</param>
    private async Task CreateZipBundle(BufferBundleItem bufferBundleItem, bool skipCondition = false)
    {
      if ((!skipCondition && (_numberOfCreatedDirectories % _bundleSize != 0)) || (_listCreatedDirectories.Count == 0))
        return;

      var bundleName = CreateBundleName();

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

      await BundleZipInternal(bundlePath);

      bufferBundleItem.CustomJsonData = new BundleCustomData
      {
        BundleName = $"{bundleName}{ZipExtension}"
      };

      CreateOrUpdateExportBundleEntry(bufferBundleItem, ExportBundleState.InProgress);

      try
      {
        if (Directory.Exists(bundlePath))
        {
          DeleteFilesRecursively(bundlePath);
          Directory.Delete(bundlePath, true);
        }
      }
      catch (Exception exc)
      {
        _logger.LogError($"Could not recursively delete directory \"{bundlePath}\", because of \"{exc.Message}\".");
        throw;
      }

      _listCreatedDirectories.Clear();
    }

    /// <summary>
    /// Bundles the zip file (internal method).
    /// </summary>
    /// <param name="bundlePath">The bundle path.</param>
    private async Task BundleZipInternal(string bundlePath)
    {
      var sbDirs = new StringBuilder();
      var sbDirsNotExisting = new StringBuilder();
      foreach (var sourceDirectoryPath in _listCreatedDirectories)
      {
        sbDirs.Append($"{sourceDirectoryPath}, ");

        if (!Directory.Exists(sourceDirectoryPath))
        {
          sbDirsNotExisting.Append($"{sourceDirectoryPath}, ");
        }
      }

      if (sbDirsNotExisting.Length > 0)
      {
        _logger.LogDebug($"Checking list of created directories: {sbDirs}, the following do not exist any more: {sbDirsNotExisting}.");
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

      await CopyBundleToCacheFolder(bundleZipFPath, _bundlesCachePath);
    }

    /// <summary>
    /// Generate new bundle name
    /// </summary>
    /// <returns>Bundle name</returns>
    private string CreateBundleName()
    {
      var bundleProductPrefix = _ixarAttributes.GetSettings(ZfhConstants.BundleProductPrefix);
      var uuidSb = new StringBuilder();
      uuidSb.Append(Guid.NewGuid().ToString().Replace("-", ""));

      var random = new Random();
      for (var idx = 0; idx < 4; idx++)
      {
        var character = (random.Next() % 2 == 0) ? (char)random.Next(65, 90) : (char)random.Next(97, 122);
        uuidSb.Append(character);
      }

      return $"{bundleProductPrefix}_{uuidSb}";
    }

    /// <summary>
    /// Creates or updates the export bundle entry.
    /// </summary>
    /// <param name="bufferBundleItem">The buffer bundle item.</param>
    /// <param name="exportBundleState">State of the export bundle.</param>
    private void CreateOrUpdateExportBundleEntry(BufferBundleItem bufferBundleItem, ExportBundleState exportBundleState)
    {
      if (!bufferBundleItem.IsCreated)
      {
        bufferBundleItem.Identifier = _mediator.Send(new ExportBundleCreate
        {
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
          CustomData = JsonSerializer.Serialize(bufferBundleItem.CustomJsonData),
          State = exportBundleState
        }).GetAwaiter().GetResult();

        if (!sendRes)
        {
          _logger.LogWarning($"Synchronization with database failed for \"{nameof(ExportBundleUpdate)}\".");
        }
      }
    }

    /// <summary>
    /// Updates the export bundle entry.
    /// </summary>
    /// <param name="bundleIdentifier">The bundle identifier.</param>
    /// <param name="bundleCustomData">The bundle custom data.</param>
    /// <param name="exportBundleState">State of the export bundle.</param>
    private void UpdateExportBundleEntry(Guid bundleIdentifier, string? bundleCustomData, ExportBundleState exportBundleState)
    {
      var sendRes = _mediator.Send(new ExportBundleUpdate
      {
        Identifier = bundleIdentifier,
        CustomData = bundleCustomData,
        State = exportBundleState
      }).GetAwaiter().GetResult();

      if (!sendRes)
      {
        _logger.LogWarning($"Synchronization with database failed for \"{nameof(ExportBundleUpdate)}\".");
      }
    }

    /// <summary>
    /// Deletes the export bundle entry.
    /// </summary>
    /// <param name="bufferBundleItemId">The buffer bundle item identifier.</param>
    private void DeleteExportBundleEntry(Guid bufferBundleItemId)
    {
      // If entries in table "ABR_EXP_BUNDLE" shouldn't be deleted for specific tests, exit method.
      if (!RemoveBundleEntriesFromDb)
      {
        _logger.LogWarning($"Config setting \"removeBundleEntriesFromDb\" is set to false, so bundle entries are not deleted from database table.");
        return;
      }

      var sendRes = _mediator.Send(new ExportBundleDelete
      {
        Identifier = bufferBundleItemId
      }).GetAwaiter().GetResult();

      if (!sendRes)
      {
        _logger.LogWarning($"Synchronization with database failed for \"{nameof(ExportBundleDelete)}\".");
      }
    }

    /// <summary>Deletes the files recursively.</summary>
    /// <param name="path">The path.</param>
    private void DeleteFilesRecursively(string path)
    {
      _logger.LogDebug($"Starting to delete files recursively for path \"{path}\".");

      if (!Directory.Exists(path))
      {
        _logger.LogInformation($"Path \"{path}\" does not exist any more and does not need to be deleted.");
        return;
      }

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

      var builder = new StringBuilder();

      builder.AppendLine("NEWDOC");
      builder.AppendLine($"DOCIDATTR {ixarDatabaseTable}|docid|1|{_ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrDocid)}|");
      builder.AppendLine($"ARCHIVIDATTR {ixarDatabaseTable}|archivid|1|{_ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrArchivid)}|");
      builder.AppendLine($"ATTRIBUTES {ixarDatabaseTable}|docformat|1|{_ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrDocformat)}|");
      builder.AppendLine($"ATTRIBUTES {ixarDatabaseTable}|archdate|3|{_ixarAttributes.GetSettings(ZfhConstants.SettingsKeyIxattrArchdate)}|");

      AppendAttributes(builder, ixarDatabaseTable);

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

      foreach (var curAttribute in _ixarAttributes.Attributes!)
      {
        if (!_ixarAttributes.DataTypeMappings!.ContainsKey(curAttribute.Key))
        {
          var message = $"Data type for meta data value \"{curAttribute.Key}\" was not provided.";
          _logger.LogError(message);

          throw new InvalidOperationException(message);
        }

        switch (_ixarAttributes.DataTypeMappings[curAttribute.Key])
        {
          case "3":
            {
              //TO_TIMESTAMP_TZ('2015-02-26 02:03:53.558167 +00:00', 'YYYY-MM-DD HH24:MI:SS.FF TZH:TZM')
              // Value is of type date (3).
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

      foreach (var curJsonAttribute in _ixarAttributes.JsonAttributes!)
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
