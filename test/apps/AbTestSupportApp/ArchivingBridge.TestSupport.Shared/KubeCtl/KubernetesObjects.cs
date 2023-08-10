using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;

using ArchivingBridge.TestSupport.Shared.Helpers;
using ArchivingBridge.TestSupport.Shared.KubeCtl.JsonObjects;
using ArchivingBridge.TestSupport.Shared.KubeCtl.Ver1Objects;
using k8s.Models;

namespace ArchivingBridge.TestSupport.Shared.KubeCtl
{
  public class KubernetesObjects
  {
    private int TimeOutMilliseconds = 45000;

    /// <summary>
    /// Gets the pod names.
    /// </summary>
    /// <param name="systemName">Name of the system.</param>
    /// <param name="nameSpace">The name space.</param>
    /// <returns>a list of pod names</returns>
    public IEnumerable<string> GetPodNames(string? systemName = null, string? nameSpace = null)
    {
      return GetPodNamesInternal(systemName, nameSpace);
    }

    /// <summary>
    /// Gets the dir entries for pod.
    /// </summary>
    /// <param name="systemName">Name of the system.</param>
    /// <param name="nameSpace">The name space.</param>
    /// <param name="podName">Name of the pod.</param>
    /// <param name="dirPath">The directory path.</param>
    /// <param name="usePodNamePrefixOnly">if set to <c>true</c> use the pod name prefix only.</param>
    /// <returns></returns>
    public IEnumerable<string> GetDirEntriesForPod(string? systemName, string nameSpace, string podName, string dirPath,
      bool usePodNamePrefixOnly = true)
    {
      var dirList = new List<string>();
      var pods = GetPods(systemName, nameSpace);

      string? podInstanceName = null;

      foreach (var pod in pods)
      {
        if ((usePodNamePrefixOnly && pod.Name.StartsWith(podName)) || (!usePodNamePrefixOnly && pod.Name.Equals(podName)))
        {
          podInstanceName = pod.Name;
          break;
        }
      }

      if (!string.IsNullOrWhiteSpace(podInstanceName))
      {
        var directoryEntryInfoList = GetDirectoryEntries(systemName, nameSpace, podInstanceName, dirPath);
        
        foreach (var curFileInfo in directoryEntryInfoList)
        {
          dirList.Add($"{curFileInfo.Name}, {curFileInfo.LastWriteTime}, {curFileInfo.Size}");
        }
      }

      return dirList;
    }

    public void ExportDirEntriesForPodIntoCsvFile(string? systemName, string nameSpace, string podName, string dirPath, string localCsvFile, string? localCopyPath = null,
      bool usePodNamePrefixOnly = true)
    {
      var dirList = new List<string>();
      var pods = GetPods(systemName, nameSpace);

      string? podInstanceName = null;

      foreach (var pod in pods)
      {
        if ((usePodNamePrefixOnly && pod.Name.StartsWith(podName)) || (!usePodNamePrefixOnly && pod.Name.Equals(podName)))
        {
          podInstanceName = pod.Name;
          break;
        }
      }

      if (!string.IsNullOrWhiteSpace(podInstanceName))
      {
        var directoryEntryInfoList = new List<DirectoryEntryInfo>();

        if (string.IsNullOrWhiteSpace(localCopyPath))
        {
          directoryEntryInfoList = GetDirectoryEntries(systemName, nameSpace, podInstanceName, dirPath);
        }
        else
        {
          directoryEntryInfoList = GetDirectoryEntriesAndCopyToLocalDir(systemName, nameSpace, podInstanceName, dirPath, localCopyPath);
        }

        StreamWriter? csvFileStream = null;

        try
        {
          csvFileStream = File.CreateText(localCsvFile);

          foreach (var curFileInfo in directoryEntryInfoList)
          {
            csvFileStream.WriteLine($"{curFileInfo.Name};{curFileInfo.LastWriteTime};{curFileInfo.Size}");
          }

          Console.WriteLine($"Successfully created CSV file \"{localCsvFile}\".");
        }
        catch (Exception exc)
        {
          Console.WriteLine($"Error writing csv file \"{localCsvFile}\": {exc.Message}.");
        }
        finally
        {
          csvFileStream?.Flush();
          csvFileStream?.Close();
        }
      }
    }

    private IEnumerable<Pod> GetPods(string? systemName, string? nameSpace)
    {
      if (string.IsNullOrWhiteSpace(systemName))
      {
        throw new ArgumentNullException(nameof(systemName), $"You need to provide a valid system name.");
      }

      if (string.IsNullOrWhiteSpace(nameSpace))
      {
        throw new ArgumentNullException(nameof(nameSpace), $"You need to provide a valid name space.");
      }

      return GetPodsInternal(systemName, nameSpace);
    }

    private IEnumerable<string> GetPodNamesInternal(string? systemName, string? nameSpace)
    {
      var podNames = new List<string>();
      var pods = GetPods(systemName, nameSpace);

      foreach (var curPod in pods)
      {
        podNames.Add(curPod.Name);
      }

      return podNames;
    }


