
namespace ArchivingBridge.TestSupport.Shared.KubeCtl.Ver1Objects
{
  internal class DirectoryEntryInfo
  {
    public string Name { get; }

    public string AccessString { get; }

    public string UserId { get; }

    public string Owner { get; }

    public ulong Size { get; }

    public DateTime? CreationTime { get;  }
    
    public DateTime? LastWriteTime { get; }

    public DirectoryEntryInfo(string name, string accessString, string userId, string owner, ulong size, DateTime? creationTime, DateTime? lastWriteTime)
    {
      Name = name;
      AccessString = accessString;
      UserId = userId;
      Owner = owner;
      Size = size;
      CreationTime = creationTime;
      LastWriteTime = lastWriteTime;
    }

  }
}
