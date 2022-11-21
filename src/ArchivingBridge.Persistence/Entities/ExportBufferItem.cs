namespace Bosch.Nexeed.ArchivingBridge.Persistence.Entities
{
  public partial class ExportBufferItem
  {
    public Guid Identifier { get; set; }
    public Guid ConfigKey { get; set; }
    public string ContentId { get; set; } = null!;
    public byte[]? ContentData { get; set; }
    public string? ContentMetaInfo { get; set; }

    public string ContentType { get; set; }

    public string? ContentHash { get; set; }
    public short ArchivingState { get; set; }
    public DateTimeOffset? ArchivingDate { get; set; }
    public DateTimeOffset LastChanged { get; set; }
    public short? RetryCount { get; set; }
    public string? LastMessage { get; set; }

    public virtual ExportTransactionItem? ExportTrxItem { get; set; }
  }
}
