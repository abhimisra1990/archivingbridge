using Bosch.Foundation.Abstractions;
using Bosch.Foundation.OpenId.Common;
using Bosch.Foundation.OpenId.Macma.Attributes;
using Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.WebApi
{
  [ApiVersion("1.0")]
  [ApiController]
  [Produces("application/json")]
  [Route("v{version:apiVersion}/{tenantId}/filedownload")]
  public class FileDownloadController : BaseController
  {
    protected const string AUTHORIZATION_RESOURCE_ID = "ArchivingBridgeConfiguration";
    protected const string AUTHORIZATION_RESOURCE_TYPE = "urn:bosch:nexeed:archivingbridge:config";
    private readonly IConfigDataRepo _configStore;
    private readonly IExportManager _exportManager;
    public FileDownloadController(ILogger<ConfigurationController> logger, IConfigDataRepo configStore, IMediator mediator, ITenantAccessor tenantAccessor, IExportManager exportManager) : base(logger, mediator, tenantAccessor)
    {
      _configStore = configStore;
      _exportManager = exportManager;
    }

    /// <summary>
    /// Download the Respective file.
    /// </summary>
    /// <remarks>
    /// Download the Respective file.
    /// </remarks>
    /// <param name="fileName">Filename for the file to be downloaded.</param>
    /// <returns></returns>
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
    [PublicApi]
    public IActionResult DownloadFile(string fileName)
    {
      try
      {
        // Define a trusted base directory for the resources folder
        string resourceFolderPath = Path.Combine(AppContext.BaseDirectory, "resources");

        // Get the full path for the requested file
        string filePath = Path.GetFullPath(Path.Combine(resourceFolderPath, fileName));

        // Ensure the file path is within the trusted directory
        if (!filePath.StartsWith(resourceFolderPath))
        {
          // If not, throw an exception or handle it as an invalid file request
          return BadRequest("Invalid file path.");
        }

        // Ensure the file exists before trying to read it
        if (!System.IO.File.Exists(filePath))
        {
          return NotFound("File not found.");
        }

        // Read the file bytes safely
        var fileBytes = System.IO.File.ReadAllBytes(filePath);

        // Return the file as a download
        return File(fileBytes, "application/octet-stream", fileName);
      }
      catch (Exception)
      {
        // Return a 500 status code in case of an error
        return StatusCode(StatusCodes.Status500InternalServerError);
      }

    }
  }
}
