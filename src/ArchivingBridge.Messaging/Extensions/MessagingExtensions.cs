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
using Microsoft.Extensions.Logging;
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

  public static void SetId(this ICorrelationIdAccessor obj, string id, ILogger logger)
  {
    try
    {
      obj.CorrelationId = id;
    }
    catch(Exception ex) 
    {
      logger.LogError($"Something went wrong when setting CorrelationId in MessagingExtension | {ex}");
      throw;
    }
  }



  private static void AddRabbitMqMessaging(this IServiceCollection services, IConfiguration configuration)
  {
    try
    {
      var section = configuration.GetSection("MessageQueue");

      var Hostname = configuration.GetSection("MessageQueue:HostName").Value;
      Console.WriteLine("==== RabbitMQ Hostname ==== " + Hostname);

      var VirtualHost = configuration.GetSection("MessageQueue:VirtualHost").Value;
      Console.WriteLine("==== RabbitMQ VirtualHost ==== " + VirtualHost);

      var UserName = configuration.GetSection("MessageQueue:UserName").Value;
      Console.WriteLine("==== RabbitMQ UserName ==== " + UserName);

      var Password = configuration.GetSection("MessageQueue:Password").Value;

      var Name = configuration.GetSection("MessageQueue:Name").Value;
      Console.WriteLine("==== RabbitMQ Name ==== " + Name);

      services.Configure<RabbitMqSubscriberConfiguration>(section);
      services.Configure<RabbitMqPublisherConfiguration>(section);
      services.Configure<RabbitMqConfiguration>(section);
      services.Configure<MessageTopicConfig>(configuration.GetSection("MessageTopics"));



      services.AddSingleton<IRabbitMqConnector, RabbitMqConnector>();

    services.AddSingleton<IConnector>(provider => provider.GetService<IRabbitMqConnector>()!);

      services.AddSingleton<ICertificateProvider, CertificateProvider>();
      //services.TryAddSingleton(typeof(RabbitMqSubscriber<>));

      services.AddSingleton<ISubscriber<ArchivingExportRequest>, RabbitMqSubscriber<ArchivingExportRequest>>();
      services.AddSingleton<ISubscriber<ImportCompleteNotification>, RabbitMqSubscriber<ImportCompleteNotification>>();

      services.AddSingleton<IPublisher, RabbitMqPublisher>();
    }
    catch (Exception ex)
    {
      Console.WriteLine(" == RabbitMQ == " + ex.ToString());
    }

  }

}
