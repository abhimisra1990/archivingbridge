using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Validation;

/// <summary>
/// Validates ZIP files.
/// </summary>
public class ZipFileValidator
{
  private readonly HttpClient _httpClient;
  private readonly ILogger<ZipFileValidator> _logger;

  public ZipFileValidator(HttpClient httpClient, ILogger<ZipFileValidator> logger)
  {
    _httpClient = httpClient;
    _logger = logger;
  }

  /// <summary>
  /// Check whether the file is a valid ZIP file.
  /// </summary>
  /// <param name="file">The file to validate.</param>
  /// <returns>True if the file is a valid ZIP file, false otherwise.</returns>
  public async Task<bool> IsZipFile(FileInfo file)
  {
    byte[] expectedSignature = { 0x50, 0x4B, 0x03, 0x04 };
    byte[] fileSignature = new byte[4];

    try
    {
      using (FileStream fileStream = file.OpenRead())
      {
        await fileStream.ReadAsync(fileSignature, 0, 4);
      }
    }
    catch (IOException ex)
    {
      _logger.LogError(ex, null);
      return false;
    }

    return CheckZipSignature(fileSignature, expectedSignature);
  }

  /// <summary>
  /// Check whether the file at the specified URL is a valid ZIP file.
  /// </summary>
  /// <param name="url">The URL of the file to validate.</param>
  /// <returns>True if the file is a valid ZIP file, false otherwise.</returns>
  public async Task<bool> IsZipFile(string url)
  {
    byte[] expectedSignature = { 0x50, 0x4B, 0x03, 0x04 };
    try
    {
      HttpResponseMessage response = await _httpClient.GetAsync(url);

      if (response.IsSuccessStatusCode)
      {
        byte[] fileContent = await response.Content.ReadAsByteArrayAsync();

        if (fileContent.Length < 2)
        {
          _logger.LogWarning("File is too small to contain a ZIP signature {length}", fileContent.Length);
          return false; // File is too small to contain a ZIP signature
        }

        byte[] fileSignature = new byte[4];
        Array.Copy(fileContent, fileSignature, 4);

        return CheckZipSignature(fileSignature, expectedSignature);
      }
    }
    catch (HttpRequestException exception)
    {
      _logger.LogError(exception, null);
      return false;
    }
    _logger.LogWarning("The file content does not match the ZIP signature or the request was not successful");
    return false; // The file content does not match the ZIP signature or the request was not successful
  }

  private static bool CheckZipSignature(byte[] fileSignature, byte[] expectedSignature)
  {
    for (int i = 0; i < 4; i++)
    {
      if (fileSignature[i] != expectedSignature[i])
      {
        return false;
      }
    }
    return true;
  }
}
