// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Messaging.Shared.Model;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Application;
using Bosch.Nexeed.ArchivingBridge.Model;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;

public interface IMessagePublisher : IInternalService
{
  /// <summary>
  /// Publishes a JSON serialized string of the object via the configured messaging protocol.
  /// </summary>
  /// <param name="message">The message to publish.</param>
  /// <param name="topic"></param>
  /// <param name="headers">Set the headers for the message</param>
  /// <returns><see cref="ProcResult"/>Processing result object</returns>
  Task<ProcResult> PublishAsync<T>(T message, string topic, Dictionary<string, object>? headers = null) where T : Message;
}
