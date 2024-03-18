// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Reflection;
using Bosch.Foundation.Health;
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
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;

namespace Bosch.Nexeed.ArchivingBridge.Extensions;

public static class ServiceExtensions
{
  public static void SetupSwagger(this WebApplicationBuilder app, IConfiguration configuration)
  {
    var services = app.Services;
    if (app.Environment.IsDevelopment() || app.Configuration.GetValue(GlobalConst.AppSettings.SWAGGER_ENABLED, false))
    {
      var scopes = new Dictionary<string, string>
      {
          { $"aud:{configuration.GetValue<string>("OIDC:ClientId")}", GlobalConst.ApiName }
      };

      services.AddSwaggerGenWithDefaultSecurity(configuration.GetValue<string>(GlobalConst.AuthResources.OPENID_SERVICEURL_CONFIG_NAME),
                                                new OpenApiInfo
                                                {
                                                  Title = GlobalConst.ApiName,
                                                  Version = "v1",
                                                  Description = GlobalConst.ApiName,
                                                }, scopes: scopes);

      services.AddSwaggerGen(options =>
      {
        options?.CustomSchemaIds(t =>
        {
          var id = t.FullName?.ToCharArray();
          var cleanedId = id?.Select(c =>
            c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z' || c >= '0' && c <= '9' || c == '.' || c == '-' || c == '_'
              ? c
              : '_').ToArray();
          var newId = new string(cleanedId);
          return newId;
        });
      });
    }

    #region Versioning
    services.AddApiVersioning(options =>
    {
      options.ApiVersionReader = new UrlSegmentApiVersionReader();
      options.DefaultApiVersion = new ApiVersion(1, 0);
      options.AssumeDefaultVersionWhenUnspecified = false;
      options.ReportApiVersions = true;
      options.UseApiBehavior = true;
    });
    services.AddVersionedApiExplorer(options =>
    {
      options.SubstituteApiVersionInUrl = true;
      options.GroupNameFormat = @"'v'VVV";
    });
    #endregion
  }

  public static WebApplication UseFoundationSwagger(this WebApplication app)
  {
    app.UseSwagger(options =>
    {
      options.PreSerializeFilters.Add((swagger, httpReq) =>
      {
        if (httpReq.Headers.ContainsKey("X-Forwarded-Server"))
        {
          var prefix = httpReq.Headers["X-Forwarded-Prefix"];
          if (string.IsNullOrEmpty(prefix))
          {
            prefix = app.Configuration.GetValue(GlobalConst.Environment.SWAGGER_PREFIX, "");
          }
          var serverUrl = $"https://{httpReq.Headers["X-Forwarded-Server"]}{prefix}";
          swagger.Servers = new List<OpenApiServer> { new OpenApiServer { Url = serverUrl } };
        }
      });
    });

    if (app.Environment.IsDevelopment() || app.Configuration.GetValue(GlobalConst.AppSettings.SWAGGER_ENABLED, false))
    {
      app.UseSwaggerUI(c =>
      {
        c.SwaggerEndpoint("v1/swagger.json", GlobalConst.ApiName + " - v1");
      });
    }

    return app;
  }

  public static void AddMediatRAssemblies(this IServiceCollection services)
  {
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

  //public static WebApplication UseHealthEndpoint(this WebApplication app)
  //{
  //  var attribute = new Foundation.OpenId.Macma.Attributes.AuthorizeResourceAttribute(Privilege.Execute, GlobalConst.AuthResources.RESOURCE_ID_HEALTH, GlobalConst.AuthResources.RESOURCE_TYPE_HEALTH);

  //  //var attribute = new AuthorizeResourceAttribute(AuthorizeResourceAttribute.Access.Execute, GlobalConst.AuthResources.RESOURCE_ID_HEALTH) { ResourceType = GlobalConst.AuthResources.RESOURCE_TYPE_HEALTH };

  //  app.UseFoundationHealthEndpoint(authorizeResourceAttribute: attribute);

  //  return app;
  //}

  /// <summary>
  /// Add Health endpoint
  /// </summary>
  /// <param name="services"></param>
  /// <param name="configuration"></param>
  public static void AddHealthEndpoint(this IServiceCollection services, IConfiguration configuration)
  {
    var oidcHealthEndpoint = configuration.GetSection("OIDC:ServiceUrl").Value;

    //disable the helth services for oidc when in development
    var healthCheckBuilder = services.AddFoundationHealth(configuration);

    healthCheckBuilder.AddGenericServiceHealthCheck(services, "oidcProvider", oidcHealthEndpoint, isRequired: true)
      .AddGenericServiceHealthCheck(services, "MACMA", oidcHealthEndpoint, tags: new List<string> { "/api/v1/process", "/api/v1/configuration" });
  }
}
