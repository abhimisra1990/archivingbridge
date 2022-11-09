using ArchivingBridge.Service.Extensions;
using Bosch.Foundation.ErrorHandling;
using Bosch.Foundation.Logging.Json;
using Bosch.Foundation.Tenant;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Persistence;
using Bosch.Nexeed.ArchivingBridge.Persistence.Extensions;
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

// Add services to the container.
builder.Services.AddControllers()
       .AddWebApiControllers()
       .AddControllersAsServices();


builder.Services.AddDatasources(builder.Configuration);
builder.Services.AddTenantManagement();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// API Versioning
builder.Services.AddFullApiVersioning();

builder.Services.AddSupportedArchiveSystemAdapters();

builder.Services.AddMvc().AddValidationResponseHandler();

builder.Services.AddExceptionHandlerContainer();

builder.Services.AddRouting(options =>
                            {
                              options.LowercaseUrls = true;
                              options.LowercaseQueryStrings = true;
                            });


builder.Services.AddScoped<IConfigDataRepo, ConfigDataRepo>();


var app = builder.Build();

// Setup error handling
app.UseMiddleware<ErrorResponseMiddleware>();
app.UseDefaultExceptionHandlers();

// Configure the HTTP request pipeline.
app.SetupSwagger();

app.UseHttpsRedirection();

//app.UseAuthorization();

app.UseTenantMiddleware();

app.MapControllers();


// Execute DB migrations
// TODO: Check error handling
app.Services.SetupDatasources();

app.Run();
