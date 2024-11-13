using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.Repository
{
  [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class | AttributeTargets.Enum)]
  public class PublicApiAttribute: Attribute
  {
  }
}
