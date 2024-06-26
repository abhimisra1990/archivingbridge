using Bosch.Foundation.Diagnostics;
using Bosch.Foundation.Messaging.Shared.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Persistence.Extensions;
using Bosch.Nexeed.ArchivingBridge.WebApi;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;


var builder = WebApplication.CreateBuilder();
builder.Configuration
  .SetBasePath(Directory.GetCurrentDirectory())
  .AddJsonFile("appTestApiSettings.json", false, false)
  .AddEnvironmentVariables();
builder.Services.AddControllers().AddApplicationPart(typeof(ConfigurationController).Assembly);
builder.Services.AddApiVersioning(o =>
{
  o.ApiVersionReader = new UrlSegmentApiVersionReader();
  o.DefaultApiVersion = new ApiVersion(1, 0);
  o.AssumeDefaultVersionWhenUnspecified = true;
  o.ReportApiVersions = true;
  o.RegisterMiddleware = true;
  o.UseApiBehavior = true;
});

builder.Services.AddVersionedApiExplorer(o =>
{
  o.SubstituteApiVersionInUrl = true;
  o.GroupNameFormat = @"'v'VVV";
});
builder.Services.AddSingleton(new Mock<IPublisher>().Object);
builder.Services.AddSingleton(new Mock<IConnector>().Object);

builder.Services.AddDatasources(builder.Configuration);

builder.Services.AddControllers(options =>
{
  options.RespectBrowserAcceptHeader = true;
  options.ReturnHttpNotAcceptable = true;
});
builder.Services.AddCorrelationIdAccessor(builder.Configuration);
builder.Services.AddHttpContextAccessor();

var app = builder.Build();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers().AllowAnonymous();

app.Run();

public partial class StartUp { }
  

