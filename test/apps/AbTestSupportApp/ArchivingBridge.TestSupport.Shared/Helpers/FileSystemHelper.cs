
using ArchivingBridge.TestSupport.Shared.KubeCtl.Ver1Objects;
using IdentityModel.OidcClient;
using System.Globalization;

namespace ArchivingBridge.TestSupport.Shared.Helpers
{
  internal static class FileSystemHelper
  {
    internal static List<DirectoryEntryInfo> GetDirectoryEntriesByDirOutputLines(string[] dirOutputLines)
    {
      var directoryEntryInfoList = new List<DirectoryEntryInfo>();

      var dirOutputStarted = false;

      for (var idx = 0; idx < dirOutputLines.Length; idx++)
      {
        var curLine = dirOutputLines[idx];

        // Omit preceding and trailing lines with command and outputs that does not belong to the JSON output object lines.
        if (dirOutputStarted && !string.IsNullOrWhiteSpace(curLine))
        {
          var fileInfo = GetFileInfoByDirOutputLine(curLine);
          directoryEntryInfoList.Add(fileInfo);
        }

        if (!dirOutputStarted && curLine.StartsWith("total"))
        {
          dirOutputStarted = true;
        }

        if (dirOutputStarted && string.IsNullOrWhiteSpace(curLine))
        {
          dirOutputStarted = false;
        }
      }

      return directoryEntryInfoList;
    }

    private static DirectoryEntryInfo GetFileInfoByDirOutputLine(string dirOutputLine)
    {
      var lineSegments = new List<string>(dirOutputLine.Split(' '));
      var segmentsUsed = new List<string>();

      foreach (var curLineSegment in lineSegments)
      {
        // Skip empty line segments.
        if (!string.IsNullOrWhiteSpace(curLineSegment))
        {
          segmentsUsed.Add(curLineSegment);
        }
      }

      if (!ulong.TryParse(segmentsUsed[4], out ulong size))
      {
        size = 0;
      }

      if (segmentsUsed[6].Length == 1)
      {
        segmentsUsed[6] = $"0{segmentsUsed[6]}";
      }

      if (!DateTime.TryParseExact($"{segmentsUsed[5]}-{segmentsUsed[6]} {segmentsUsed[7]}:00", "MMM-dd HH:mm:ss", new CultureInfo(1033), DateTimeStyles.AssumeUniversal, out DateTime lastWriteTime))
      {
        lastWriteTime = DateTime.MinValue;
      }

      var directoryEntryInfo = new DirectoryEntryInfo(name: segmentsUsed[8], accessString: segmentsUsed[0],
        userId: segmentsUsed[2], owner: segmentsUsed[3], size: size, creationTime: null,
        lastWriteTime: (lastWriteTime != DateTime.MinValue) ? lastWriteTime : null);

      return directoryEntryInfo;
    }
  }
}
