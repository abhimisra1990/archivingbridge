using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArchivingBridge.TestSupport.Shared.KubeCtl.Ver1Objects
{
  public class Pod
  {
    public string Namespace { get;  }

    public string Name { get; }

    public string Ready { get; }

    public int? Restarts { get; }

    public DateTime? StartTime { get; }

    internal Pod(string podNamespace, string name, string ready, int? restarts, DateTime? startTime)
    {
      Namespace = podNamespace;
      Name = name;
      Ready = ready;
      Restarts = restarts;
      StartTime = startTime;
    }

  }
}
