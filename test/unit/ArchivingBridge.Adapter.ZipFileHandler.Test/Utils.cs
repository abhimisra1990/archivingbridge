using System.Diagnostics;
using System.IO.Compression;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.ZipFileHandler.Test
{
  internal class Utils
  {
    public static void UnZip(string zipFile, string extractPath)
    {
      ZipFile.ExtractToDirectory(zipFile, extractPath);
    }

    public static void PrepareTestPathStructure(string testPathRoot, string testFilesArchive)
    {
      if (!Directory.Exists(testPathRoot))
      {
        Directory.CreateDirectory(testPathRoot);
        Utils.UnZip(testFilesArchive, testPathRoot);
      }
    }

    /// <summary>Executes the command.</summary>
    /// <param name="cmdFullPath">The command full path.</param>
    public static void ExecCmd(string cmdFullPath)
    {
      var process = Process.Start(new ProcessStartInfo(cmdFullPath)
      {
        WorkingDirectory = Path.GetDirectoryName(cmdFullPath) ?? Environment.CurrentDirectory
      });

      process?.WaitForExit(15000);
    }
  }
}
