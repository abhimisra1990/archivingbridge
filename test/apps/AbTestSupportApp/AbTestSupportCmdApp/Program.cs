using ArchivingBridge.TestSupport.Shared.KubeCtl;

namespace AbTestSupportCmdApp;

static class AbTestSupportCmdApp
{
  static void Main(string[] args)
  {
    if (args.Length >= 2)
    {
      ListDirEntriesForPod(args[0], args[1], (args.Length >= 3) ? args[2] : null, (args.Length >= 4) ? args[3] : null);
    }
    else
    {
      ShowUsage();
    }
  }

  static void ShowUsage()
  {
    Console.WriteLine("Usage:\n");
    Console.WriteLine($"{typeof(AbTestSupportCmdApp).Assembly.GetName().Name} [system name, e.g. default] [directory path, e.g. /tmp/BundlesCache] [(optional) local copy path, e.g. ./ZipFiles] [(optional) local csv file name, e.g. DirEntries1.CSV]\n\n");
  }

  static void ListPods()
  {
    var kubernetesObjects = new KubernetesObjects();

    var podNames = kubernetesObjects.GetPodNames("default", "parttrace");

    foreach (var podName in podNames)
    {
      Console.WriteLine(podName);
    }
  }

  static void ListDirEntriesForPod(string systemName, string dirPath, string? localPath = null, string? csvFileName = null)
  {
    var kubernetesObjects = new KubernetesObjects();

    if (string.IsNullOrWhiteSpace(csvFileName))
    {
      var dirEntries =
        kubernetesObjects.GetDirEntriesForPod(systemName, "parttrace", "archivingbridge-service-deployment", dirPath);

      foreach (var dirEntry in dirEntries)
      {
        Console.WriteLine(dirEntry);
      }
    }
    else
    {
      kubernetesObjects.ExportDirEntriesForPodIntoCsvFile(systemName, "parttrace", "archivingbridge-service-deployment", dirPath, csvFileName, localPath);
    }

    Console.WriteLine("Done.");
  }
}