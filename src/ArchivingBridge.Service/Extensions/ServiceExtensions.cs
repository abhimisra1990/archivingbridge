// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Reflection;
using Bosch.Foundation.Health;
using Bosch.Foundation.OpenId.Authorization.Attributes;
using Bosch.Foundation.OpenId.Common;
using Bosch.Foundation.Swagger;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Contracts;
using Bosch.Nexeed.ArchivingBridge.DataExport;
using Bosch.Nexeed.ArchivingBridge.Messaging;
using Bosch.Nexeed.ArchivingBridge.Messaging.Extensions;
using Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Services;
using Elastic.Apm.AspNetCore;
using Elastic.Apm.DiagnosticSource;
using Elastic.Apm.EntityFrameworkCore;
using Elastic.Apm.SqlClient;
using Microsoft.OpenApi.Models;

namespace Bosch.Nexeed.ArchivingBridge.Extensions;

public static class ServiceExtensions
{
  public static void SetupSwagger(this IServiceCollection services, IConfiguration configuration)
  {

    var scopes = new Dictionary<string, string>
    {
      { $"aud:{configuration.GetValue<string>("OIDC:ClientId")}", "ArchivingBridge-API" }
    };
    services.AddSwaggerGenWithDefaultSecurity(configuration.GetValue<string>("OIDC:Configuration:TokenEndpoint"),
                                              new OpenApiInfo
                                              {
                                                Title = "ArchivingBridge",
                                                Version = "v1",
                                                Description = "ArchivingBridge"
                                              }, scopes: scopes);

    services.AddSwaggerGen();
  }

  public static WebApplication UseFoundationSwagger(this WebApplication app)
  {
    if (!app.Environment.IsProduction())
    {
      app.UseSwagger(GlobalConst.ApiName);

      //app.UseSwagger(options =>
      //                 {
      //                   options.PreSerializeFilters.Add((swagger, httpReq) =>
      //                                                   {
      //                                                     if (!httpReq.Headers.ContainsKey(Constants.HttpHeaders.X_FORWARDED_HOST))
      //                                                     {
      //                                                       return;
      //                                                     }
      //                                                     var serverUrl = $"{httpReq.Headers[Constants.HttpHeaders.X_FORWARDED_PROTO]}://{httpReq.Headers[Constants.HttpHeaders.X_FORWARDED_HOST]}{httpReq.Headers[Constants.HttpHeaders.X_FORWARDED_PREFIX]}";
      //                                                     swagger.Servers = new List<OpenApiServer> { new() { Url = serverUrl } };
      //                                                   });
    }

    return app;
  }

  public static void AddMediatRAssemblies(this IServiceCollection services)
  {
    //services.AddMediatR(Assembly.GetExecutingAssembly(), typeof(ExportManager).Assembly, typeof(IExportManager).Assembly, typeof(IExportBufferDbContext).Assembly);

    services.AddMediatR(cfg =>
                          cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly(),
                                                             typeof(ExportManager).Assembly,
                                                             typeof(IExportManager).Assembly,
                                                             typeof(IExportBufferDbContext).Assembly,
                                                             typeof(MessageSubscriber).Assembly)
    );

  }

  public static IServiceCollection AddMessaging(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddMessagingEnvironment(configuration);
    services.AddHostedService<MessagingService>();

    return services;
  }


  public static WebApplication? UseApm(this WebApplication? app, IConfiguration configuration)
  {
    // NOTE: The call to UseAllElasticApm MUST be the first in the pipeline to catch all requests.
    app.UseElasticApm(configuration,
                      new HttpDiagnosticsSubscriber(), /* Enable tracing of outgoing HTTP requests */
                      new SqlClientDiagnosticSubscriber(), /* Enable tracing of Sql Queries*/
                      new EfCoreDiagnosticsSubscriber() /* Enable tracing of database calls through EF Core*/
    );
    return app;
  }

  public static WebApplication UseHealthEndpoint(this WebApplication app)
  {
    var attribute = new Foundation.OpenId.Macma.Attributes.AuthorizeResourceAttribute(Privilege.Execute, GlobalConst.AuthResources.RESOURCE_ID_HEALTH, GlobalConst.AuthResources.RESOURCE_TYPE_HEALTH);

    //var attribute = new AuthorizeResourceAttribute(AuthorizeResourceAttribute.Access.Execute, GlobalConst.AuthResources.RESOURCE_ID_HEALTH) { ResourceType = GlobalConst.AuthResources.RESOURCE_TYPE_HEALTH };

    app.UseFoundationHealthEndpoint(authorizeResourceAttribute: attribute);

    return app;
  }
}
