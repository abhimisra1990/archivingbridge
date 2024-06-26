using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bosch.Foundation.Diagnostics;
using Bosch.Foundation.Messaging.Shared.Abstractions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;


var builder = WebApplication.CreateBuilder();
builder.Configuration
  .SetBasePath(Directory.GetCurrentDirectory())
  //.AddJsonFile("ArchivingBridge.IntegrationTests/appTestApiSettings.json")
  .AddEnvironmentVariables();

builder.Services.AddSingleton(new Mock<IPublisher>().Object);
builder.Services.AddSingleton(new Mock<IConnector>().Object);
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
  

