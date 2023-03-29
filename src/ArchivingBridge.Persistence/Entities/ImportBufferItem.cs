using Bosch.Nexeed.ArchivingBridge.Entities;

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Entities
{
  public partial class ImportBufferItem
  {
    public Guid Identifier { get; set; }
    public Guid OrderId { get; set; }
    public string RecordId { get; set; } = null!;
    public byte[]? ContentData { get; set; }
    public string? ContentHash { get; set; }
    public short ImportState { get; set; }
    public DateTimeOffset? ImportDate { get; set; }
    public DateTimeOffset LastChanged { get; set; }
    public string? LastMessage { get; set; }

    public virtual ImportOrder Order { get; set; } = null!;
  }
}
