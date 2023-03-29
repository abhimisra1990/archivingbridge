using Bosch.Nexeed.ArchivingBridge.Persistence.Entities;

namespace Bosch.Nexeed.ArchivingBridge.Entities
{
  public partial class ImportOrder
  {
    public ImportOrder()
    {
      ImportBuffers = new HashSet<ImportBufferItem>();
    }

    public Guid Identifier { get; set; }

    public Guid ConfigKey { get; set; }

    public DateTimeOffset OrderDate { get; set; }
    public short OrderState { get; set; }
    public DateTimeOffset LastChanged { get; set; }

    public ICollection<ImportBufferItem> ImportBuffers { get; set; }
  }
}
