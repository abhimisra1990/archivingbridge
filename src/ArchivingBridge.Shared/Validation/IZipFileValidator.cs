namespace Bosch.Nexeed.ArchivingBridge.Validation;

public interface IZipFileValidator
{
  Task<bool> IsZipFile(FileInfo file);
  Task<bool> IsZipFile(byte[] fileContent);
}
