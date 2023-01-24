using Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem.Shared.Configuration;
using Bosch.Nexeed.ArchivingBridge.Model.Export;
using Bosch.Nexeed.ArchivingBridge.Adapter.FileSystem.Extensions;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using Bosch.Nexeed.ArchivingBridge.Adapter.Shared.Helpers;
using Bosch.Nexeed.ArchivingBridge.Adapter.Shared.Model;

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

    private readonly FileSystemConfig _fileSystemConfig;
    private readonly ILogger _logger;
    private readonly IMediator _mediator;

    private string _workingPath;
    private string _archiveRootPath;

    #endregion Private Var(s)

    #region Properties

    /// <summary>
    /// Gets the name of the working dir.
    /// </summary>
    /// <value>
    /// The name of the working dir.
    /// </value>
    protected string WorkingDirName { get; }

    /// <summary>
    /// Gets or sets the name of the unique identifier.
    /// </summary>
    /// <value>
    /// The name of the unique identifier.
    /// </value>
    public string UniqueIdentifierName { get; set; }

    /// <summary>
    /// Gets or sets the name of the unique date.
    /// </summary>
    /// <value>
    /// The name of the unique date.
    /// </value>
    public string UniqueDateName { get; set; }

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
      _fileSystemConfig = fileSystemConfig;
      _logger = logger;
      _mediator = mediator;

      var workingTempDirectory = fileSystemConfig.TempDataPath;
      if (!Directory.Exists(workingTempDirectory))
        throw new ArgumentException($"The directory {workingTempDirectory} for the configuration value {fileSystemConfig.GetType().GetJsonAttributeName(nameof(fileSystemConfig.TempDataPath))} does not exist!");

      if (!CanWriteToPath(workingTempDirectory))
        throw new ArgumentException($"The directory {workingTempDirectory} for the configuration value {fileSystemConfig.GetType().GetJsonAttributeName(nameof(fileSystemConfig.TempDataPath))} does not allow write access.");

      _archiveRootPath = fileSystemConfig.ArchiveRootPath;
      if (!Directory.Exists(_archiveRootPath))
        throw new ArgumentException($"The directory {_archiveRootPath} for the key {fileSystemConfig.GetType().GetJsonAttributeName(nameof(fileSystemConfig.ArchiveRootPath))} does not exist or access is denied!");

      if (!CanWriteToPath(_archiveRootPath))
        throw new ArgumentException($"The directory {_archiveRootPath} for the key {fileSystemConfig.GetType().GetJsonAttributeName(nameof(fileSystemConfig.ArchiveRootPath))} does not allow write access.");

      WorkingDirName = $"wd_{Guid.NewGuid():N}";
      _workingPath = Path.Combine(workingTempDirectory, WorkingDirName);

      UniqueIdentifierName = fileSystemConfig.UniqueIdentifierPropertyName;
      UniqueDateName = fileSystemConfig.UniqueDatePropertyName;
    }

    #endregion Constructor(s)

    #region Public Methods

    /// <summary>
    /// Archives the zip files.
    /// </summary>
    /// <param name="exportDataRecordItems">The export data record items.</param>
    public void ArchiveZipFiles(IEnumerable<ExportDataRecord> exportDataRecordItems)
    {
      _logger.LogInformation(DateTime.Now.ToString("Archiving zip files to file system started at: yyyy-MM-dd HH:mm:ss zzz."));

      foreach (var exportDataRecordItem in exportDataRecordItems)
      {
        StoreZipFile(exportDataRecordItem);
      }

      _logger.LogInformation(DateTime.Now.ToString("Archiving zip files to file system finished at: yyyy-MM-dd HH:mm:ss zzz."));
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Stores a single zip file into file archive.
    /// </summary>
    /// <param name="exportDataRecord">The export data record.</param>
    /// 
    private void StoreZipFile(ExportDataRecord exportDataRecord)
    {
      var zipFileName = $"{Guid.NewGuid()}.zip";

      var archivingItem = new ArchivingItem(exportDataRecord, UniqueIdentifierName, UniqueDateName);
      var archivePath = Path.Combine(_archiveRootPath, archivingItem.IdDate.Year.ToString(),
        archivingItem.IdDate.Month.ToString(), archivingItem.IdDate.Day.ToString(), archivingItem.IdDate.Hour.ToString());

      _logger.LogInformation($"Archive path for zip file \"{zipFileName}\" is \"{archivePath}\".");

      CreateZipFile(zipFileName, exportDataRecord.ContentData);
      MoveZipFileToArchiveFolder(zipFileName, archivePath);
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

      try
      {
        zipFileStream = File.Create(zipFilePath);
        zipFileStream.Write(zipContent);
      }
      catch (Exception exc)
      {
        _logger.LogError($"Error writing zip file \"{zipFilePath}\" for file export: {exc}.");
        throw;
      }
      finally
      {
        zipFileStream?.Close();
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
        File.Copy(zipFilePath, Path.Combine(archiveFolder, zipFileName));

        Thread.Sleep(ThreadSleepTimeFileOps);

        SecurelyDeleteFile(zipFilePath);
      }
      catch (Exception exc)
      {
        _logger.LogError($"Error moving zip file \"{zipFilePath}\" to archive folder: {exc}.");
        throw;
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
        return false;
      }

      for (var idx = 0; File.Exists(filePath) && (idx < MaxDeleteCount); idx++)
      {
        File.Delete(filePath);

        Thread.Sleep(ThreadSleepTimeFileOps);
      }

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
        File.Delete(filePath);

        Thread.Sleep(ThreadSleepTimeFileOps);
      }
    }

    #endregion Private Methods
  }
}
