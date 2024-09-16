using Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem.Extensions;
using Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem.Shared.Configuration;
using Bosch.Nexeed.ArchivingBridge.Adapter.Shared.Model;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem.Commands
{
  internal class FileSystemExportHandler
  {
    #region Constants

    private const int ThreadSleepTimeFileOps = 500;
    private const int MaxDeleteCount = 4;

    private const string TestFName = "QdeTestFile1.tst";

    #endregion Constants

    #region Private Var(s) 

    private readonly ILogger _logger;
    private readonly IMediator _mediator;
    private readonly FileSystemConfig _fileSystemCfg;

    private string _workingPath;
    private readonly string _archiveRootPath;

    #endregion Private Var(s)

    #region Properties

    /// <summary>
    /// Gets the name of the working dir.
    /// </summary>
    /// <value>
    /// The name of the working dir.
    /// </value>
    protected string WorkingDirName { get; private set; }

    /// <summary>
    /// Gets or sets the name of the unique identifier.
    /// </summary>
    /// <value>
    /// The name of the unique identifier.
    /// </value>
    public string UniqueIdentifierName { get; }

    /// <summary>
    /// Gets or sets the name of the unique date.
    /// </summary>
    /// <value>
    /// The name of the unique date.
    /// </value>
    public string UniqueDateName { get; }

    /// <summary>
    /// Gets the archive path pattern.
    /// </summary>
    /// <value>
    /// The archive path pattern.
    /// </value>
    public string ArchivePathPattern { get; }

    #endregion Properties

    #region Constructor(s)

    /// <summary>
    /// Initializes a new instance of the <see cref="FileSystemExportHandler"/> class.
    /// </summary>
    /// <param name="fileSystemConfig">The file system configuration.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="mediator">The mediator.</param>
    /// <exception cref="System.ArgumentException">
    /// The directory {workingTempDirectory} for the configuration value {fileSystemConfig.GetType().GetJsonAttributeName(nameof(fileSystemConfig.TempDataPath))} does not exist!
    /// or
    /// The directory {workingTempDirectory} for the configuration value {fileSystemConfig.GetType().GetJsonAttributeName(nameof(fileSystemConfig.TempDataPath))} does not allow write access.
    /// or
    /// The directory {_archiveRootPath} for the key {fileSystemConfig.GetType().GetJsonAttributeName(nameof(fileSystemConfig.ArchiveRootPath))} does not exist or access is denied!
    /// or
    /// The directory {_archiveRootPath} for the key {fileSystemConfig.GetType().GetJsonAttributeName(nameof(fileSystemConfig.ArchiveRootPath))} does not allow write access.
    /// </exception>
    public FileSystemExportHandler(FileSystemConfig fileSystemConfig, ILogger logger, IMediator mediator)
    {
      _fileSystemCfg = fileSystemConfig;
      _logger = logger;
      _mediator = mediator;

      var workingTempDirectory = fileSystemConfig.TempDataPath;
      if (!Directory.Exists(workingTempDirectory))
      {
        _logger.LogError($"The directory {workingTempDirectory} for the configuration value {fileSystemConfig.GetType().GetJsonAttributeName(nameof(fileSystemConfig.TempDataPath))} does not exist!");
        throw new ArgumentException($"The directory {workingTempDirectory} for the configuration value {fileSystemConfig.GetType().GetJsonAttributeName(nameof(fileSystemConfig.TempDataPath))} does not exist!");
      }

      if (!CanWriteToPath(workingTempDirectory))
      {
        _logger.LogError($"The directory {workingTempDirectory} for the configuration value {fileSystemConfig.GetType().GetJsonAttributeName(nameof(fileSystemConfig.TempDataPath))} does not allow write access.");
        throw new ArgumentException($"The directory {workingTempDirectory} for the configuration value {fileSystemConfig.GetType().GetJsonAttributeName(nameof(fileSystemConfig.TempDataPath))} does not allow write access.");
      }

      _archiveRootPath = fileSystemConfig.ArchiveRootPath;
      if (!Directory.Exists(_archiveRootPath))
      {
        _logger.LogError($"The directory {_archiveRootPath} for the key {fileSystemConfig.GetType().GetJsonAttributeName(nameof(fileSystemConfig.ArchiveRootPath))} does not exist or access is denied!");
        throw new ArgumentException($"The directory {_archiveRootPath} for the key {fileSystemConfig.GetType().GetJsonAttributeName(nameof(fileSystemConfig.ArchiveRootPath))} does not exist or access is denied!");
      }

      if (!CanWriteToPath(_archiveRootPath))
      {
        _logger.LogError($"The directory {_archiveRootPath} for the key {fileSystemConfig.GetType().GetJsonAttributeName(nameof(fileSystemConfig.ArchiveRootPath))} does not allow write access.");
        throw new ArgumentException($"The directory {_archiveRootPath} for the key {fileSystemConfig.GetType().GetJsonAttributeName(nameof(fileSystemConfig.ArchiveRootPath))} does not allow write access.");
      }

      WorkingDirName = string.Empty;
      _workingPath = string.Empty;

      UniqueIdentifierName = fileSystemConfig.UniqueIdentifierPropertyName;
      UniqueDateName = fileSystemConfig.UniqueDatePropertyName;
      ArchivePathPattern = fileSystemConfig.PathPattern;

      _logger.LogInformation($"FileSystemExportHandler initialized with TempDataPath: {workingTempDirectory}, ArchiveRootPath: {_archiveRootPath}");
    }

    #endregion Constructor(s)

    #region Public Methods

    /// <summary>
    /// Archives the zip files.
    /// </summary>
    /// <param name="exportDataRecordItems">The export data record items.</param>
    public void ArchiveZipFiles(IEnumerable<ExportDataRecord> exportDataRecordItems)
    {
      Console.WriteLine($"Archiving zip files to file system started at: {DateTime.Now:yyyy-MM-dd HH:mm:ss zzz}.");
      _logger.LogInformation($"Archiving zip files to file system started at: {DateTime.Now:yyyy-MM-dd HH:mm:ss zzz}.");

      InitWorkingPath(_fileSystemCfg);

      if (Directory.Exists(_workingPath))
      {
        Console.WriteLine($"Archiving zip files to file system failed, because working directory '{_workingPath}' exists already!");
        _logger.LogError($"Archiving zip files to file system failed, because working directory '{_workingPath}' exists already!");
        return;
      }

      Directory.CreateDirectory(_workingPath);

      foreach (var exportDataRecordItem in exportDataRecordItems)
      {
        StoreZipFile(exportDataRecordItem);
      }

      Directory.Delete(_workingPath, true);

      Console.WriteLine($"Archiving zip files to file system finished at: {DateTime.Now:yyyy-MM-dd HH:mm:ss zzz}.");
      _logger.LogInformation($"Archiving zip files to file system finished at: {DateTime.Now:yyyy-MM-dd HH:mm:ss zzz}.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Initializes the working path.
    /// </summary>
    /// <param name="fileSystemConfig">The file system configuration.</param>
    private void InitWorkingPath(FileSystemConfig fileSystemConfig)
    {
      WorkingDirName = $"wd_{Guid.NewGuid():N}";
      _workingPath = Path.Combine(fileSystemConfig.TempDataPath, WorkingDirName);
    }

    /// <summary>
    /// Stores a single zip file into file archive.
    /// </summary>
    /// <param name="exportDataRecord">The export data record.</param>
    /// 
    private void StoreZipFile(ExportDataRecord exportDataRecord)
    {
      var zipFileName = $"{Guid.NewGuid()}.zip";

      try
      {
        var archivingItem = new ArchivingItem(_logger,exportDataRecord, UniqueIdentifierName, UniqueDateName, ArchivePathPattern);
        var archivePath = Path.Combine(_archiveRootPath, archivingItem.ParsedArchivePath);
        Console.WriteLine($"Archive path for zip file \"{zipFileName}\" is \"{archivePath}\".");
        _logger.LogInformation($"Archive path for zip file \"{zipFileName}\" is \"{archivePath}\".");

        UpdateExportBufferEntry(exportDataRecord.Identifier, ExportState.InProgress);

        CreateZipFile(zipFileName, exportDataRecord.ContentData);
        CreateArchiveFolderIfNotExists(archivePath);
        MoveZipFileToArchiveFolder(zipFileName, archivePath);

        UpdateExportBufferEntry(exportDataRecord.Identifier, ExportState.Committed);
      }
      catch (Exception exc)
      {
        Console.WriteLine("FileSystemExportHandler.StoreZipFile  {0}", exc.Message);
        UpdateExportBufferEntry(exportDataRecord.Identifier, ExportState.Failed, $"Zip file with name \"{zipFileName}\" has not been exported to file system successfully, because of \"{exc.Message}\".");
        _logger.LogError($"Zip file with name \"{zipFileName}\" has not been exported to file system successfully, because of \"{exc.Message}\".");

        throw;
      }
    }

    /// <summary>
    /// Res the enter zip files copy process.
    /// </summary>
    /// <param name="exportDataRecords">The export data records.</param>
    public void ReEnterZipFilesCopyProcess(ICollection<ExportDataRecord> exportDataRecords)
    {
      _logger.LogInformation($"Re-entering copy process for {exportDataRecords.Count} zip files to export to file system.");

      ArchiveZipFiles(exportDataRecords);

      _logger.LogInformation($"Re-enter copy process finished for {exportDataRecords.Count} zip files to export to file system.");
    }

    /// <summary>
    /// Creates the zip file.
    /// </summary>
    /// <param name="zipFileName">Name of the zip file.</param>
    /// <param name="zipContent">Content of the zip.</param>
    private void CreateZipFile(string zipFileName, byte[]? zipContent)
    {
      FileStream? zipFileStream = null;
      var zipFilePath = Path.Combine(_workingPath, zipFileName);
      Console.WriteLine($"zipFilePath : {zipFilePath}");
      try
      {
        zipFileStream = File.Create(zipFilePath);
        zipFileStream.Write(zipContent);
        _logger.LogInformation($"Zip file \"{zipFileName}\" created successfully at \"{_workingPath}\".");
      }
      catch (Exception exc)
      {
        Console.WriteLine("FileSystemExportHandler.CreateZipFile  {0}", exc.Message);
        _logger.LogError($"Error writing zip file \"{zipFilePath}\" for file export: {exc}.");
        throw;
      }
      finally
      {
        zipFileStream?.Close();
      }
    }

    /// <summary>
    /// Creates the archive folder if not exists.
    /// </summary>
    /// <param name="archiveFolder">The archive folder.</param>
    private void CreateArchiveFolderIfNotExists(string archiveFolder)
    {
      try
      {
        if (!Directory.Exists(archiveFolder))
        {
          Directory.CreateDirectory(archiveFolder);
        }
      }
      catch (Exception exc)
      {
        _logger.LogError($"Error creating archive folder \"{archiveFolder}\" for file export: {exc}.");
        throw;
      }
    }

    /// <summary>
    /// Moves the zip file to the archive folder.
    /// </summary>
    /// <param name="zipFileName">Name of the zip file.</param>
    /// <param name="archiveFolder">The archive folder.</param>
    private void MoveZipFileToArchiveFolder(string zipFileName, string archiveFolder)
    {
      var zipFilePath = Path.Combine(_workingPath, zipFileName);

      try
      {
        Console.WriteLine($"FileSystemExportHandler.MoveZipFileToArchiveFolder  {zipFilePath}");
        File.Copy(zipFilePath, Path.Combine(archiveFolder, zipFileName));

        Thread.Sleep(ThreadSleepTimeFileOps);

        SecurelyDeleteFile(zipFilePath);

        _logger.LogInformation($"Zip file \"{zipFileName}\" moved to archive folder \"{archiveFolder}\".");
      }
      catch (Exception exc)
      {
        Console.WriteLine("FileSystemExportHandler.MoveZipFileToArchiveFolder  {0}", exc.Message);
        _logger.LogError($"Error moving zip file \"{zipFilePath}\" to archive folder: {exc}.");
        throw;
      }
    }

    /// <summary>
    /// Updates the export buffer entry.
    /// </summary>
    /// <param name="identifier">The identifier.</param>
    /// <param name="exportState">State of the export.</param>
    /// <param name="message">The message.</param>
    private void UpdateExportBufferEntry(Guid identifier, ExportState exportState, string? message = null)
    {
      bool sendRes;

      if (!String.IsNullOrWhiteSpace(message))
      {
        sendRes = _mediator.Send(new BufferItemStateUpdate
        {
          Identifier = identifier,
          ArchivingState = exportState,
          Message = message
        }).GetAwaiter().GetResult();
      }
      else
      {
        sendRes = _mediator.Send(new BufferItemStateUpdate
        {
          Identifier = identifier,
          ArchivingState = exportState
        }).GetAwaiter().GetResult();
      }

      if (!sendRes)
      {
        Console.WriteLine($"Could not update export buffer item in database!");
        _logger.LogError($"Could not update export buffer item in database!");
      }
    }

    /// <summary>Determines whether this instance can write to specified path.</summary>
    /// <param name="path">The path.</param>
    /// <returns>
    ///   <c>true</c> if this instance can write to specified path; otherwise, <c>false</c>.</returns>
    private bool CanWriteToPath(string path)
    {
      var filePath = Path.Combine(path, TestFName);

      try
      {
        var streamWriter = File.CreateText(filePath);
        streamWriter.WriteLine("Test");
        streamWriter.Flush();
        streamWriter.Close();

        Thread.Sleep(ThreadSleepTimeFileOps);
      }
      catch (Exception exc)
      {
        _logger.LogError($"Error writing to path \"{path}\": {exc}");
        return false;
      }

      for (var idx = 0; File.Exists(filePath) && (idx < MaxDeleteCount); idx++)
      {
        File.Delete(filePath);

        Thread.Sleep(ThreadSleepTimeFileOps);
      }

      _logger.LogInformation($"Successfully wrote to path \"{path}\"");
      return true;
    }

    /// <summary>
    /// Securely deletes a file.
    /// </summary>
    /// <param name="filePath">The file path.</param>
    private void SecurelyDeleteFile(string filePath)
    {
      for (var idx = 0; File.Exists(filePath) && (idx < MaxDeleteCount); idx++)
      {
        try
        {
          File.Delete(filePath);
          _logger.LogInformation($"File \"{filePath}\" securely deleted.");
        }
        catch (Exception exc)
        {
          _logger.LogError($"Error securely deleting file \"{filePath}\": {exc}");
          throw;
        }

        Thread.Sleep(ThreadSleepTimeFileOps);
      }
    }

    #endregion Private Methods
  }
}
