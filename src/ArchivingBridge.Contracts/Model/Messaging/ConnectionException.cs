// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.
using System.Runtime.Serialization;

namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

[Serializable]
public class ConnectionException : Exception
{
  public ConnectionException()
  {
  }
  /// <summary>
  /// ConnectionException
  /// </summary>
  /// <param name="message"></param>
  public ConnectionException(string message) : base(message)
  {
  }
  /// <summary>
  /// ConnectionException
  /// </summary>
  /// <param name="message"></param>
  /// <param name="innerException"></param>
  public ConnectionException(string message, Exception innerException) : base(message, innerException)
  {
  }
  /// <summary>
  /// ConnectionException
  /// </summary>
  /// <param name="info"></param>
  /// <param name="context"></param>
  protected ConnectionException(SerializationInfo info, StreamingContext context) : base(info, context)
  {
  }
}
