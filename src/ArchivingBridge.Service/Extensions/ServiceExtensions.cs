// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Collections.Immutable;
using System.Reflection;
using Bosch.Foundation.Health;
using Bosch.Foundation.OpenId.Common;
using Bosch.Foundation.Swagger;
using Bosch.Foundation.Tenant;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Contracts;
using Bosch.Nexeed.ArchivingBridge.DataExport;
using Bosch.Nexeed.ArchivingBridge.Messaging;
using Bosch.Nexeed.ArchivingBridge.Messaging.Extensions;
using Bosch.Nexeed.ArchivingBridge.Persistence.Abstraction;
using Bosch.Nexeed.ArchivingBridge.Services;
using Elastic.Apm.NetCoreAll;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.AspNetCore.StaticFiles;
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

      //services.AddSwaggerGenWithDefaultSecurity(configuration.GetValue<string>(GlobalConst.AuthResources.OPENID_SERVICEURL_CONFIG_NAME),
      //                                          new OpenApiInfo
      //                                          {
      //                                            Title = GlobalConst.ApiName,
      //                                            Version = "v1",
      //                                            Description = GlobalConst.ApiName,
      //                                          }, scopes: scopes);

      // Add a custom SwaggerDoc configuration for the "v1" version

      services.AddSwaggerGen(c =>
      {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
          Title = GlobalConst.ApiName,
          Version = "v1",
          Description = "This API provides information about items in the inventory."
        });
      });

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
        options.DocumentFilter<PublicApiFilter>();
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
      options.RouteTemplate = $"swagger/{{documentName}}/archivingbridge-openapi.json";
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
        c.SwaggerEndpoint("v1/archivingbridge-openapi.json", GlobalConst.ApiName + " - v1");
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
    app.UseAllElasticApm(configuration);
    return app;
  }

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

    healthCheckBuilder.AddGenericServiceHealthCheck(services, "oidcProvider", oidcHealthEndpoint!, isRequired: true)
      .AddGenericServiceHealthCheck(services, "MACMA", oidcHealthEndpoint!, tags: new List<string> { });
  }

  public static readonly ImmutableDictionary<string, string> StaticFileExtensionsWhiteList = new Dictionary<string, string>
    {
      { ".css", "text/css" },
      { ".html", "text/html" },
      { ".gif", "image/gif" },
      { ".js", "application/javascript" },
      { ".json", "application/json" },
      { ".pdf", "application/pdf" },
      { ".ttf", "application/x-font-ttf" },
      { ".woff", "application/font-woff" }, // https://www.w3.org/TR/WOFF/#appendix-b
      { ".woff2", "font/woff2" } // https://www.w3.org/TR/WOFF2/#IMT
    }.ToImmutableDictionary();

  /// <summary>
  /// Serves the Static Files with the provided whitelist of extensions, all other extensions will be denied
  /// </summary>
  public static IApplicationBuilder UseStaticFilesWithFileExtensionWhiteList(this IApplicationBuilder builder)
  {
    var fileExtensionProvider = new FileExtensionContentTypeProvider(StaticFileExtensionsWhiteList);
    var options = new StaticFileOptions { ContentTypeProvider = fileExtensionProvider };
    return builder.UseStaticFiles(options);
  }
  /// <summary>
  /// Used in all services to ensure a common default configuration
  /// Put in here only things which are used by ALL services.
  /// </summary>
  /// <param name="configManager"></param>
  public static void AddCommonConfiguration(this ConfigurationManager configManager)
  {
    configManager.AddJsonFile("appsettings.json", false, false);
    // Add global environment variable prefix
    configManager.AddEnvironmentVariables(Constants.EnvConfigurationPrefixes.NexeedConfiguratorGlobal);
  }
  private static OpenIDConfig GetOpenIDConfig(this WebApplicationBuilder builderGetOpenIdConfig)
  {
    return builderGetOpenIdConfig.Configuration.GetSection(GlobalConst.ConfigSections.OIDC).Get<OpenIDConfig>();
  }
  /// <summary>
  /// Adds swagger UI and public API documentation 
  /// </summary>
  /// <param name="builder"></param>
  /// <returns></returns>
  public static WebApplicationBuilder AddSwagger(this WebApplicationBuilder builder)
  {
    var openIdConfiguration = GetOpenIDConfig(builder);
    var tenantConfig = builder.Configuration.GetSection(DefaultTenantConfig.CONFIG_KEY)
      .Get<DefaultTenantConfig>();

    builder.Services.AddSwaggerGenWithOpenIdConnect($"{openIdConfiguration.ServiceUrl}/access-management/v1/tenants/{tenantConfig.Tenant0}");

    builder.Services.ConfigureSwaggerGen(options =>
    {
      options.CustomOperationIds(e => $"{e.ActionDescriptor.RouteValues["controller"]}_{e.ActionDescriptor.RouteValues["action"]}");
      // set properties with custom SwaggerRequiredAttribute as required and not nullable
      options.SchemaFilter<SwaggerRequiredSchemaFilter>();
    });

    if (!builder.Environment.IsDevelopment())
    {
      builder.Services.ConfigureSwaggerGen(options =>
      {
        // filter out non public api doc elements
        options.SchemaFilter<PublicApiFilter>();
        options.DocumentFilter<PublicApiFilter>();
      });
    }

    return builder;
  }
}
