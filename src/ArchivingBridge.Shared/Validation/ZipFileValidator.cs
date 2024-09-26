using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Validation;

/// <summary>
/// Validates ZIP files.
/// </summary>
public class ZipFileValidator : IZipFileValidator
{
  private readonly ILogger<ZipFileValidator> _logger;
  private readonly byte[] _expectedSignature = { 0x50, 0x4B, 0x03, 0x04 };
  private readonly byte[] _fileSignature = new byte[4];

  public ZipFileValidator(ILogger<ZipFileValidator> logger)
  {
    _logger = logger;
  }

  /// <summary>
  /// Check whether the file is a valid ZIP file.
  /// </summary>
  /// <param name="file">The file to validate.</param>
  /// <returns>True if the file is a valid ZIP file, false otherwise.</returns>
  public async Task<bool> IsZipFile(FileInfo file)
  {
    try
    {
      using (FileStream fileStream = file.OpenRead())
      {
        await fileStream.ReadAsync(_fileSignature, 0, 4);
      }
    }
    catch (IOException ex)
    {
      _logger.LogError(ex, $"Error occured on ZipFileValidator : IsZipFile : {ex.Message}");
      return false;
    }

    return CheckZipSignature(_fileSignature, _expectedSignature);
  }

  /// <summary>
  /// Check whether the file at the specified content is a valid ZIP file.
  /// </summary>
  /// <param name="url">The URL of the file to validate.</param>
  /// <returns>True if the file is a valid ZIP file, false otherwise.</returns>
  public async Task<bool> IsZipFile(byte[] fileContent)
  {
    if (fileContent.Length < 4)
    {
      _logger.LogWarning($"File is too small to contain a ZIP signature {fileContent.Length}");
      return false;
    }

    Array.Copy(fileContent, _fileSignature, 4);

    return await Task.FromResult(CheckZipSignature(_fileSignature, _expectedSignature));
  }

  /// <summary>
  /// Check whether the signature is a valid ZIP file.
  /// </summary>
  /// <param name="fileSignature"></param>
  /// <param name="expectedSignature"></param>
  /// <returns>True if the signature is a valid, false otherwise.</returns>
  private bool CheckZipSignature(byte[] fileSignature, byte[] expectedSignature)
  {
    for (int i = 0; i < 4; i++)
    {
      if (fileSignature[i] != expectedSignature[i])
      {
        _logger.LogError("The File is invalid and contains an invalid signature.");
        return false;
      }
    }
    return true;
  }
}
