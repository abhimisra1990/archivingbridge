using Bosch.Foundation.Diagnostics;
using Bosch.Foundation.Messaging.Shared.Abstractions;
using Bosch.Foundation.OpenId.Macma;
using Bosch.Foundation.Tenant;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.DataExport.Extensions;
using Bosch.Nexeed.ArchivingBridge.Extensions;
using Bosch.Nexeed.ArchivingBridge.Mapping;
using Bosch.Nexeed.ArchivingBridge.Persistence;
using Bosch.Nexeed.ArchivingBridge.Persistence.Extensions;
using Bosch.Nexeed.ArchivingBridge.Service.Extensions;
using Bosch.Nexeed.ArchivingBridge.WebApi;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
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

builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddMediatRAssemblies();
builder.Services.AddArchivingSystemAdapters();
builder.Services.AddSingleton(new Mock<IPublisher>().Object);
builder.Services.AddSingleton(new Mock<IConnector>().Object);
builder.Services.AddTransient<IConfigDataRepo, ConfigDataRepo>();
builder.Services.AddDataExportHandling(builder.Configuration);


builder.Services.AddDatasources(builder.Configuration);

builder.Services.AddControllers(options =>
{
  options.RespectBrowserAcceptHeader = true;
  options.ReturnHttpNotAcceptable = true;
});
builder.Services.AddCorrelationIdAccessor(builder.Configuration);
builder.Services.AddHttpContextAccessor();

builder.Services.AddTenantManagement();

builder.Services.AddMacmaAclAuth(builder.Configuration);

var app = builder.Build();
app.UseTenantMiddleware();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers().AllowAnonymous();

app.Run();

public partial class StartUp { }
  

