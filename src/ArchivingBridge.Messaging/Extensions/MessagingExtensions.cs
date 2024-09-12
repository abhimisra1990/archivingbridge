// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Abstractions;
using Bosch.Foundation.Certificate;
using Bosch.Foundation.Messaging.RabbitMQ;
using Bosch.Foundation.Messaging.RabbitMQ.Abstraction;
using Bosch.Foundation.Messaging.RabbitMQ.Configuration;
using Bosch.Foundation.Messaging.Shared.Abstractions;
using Bosch.Foundation.Messaging.Shared.Serialization;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Messaging;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Bosch.Nexeed.ArchivingBridge.Messaging.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Bosch.Nexeed.ArchivingBridge.Messaging.Extensions;

/// <summary>
/// Extension methods for configuring messaging environment.
/// </summary>
public static class MessagingExtensions
{
  /// <summary>
  /// Adds the messaging environment to the service collection.
  /// </summary>
  /// <param name="services">The service collection.</param>
  /// <param name="configuration">The configuration.</param>
  /// <returns>The updated service collection.</returns>
  public static IServiceCollection AddMessagingEnvironment(this IServiceCollection services, IConfiguration configuration)
  {
    JsonConvert.DefaultSettings = () => new JsonSerializerSettings().AddTypedJsonConverter();

    services.AddSingleton(sp => new JsonLoadSettings
    {
      DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error
    });

    services.AddRabbitMqMessaging(configuration);

    services.AddSingleton<IMessageSubscriber, MessageSubscriber>();
    services.AddSingleton<IMessagePublisher, MessagePublisher>();

    return services;
  }

  /// <summary>
  /// Sets the correlation ID for an object implementing the ICorrelationIdAccessor interface.
  /// </summary>
  /// <param name="obj">The object implementing the ICorrelationIdAccessor interface.</param>
  /// <param name="id">The correlation ID to set.</param>
  public static void SetId(this ICorrelationIdAccessor obj, string id)
  {
    try
    {
      obj.CorrelationId = id;
    }
    catch
    { }
  }

  /// <summary>
  /// Adding required dependency for RabbitMQ messaging.
  /// </summary>
  /// <param name="services"></param>
  /// <param name="configuration"></param>
  private static void AddRabbitMqMessaging(this IServiceCollection services, IConfiguration configuration)
  {
    var section = configuration.GetSection(MessagingConstants.MESSAGING);
    services.Configure<MessagingConfiguration>(section);
    services.AddSingleton<ICertificateProvider, CertificateProvider>();
    services.AddOptions<RabbitMqConfiguration>();
    services.Configure<RabbitMqConfiguration>(section.GetSection(MessagingConstants.CONNECTOR));
    LoggRmqConnctionInfo(section);
    services.Configure<RabbitMqSubscriberConfiguration>(section.GetSection(MessagingConstants.SUBSCRIBER));
    services.Configure<RabbitMqPublisherConfiguration>(section.GetSection(MessagingConstants.PUBLISHER));
    services.Configure<MessageTopicConfig>(section.GetSection(MessagingConstants.MESSAGE_TOPICS));
    services.AddSingleton<IRabbitMqConnector, RabbitMqConnector>();
    services.AddSingleton<IConnector>(provider => provider.GetService<IRabbitMqConnector>());
    services.AddSingleton<IRmqMessageBroker, RmqMessageBroker>();
    services.AddSingleton<IPublisher, RabbitMqPublisher>();
    services.AddSingleton<ISubscriber<ArchivingExportRequest>, RabbitMqSubscriber<ArchivingExportRequest>>();
    services.AddSingleton<ISubscriber<ImportCompleteNotification>, RabbitMqSubscriber<ImportCompleteNotification>>();

  }

  private static void LoggRmqConnctionInfo(IConfigurationSection section)
  {
    var connector = section.GetSection(MessagingConstants.CONNECTOR);
    var Hostname = connector.GetSection("HostName").Value;
    Console.WriteLine("==== RabbitMQ HostName ==== " + Hostname);
    var VirtualHost = connector.GetSection("VirtualHost").Value;
    Console.WriteLine("==== RabbitMQ VirtualHost ==== " + VirtualHost);
    var UserName = connector.GetSection("UserName").Value;
    Console.WriteLine("==== RabbitMQ UserName ==== " + UserName);
    var Password = connector.GetSection("Password").Value;
    Console.WriteLine("==== RabbitMQ Password ==== " + Password);
    var Name = connector.GetSection("Name").Value;
    Console.WriteLine("==== RabbitMQ Name ==== " + Name);
  }
}
