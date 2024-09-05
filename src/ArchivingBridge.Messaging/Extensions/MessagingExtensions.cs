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

public static class MessagingExtensions
{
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

  public static void SetId(this ICorrelationIdAccessor obj, string id)
  {
    try
    {
      obj.CorrelationId = id;
    }
    catch
    { }
  }

  private static void AddRabbitMqMessaging(this IServiceCollection services, IConfiguration configuration)
  {
    var section = configuration.GetSection("Messaging");
    services.AddSingleton<ICertificateProvider, CertificateProvider>();
    services.AddOptions<RabbitMqConfiguration>();
    services.Configure<RabbitMqConfiguration>(section.GetSection("Connector"));
    services.Configure<RabbitMqSubscriberConfiguration>(section.GetSection("Subscriber"));
    services.Configure<RabbitMqPublisherConfiguration>(section.GetSection("Publisher"));
    services.Configure<MessageTopicConfig>(section.GetSection("MessageTopics"));

    services.AddSingleton<IPublisher, RabbitMqPublisher>();
    services.AddSingleton<ISubscriber<ArchivingExportRequest>, RabbitMqSubscriber<ArchivingExportRequest>>();

    services.AddSingleton<IRabbitMqConnector, RabbitMqConnector>();

    services.AddSingleton<IConnector>(provider => provider.GetService<IRabbitMqConnector>());

    services.AddSingleton<ISubscriber<ArchivingExportRequest>, RabbitMqSubscriber<ArchivingExportRequest>>();
    services.AddSingleton<ISubscriber<ImportCompleteNotification>, RabbitMqSubscriber<ImportCompleteNotification>>();

    services.AddSingleton<IPublisher, RabbitMqPublisher>();

  }

}
