// Copyright (C) 2024 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.
namespace Bosch.Nexeed.ArchivingBridge.DataExport.Exceptions
{
  public class MessagePayloadFormatException : Exception
  {
    public MessagePayloadFormatException(string Description) : base("Wrong message payload format: " + Description) { }
  }
}
