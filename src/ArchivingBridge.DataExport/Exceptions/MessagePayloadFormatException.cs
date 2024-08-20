namespace Bosch.Nexeed.ArchivingBridge.DataExport.Exceptions
{
  public class MessagePayloadFormatException : Exception
  {
    public MessagePayloadFormatException(string Description) : base("Wrong message payload format: " + Description) { }
  }
}
