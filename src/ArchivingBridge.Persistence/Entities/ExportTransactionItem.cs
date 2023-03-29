using Bosch.Nexeed.ArchivingBridge.Entities;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Entities
{
    public partial class ExportTransactionItem
    {
        public Guid ExportItemId { get; set; }
        
        public DateTimeOffset CreatedDate { get; set; }

        public string? InstanceId { get; set; } = null!;

        public virtual ExportBufferItem ExportItem { get; set; } = null!;

  }
}