    private List<Pod> GetPodsInternal(string? systemName, string? nameSpace)
    {
      var pods = new List<Pod>();

      var cmdLines = new List<string>
      {
        $"kubectl config use-context {systemName}",
        $"kubectl get pods --sort-by=.metadata.name -n {nameSpace} -o json"
        //$"kubectl get pods --sort-by=.metadata.name -n {nameSpace} -o custom-columns=NAME:.metadata.name"
        //kubectl get pods -n parttrace -o=jsonpath="{.items[*]['metadata.name']}"
        //kubectl get pods -n parttrace -o=jsonpath="{.items[*]['metadata.name', 'status.phase']}"
        //string.IsNullOrWhiteSpace(nameSpace) ? $"kubectl get pods –sort-by=NAME –all-namespaces >{Path.Combine(appDir, "dir1.log")} " : $"kubectl get pods –sort-by=NAME -n {nameSpace} >{Path.Combine(appDir, "dir1.log")} "
      };

      var process = CommandLineHelper.ExecuteCommand(cmdLines, TimeOutMilliseconds, out string[] output,
        out string[] errors, false);

      if (process.ExitCode != 0)
      {
        Console.WriteLine($"An error occurred for getting pods - process exit code is {process.ExitCode}.");
      }
      else
      {
        var podJson = JsonHelper.GetJsonObjectInstanceByJsonObjectLines<PodJson>(output);

        if (podJson == null) return pods;

        pods.AddRange(podJson.items.Select(curItem => new Pod(curItem.metadata._namespace, curItem.metadata.name, curItem.status.phase,
          (curItem.status.containerStatuses?.Length > 0) ? curItem.status.containerStatuses[0].restartCount : null,
          curItem.status.startTime)));
      }

      return pods;
    }

    private List<DirectoryEntryInfo> GetDirectoryEntries(string? systemName, string? nameSpace, string podInstanceName, string path)
    {
      var directoryEntryInfoList =  new List<DirectoryEntryInfo>();

      var cmdLines = new List<string>
      {
        $"kubectl config use-context {systemName}",
        $"kubectl exec -it {podInstanceName} --namespace {nameSpace} -- ls -l {path}"
      };

      var process = CommandLineHelper.ExecuteCommand(cmdLines, TimeOutMilliseconds, out string[] output, out string[] errors, false);

      if (process.ExitCode != 0)
      {
        Console.WriteLine($"An error occurred for executing ls on {podInstanceName} - process exit code is {process.ExitCode}.");
      }
      else
      {
        directoryEntryInfoList = FileSystemHelper.GetDirectoryEntriesByDirOutputLines(output);
      }

      return directoryEntryInfoList;
    }

    private List<DirectoryEntryInfo> GetDirectoryEntriesAndCopyToLocalDir(string? systemName, string? nameSpace, string podInstanceName, string path, string localCopyPath)
    {
      var directoryEntryInfoList = new List<DirectoryEntryInfo>();

      var cmdLines = new List<string>
      {
        $"kubectl config use-context {systemName}",
        $"kubectl exec -it {podInstanceName} --namespace {nameSpace} -- ls -l {path}"
      };

      var process = CommandLineHelper.ExecuteCommand(cmdLines, TimeOutMilliseconds, out string[] output, out string[] errors, false);

      if (process.ExitCode != 0)
      {
        Console.WriteLine($"An error occurred for executing ls on {podInstanceName} - process exit code is {process.ExitCode}.");
      }
      else
      {
        directoryEntryInfoList = FileSystemHelper.GetDirectoryEntriesByDirOutputLines(output);

        foreach (var curDirectoryEntryInfo in directoryEntryInfoList)
        {
          CopyRemoteFileToLocalDirectory(systemName, nameSpace, podInstanceName, path, curDirectoryEntryInfo, localCopyPath);
        }
      }

      return directoryEntryInfoList;
    }

    private void CopyRemoteFileToLocalDirectory(string? systemName, string? nameSpace, string podInstanceName, string remotePath, DirectoryEntryInfo remoteDirectoryEntryInfo,
      string localPath)
    {
      //var localFPath = Path.GetRelativePath(localPath.Remove(0, 2), remoteDirectoryEntryInfo.Name);
      var localFPath = $"{localPath.Remove(0, 2)}\\{remoteDirectoryEntryInfo.Name}";
      var remoteFPath = $"{remotePath.TrimEnd('/')}/{remoteDirectoryEntryInfo.Name}";

      var cmdLines = new List<string>
      {
        $"kubectl config use-context {systemName}",
        $"kubectl cp {podInstanceName}:{remoteFPath} {localPath}/{remoteDirectoryEntryInfo.Name} --namespace {nameSpace}",
      };

      var process = CommandLineHelper.ExecuteCommand(cmdLines, TimeOutMilliseconds, out string[] output, out string[] errors, false);

      if (process.ExitCode != 0)
      {
        Console.WriteLine($"An error occurred for copying file {remoteFPath} - process exit code is {process.ExitCode}.");
      }
      else
      {
        Console.WriteLine($"Successfully copied file \"{remoteFPath}\" to \"{localFPath}\".");

        if (remoteDirectoryEntryInfo.LastWriteTime.HasValue)
        {
          File.SetLastWriteTime(localFPath, remoteDirectoryEntryInfo.LastWriteTime!.Value);
        }
      }
    }
  }
}
