using System.Diagnostics.CodeAnalysis;
using Bosch.Foundation.Abstractions.Defaults;
using Bosch.Foundation.Diagnostics;
using Bosch.Foundation.ErrorHandling;
using Bosch.Foundation.Health;
using Bosch.Foundation.Logging.Extensions;
using Bosch.Foundation.Logging.Json;
using Bosch.Foundation.Messaging.Shared.Health.Extensions;
using Bosch.Foundation.OpenId.Authorization.Extensions;
using Bosch.Foundation.OpenId.Authorization.Macma.Extensions;
using Bosch.Foundation.OpenId.Extensions;
using Bosch.Foundation.Security.Api;
using Bosch.Foundation.ServiceClient;
using Bosch.Foundation.Tenant;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts;
using Bosch.Nexeed.ArchivingBridge.DataExport.Extensions;
using Bosch.Nexeed.ArchivingBridge.Extensions;
using Bosch.Nexeed.ArchivingBridge.Mapping;
using Bosch.Nexeed.ArchivingBridge.Persistence;
using Bosch.Nexeed.ArchivingBridge.Persistence.Extensions;
using Bosch.Nexeed.ArchivingBridge.Service.Extensions;
using Bosch.Nexeed.ArchivingBridge.Services;
using Bosch.Nexeed.ArchivingBridge.WebApi.Extensions;


var builder = WebApplication.CreateBuilder(args);

// Set logging to IAS logging (unless in development)
builder.Logging.AddConfiguration(builder.Configuration.GetSection("Logging"));

if (builder.Environment.IsDevelopment())
{
  builder.Logging.AddConsole();
}
else
{
  builder.Logging.AddNiasJsonLogging();
}

builder.Services.AddLogging();

// ### Configure general runtime settings
builder.Services.Configure<RuntimeConfig>(builder.Configuration);

builder.Configuration.AddEnvironmentVariables(GlobalConst.Environment.Prefix);

// ### Default service info
builder.Services.AddFoundationInformationDefaultImplementation();

//Configure security headers
builder.Services.AddDefaultSecurityHeaders();

builder.Services.AddAutoMapper(typeof(MappingProfile));

// ### Init data sources
builder.Services.AddDatasources(builder.Configuration);


// ### DAL accessors
builder.Services.AddTransient<IConfigDataRepo, ConfigDataRepo>();
builder.Services.AddTransient<IExportBufferRepo, ExportBufferRepo>();

// MediatR
builder.Services.AddMediatRAssemblies();

// ### Archiving "Target system adapters"
builder.Services.AddArchivingSystemAdapters();

// Add services to the container.
builder.Services.AddControllers(options =>
    {
      options.RespectBrowserAcceptHeader = true;
      options.ReturnHttpNotAcceptable = true;
    })
    .AddWebApiControllers()
    .AddControllersAsServices();


builder.Services.AddCorrelationIdAccessor(builder.Configuration);

builder.Services.AddTenantManagement();

// ### Add Auth(z)
builder.Services.AddOpenIdAuthentication(builder.Configuration);
builder.Services.AddAclAuthorization();
builder.Services.AddMacmaAuthorization(builder.Configuration, doNotAddGeneralAuthorizationServices: true);

// Config as source for ACL Uploading
// builder.Services.AddAclUploaderConfigurationFileProvider(builder.Configuration);

// ### Health checks
builder.Services.AddFoundationHealth(builder.Configuration).AddFoundationMessagingHealthChecks();

builder.SetupSwagger(builder.Configuration);

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();


// API Versioning
builder.Services.AddFullApiVersioning();


// ### Export Data Handling
builder.Services.AddDataExportHandling(builder.Configuration);


builder.Services.AddMvc().AddValidationResponseHandler();
builder.Services.AddExceptionHandlerContainer();

builder.Services.AddRouting(options =>
                            {
                              options.LowercaseUrls = true;
                              options.LowercaseQueryStrings = true;
                            });

builder.Services.AddHostedService<ExportService>();

// ### Add messaging environment
builder.Services.AddMessaging(builder.Configuration);

var app = builder.Build();



// ### Enable lifecycle logging
app.UseLifeCycleLogging();

////Add security headers
//app.UseDefaultSecurityHeaders(true);
var cspOptions = SwaggerExtensions.GetDefaultCspOptionsForSwagger(builder.Configuration.GetValue<string>(GlobalConst.AuthResources.OPENID_SERVICEURL_CONFIG_NAME));
cspOptions.DefaultSourcesSupportSelf = true;
cspOptions.FormActionsSupportSelf = true;
cspOptions.FrameAncestorsSupportSelf = true;
cspOptions.ScriptSupportUnsafeInline = true;
cspOptions.ScriptSupportUnsafeEval = true;
//Avoid "refused to execute inline script" - error:
cspOptions.ScriptCustomSources = new[] { "sha256-Tui7QoFlnLXkJCSl1/JvEZdIXTmBttnWNxzJpXomQjg=", "sha256-9zjG/jyx1/O0uaZjpD0gqDIGiysMaoqLPmHCk1cAV+c=", "sha256-Mm0ODzI3cReRQ5rXN1WVD5sD23E6me7+nYruiBAExuI=", "sha256-g8hgCVIEvUbTDpbKCLepwkimZbUb9KU6Wv40R46hQOk=", "sha256-GLvbiQ7w1UhCQQWiFadtWXxF4xs3BSBeK2vHvzOm76o=" };
app.UseDefaultSecurityHeaders(true, cspOptions: cspOptions);

app.UseApm(builder.Configuration);

app.UseRouting();

app.UseTenantMiddleware();
app.UseCorrelationIdMiddleware();

app.UseOpenId();
app.UseResponseCaching();

// Auth
app.UseAuthorization();

// Health
app.UseHealthEndpoint();

// Setup error handling
app.UseMiddleware<ErrorResponseMiddleware>();
app.UseDefaultExceptionHandlers();
app.UseHttpCommunicationExceptionHandler();


// Swagger
app.UseFoundationSwagger();


// Configure the HTTP request pipeline.
app.UseHttpsRedirection();

app.UseEndpoints(endpoints => endpoints.MapControllers());


// Execute DB migrations
// TODO: Check error handling
app.Services.SetupDatasources();

app.Run();

[ExcludeFromCodeCoverage]
public partial class Program { }
