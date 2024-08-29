namespace Bosch.Nexeed.ArchivingBridge.Validation;

/// <summary>
/// Validates ZIP files.
/// </summary>
public class ZipFileValidator
{
  private readonly HttpClient _httpClient;

  public ZipFileValidator(HttpClient httpClient)
  {
    _httpClient = httpClient;
  }

  /// <summary>
  /// Check whether the file is a valid ZIP file.
  /// </summary>
  /// <param name="file">The file to validate.</param>
  /// <returns>True if the file is a valid ZIP file, false otherwise.</returns>
  public static bool IsZipFile(FileInfo file)
  {
    byte[] expectedSignature = { 0x50, 0x4B, 0x03, 0x04 };
    byte[] fileSignature = new byte[4];

    try
    {
      using (FileStream fileStream = file.OpenRead())
      {
        fileStream.Read(fileSignature, 0, 4);
      }
    }
    catch (IOException)
    {
      // Handle file read error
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
          return false; // File is too small to contain a ZIP signature
        }

        byte[] fileSignature = new byte[4];
        Array.Copy(fileContent, fileSignature, 4);

        return CheckZipSignature(fileSignature, expectedSignature);
      }
    }
    catch (HttpRequestException)
    {
      return false;
    }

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
