using System.Diagnostics;

namespace ArchivingBridge.TestSupport.Shared.Helpers
{
  internal static class CommandLineHelper
  {

    internal static Process ExecuteCommand(IEnumerable<string> commandLines, int timeoutMilliseconds, out string[] outputLines, out string[] errorLines, bool silentMode = true)
    {
      var process = new Process();

      var outputLineList = new List<string>();
      var errorLineList = new List<string>();

      var psInfo = new ProcessStartInfo
      {
        FileName = "cmd.exe",
        //Arguments = "/C",
        RedirectStandardInput = true,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        UseShellExecute = false,
        //CreateNoWindow = true,
        WindowStyle = silentMode ? ProcessWindowStyle.Hidden : ProcessWindowStyle.Normal
      };

      process.StartInfo = psInfo;
      process.OutputDataReceived += (sender, e) => { if (e.Data != null) outputLineList.Add(e.Data); };
      process.ErrorDataReceived += (sender, e) => { if(e.Data != null) errorLineList.Add(e.Data); };

      process.Start();

      process.BeginOutputReadLine();
      process.BeginErrorReadLine();

      using (var streamWriter = process.StandardInput)
      {
        if (streamWriter.BaseStream.CanWrite)
        {
          foreach (var curCommandLine in commandLines)
          {
            streamWriter.WriteLine(curCommandLine);
          }
        }
      }

      process.WaitForExit(timeoutMilliseconds);

      outputLines = outputLineList.ToArray();
      errorLines = errorLineList.ToArray();

      return process;
    }
  }
}
