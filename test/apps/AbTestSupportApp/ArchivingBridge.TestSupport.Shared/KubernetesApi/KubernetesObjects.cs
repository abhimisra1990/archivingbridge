using k8s;
using k8s.Models;
using System.Diagnostics;

namespace ArchivingBridge.TestSupport.Shared.KubernetesApi
{
    public class KubernetesObjects
    {
        private Kubernetes? _kubernetesClient;

        public KubernetesObjects()
        {

        }

        /// <summary>
        /// Connects to kubernetes system.
        /// </summary>
        /// <param name="name">The name of the system within the config file.</param>
        public void ConnectToKubernetesSystem(string name)
        {
            // Load from a specific file:
            //var config = KubernetesClientConfiguration.BuildConfigFromConfigFile(Environment.GetEnvironmentVariable("KUBECONFIG"), name);

            var config = KubernetesClientConfiguration.BuildConfigFromConfigFile(@"C:\Users\OEU1FE\.kube\config", name);
            
            _kubernetesClient = new Kubernetes(config);
        }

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

        public void Test1()
        {
            ConnectToKubernetesSystem("default");

            var namespaces = _kubernetesClient.CoreV1.ListNamespace();
            foreach (var ns in namespaces.Items)
            {
                Console.WriteLine(ns.Metadata.Name);
                var list = _kubernetesClient.CoreV1.ListNamespacedPod(ns.Metadata.Name);
                foreach (var item in list.Items)
                {
                    Console.WriteLine(item.Metadata.Name);
                }
            }

        }

        public void Test2()
        {
            Process p = new Process();
            ProcessStartInfo info = new ProcessStartInfo();
            info.FileName = "cmd.exe";
            info.RedirectStandardInput = true;
            info.UseShellExecute = false;

            p.StartInfo = info;
            p.Start();

            var appDir = Environment.CurrentDirectory;

            using (StreamWriter sw = p.StandardInput)
            {
                if (sw.BaseStream.CanWrite)
                {
                    sw.WriteLine("kubectl config use-context default");
                    sw.WriteLine($"kubectl get pods -n parttrace >{Path.Combine(appDir, "dir1.log")} ");
                }
            }
        }

        private IEnumerable<V1Pod> GetPods(string? systemName, string? nameSpace)
        {
            V1PodList? pods;

            if (!string.IsNullOrWhiteSpace(systemName))
            {
                ConnectToKubernetesSystem(systemName);
            }

            if (_kubernetesClient == null)
            {
                throw new ArgumentNullException(nameof(systemName),
                  $"You need to provide a valid systemName or call {nameof(ConnectToKubernetesSystem)}() method first.");
            }

            if (!string.IsNullOrWhiteSpace(nameSpace))
            {
                pods = _kubernetesClient.CoreV1.ListNamespacedPod(nameSpace);
            }
            else
            {
                pods = _kubernetesClient.CoreV1.ListPodForAllNamespaces();
            }

            return pods?.Items?.Count > 0 ? pods.Items : Enumerable.Empty<V1Pod>();
        }

        private IEnumerable<string> GetPodNamesInternal(string? systemName, string? nameSpace)
        {
            var podNames = new List<string>();
            var pods = GetPods(systemName, nameSpace);

            foreach (var curPod in pods)
            {
                podNames.Add(curPod.Name());
            }

            return podNames;
        }
    }
}