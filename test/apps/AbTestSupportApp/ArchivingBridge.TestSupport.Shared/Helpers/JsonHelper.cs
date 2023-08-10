using System.Text;
using System.Text.Json;

namespace ArchivingBridge.TestSupport.Shared.Helpers
{
  internal static class JsonHelper
  {
    internal static T? GetJsonObjectInstanceByJsonObjectLines<T>(string[] jsonObjectLines)
    {
      var jsonOutputStarted = false;
      var podJsonSb = new StringBuilder();

      for (var idx = 0; idx < jsonObjectLines.Length; idx++)
      {
        var curLine = jsonObjectLines[idx];

        if (!jsonOutputStarted && curLine.StartsWith('{'))
        {
          jsonOutputStarted = true;
        }

        // Omit preceding and trailing lines with command and outputs that does not belong to the JSON output object lines.
        if (jsonOutputStarted)
        {
          podJsonSb.AppendLine(curLine);
        }

        if (jsonOutputStarted && curLine.StartsWith('}'))
        {
          jsonOutputStarted = false;
        }
      }

      var tmpStr = podJsonSb.ToString();

      return JsonSerializer.Deserialize<T>(podJsonSb.ToString());
    }
  }
}
