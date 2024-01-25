// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.Extensions.DependencyInjection;

namespace Bosch.Nexeed.ArchivingBridge.WebApi.Extensions;

public static class StartupExtensions
{
  public static IMvcBuilder AddWebApiControllers(this IMvcBuilder builder)
  {
    return builder.AddApplicationPart(typeof(BaseController).Assembly);
  }

  public static IServiceCollection AddFullApiVersioning(this IServiceCollection services)
  {
    services.AddApiVersioning(o =>
                              {
                                o.ApiVersionReader = new UrlSegmentApiVersionReader();
                                o.DefaultApiVersion = new ApiVersion(1, 0);
                                o.AssumeDefaultVersionWhenUnspecified = true;
                                o.ReportApiVersions = true;
                                o.RegisterMiddleware = true;
                                o.UseApiBehavior = true;
                              });

    return services.AddVersionedApiExplorer(o =>
                                     {
                                       o.SubstituteApiVersionInUrl = true;
                                       o.GroupNameFormat = @"'v'VVV";
                                     });
  }

}
