using Bosch.Foundation.Abstractions;
using Bosch.Foundation.OpenId.Common;
using Bosch.Foundation.OpenId.Macma.Attributes;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.WebApi
{
  [ApiVersion("1.0")]
  [ApiController]
  [Produces("application/json")]
  [Route("archiving-api/v{version:apiVersion}/{tenantId}/filedownload")]
  public class FileDownloadController : BaseController
  {
    protected const string AUTHORIZATION_RESOURCE_ID = "ArchivingBridgeConfiguration";
    protected const string AUTHORIZATION_RESOURCE_TYPE = "urn:bosch:nexeed:archivingbridge:config";
    private readonly IConfigDataRepo _configStore;
    private readonly IExportManager _exportManager;
    public FileDownloadController(ILogger<ConfigurationController> logger, IConfigDataRepo configStore, IMediator mediator, ITenantAccessor tenantAccessor, IExportManager exportManager, IAuthorizationService authorizationService) : base(logger, mediator, tenantAccessor, authorizationService)
    {
      _configStore = configStore;
      _exportManager = exportManager;
    }
    [HttpGet("{fileName}")]
    [ProducesResponseType(typeof(ModuleConfig), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status406NotAcceptable)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [AuthorizeResource(Privilege.Read, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE)]
    public IActionResult DownloadFile(string fileName)
    {
      try
      {
        var isAutorized = IsAuthorized(Privilege.Read, AUTHORIZATION_RESOURCE_ID, AUTHORIZATION_RESOURCE_TYPE);
        if (!isAutorized.Result)
        {
          return Forbid();
        }

        var resourceFolderPath = Path.Combine(AppContext.BaseDirectory, "resources");
        var filePath = Path.Combine(resourceFolderPath, fileName);

        var fileBytes = System.IO.File.ReadAllBytes(filePath);
        return File(fileBytes, "application/octet-stream", fileName);
      }
      catch (Exception)
      {
        return StatusCode(StatusCodes.Status500InternalServerError);
      }
    }
  }
}
