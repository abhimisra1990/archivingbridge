// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace ArchivingBridge.Service.Extensions;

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
}
