// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.
using System.Runtime.Serialization;

namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

[Serializable]
public class ConnectionException : Exception
{
  public ConnectionException()
  {
  }

  public ConnectionException(string message) : base(message)
  {
  }

  public ConnectionException(string message, Exception innerException) : base(message, innerException)
  {
  }

  protected ConnectionException(SerializationInfo info, StreamingContext context) : base(info, context)
  {
  }
}
