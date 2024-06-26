using Bosch.Foundation.Diagnostics;
using Bosch.Foundation.Messaging.Shared.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Persistence.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;


var builder = WebApplication.CreateBuilder();
builder.Configuration
  .SetBasePath(Directory.GetCurrentDirectory())
  .AddJsonFile("appTestApiSettings.json", false, false)
  .AddEnvironmentVariables();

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
  

