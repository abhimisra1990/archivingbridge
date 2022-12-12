// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Reflection;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.DataExport;
using Bosch.Nexeed.ArchivingBridge.Messaging.Extensions;
using Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Services;
using MediatR;

namespace Bosch.Nexeed.ArchivingBridge.Extensions;

public static class ServiceExtensions
{
  public static void SetupSwagger(this WebApplication app)
  {
    if (!app.Environment.IsProduction())
    {
      //app.UseSwagger(options =>
      //               {
      //                 options.PreSerializeFilters.Add((swagger, httpReq) =>
      //                                                 {
      //                                                   if (!httpReq.Headers.ContainsKey(Constants.HttpHeaders.X_FORWARDED_HOST))
      //                                                   {
      //                                                     return;
      //                                                   }
      //                                                   var serverUrl = $"{httpReq.Headers[Constants.HttpHeaders.X_FORWARDED_PROTO]}://{httpReq.Headers[Constants.HttpHeaders.X_FORWARDED_HOST]}{httpReq.Headers[Constants.HttpHeaders.X_FORWARDED_PREFIX]}";
      //                                                   swagger.Servers = new List<OpenApiServer> { new() { Url = serverUrl } };
      //                                                 });
      //               });

      app.UseSwagger();

      app.UseSwaggerUI();
    }
  }

  public static void AddMediatRAssemblies(this IServiceCollection services)
  {
    services.AddMediatR(Assembly.GetExecutingAssembly(), typeof(ExportManager).Assembly, typeof(IExportManager).Assembly, typeof(IExportBufferDbContext).Assembly);
  }

  public static IServiceCollection AddMessaging(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddMessagingEnvironment(configuration);
    services.AddHostedService<MessagingService>();

    return services;
  }

}
