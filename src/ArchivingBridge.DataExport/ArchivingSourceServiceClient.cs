// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json;
using Bosch.Foundation.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Clients;
using Bosch.Nexeed.ArchivingBridge.Configuration;
using Bosch.Nexeed.ArchivingBridge.Model;
using Bosch.Nexeed.ArchivingBridge.Validation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport;

public class ArchivingSourceServiceClient : IArchivingSourceServiceClient
{
  #region Constants

  private const string PLACEHOLDER_TENANT_ID = "{tenantId}";
  private const string PLACEHOLDER_ID = "{id}";

  #endregion

  #region Members

  private readonly ILogger<ArchivingSourceServiceClient> _logger;
  private readonly IHttpClientFactory _httpClientFactory;
  private readonly ITenantAccessor _tenantAccessor;
  private readonly ICorrelationIdAccessor? _correlationIdAccessor;
  private readonly JsonSerializerOptions? _serializerOptions;
  private readonly IZipFileValidator _zipFileValidator;
  private readonly IConfiguration _configuration;


  #endregion


  public ArchivingSourceServiceClient(ILogger<ArchivingSourceServiceClient> logger,
    IHttpClientFactory httpClientFactory,
    ITenantAccessor tenantAccessor,
    IZipFileValidator zipFileValidator,
    ICorrelationIdAccessor? correlationIdAccessor = null,
    JsonSerializerOptions? serializerOptions = null, IConfiguration? configuration = null)
  {
    _logger = logger;
    _httpClientFactory = httpClientFactory;
    _tenantAccessor = tenantAccessor;
    _correlationIdAccessor = correlationIdAccessor;
    _serializerOptions = serializerOptions;
    _zipFileValidator = zipFileValidator;
    _configuration = configuration;
  }

  public async Task<ProcResult<byte[]>> GetData(string id, SourceModuleConfig smc, string tenantId)
  {
    _tenantAccessor.TenantId = tenantId;
    var pr = new ProcResult<byte[]>();
    try
    {
      var client = _httpClientFactory.CreateClient(smc.ClientName);

      var section1 = _configuration.GetSection("OIDC:NamedHttpClients");
      var clients = section1.GetSection("Clients");
      var PartTraceability = clients.GetSection("PartTraceability");
      var ClientId = PartTraceability.GetSection("ClientId").Value;
      var ClientSecret = PartTraceability.GetSection("ClientSecret").Value;
      var Scopes = PartTraceability.GetSection("Scopes:0").Value;

      _logger.LogWarning("GetData smc.ClientName : " + smc.ClientName);
      _logger.LogWarning("GetData smc.ClientId : " + ClientId);
      _logger.LogWarning("GetData smc.ClientSecret : " + ClientSecret);
      _logger.LogWarning("GetData smc.Scopes : " + Scopes);



      var targetUrl = SetUriParameter(smc.Url, tenantId, PLACEHOLDER_TENANT_ID);
      targetUrl = SetUriParameter(targetUrl, id, PLACEHOLDER_ID);
      var res = await client.GetAsync(new Uri(targetUrl));
      if (res.IsSuccessStatusCode)
      {
        byte[] fileContent = await res.Content.ReadAsByteArrayAsync();

        if (!await _zipFileValidator.IsZipFile(fileContent))
        {
          pr.ErrorCode = ResponseCodes.ArchivingExportRequest.DownloadFailed;
          pr.Message = "Failed to download archiving resource due to its not a zip file";
          return pr;
        }

        pr.Data = fileContent;
      }
      else
      {
        _logger.LogWarning($"Failed to download archiving resource. HttpCode: {res.StatusCode} - Message: {res.ReasonPhrase}");
        pr.ErrorCode = ResponseCodes.ArchivingExportRequest.DownloadFailed;
        pr.Message = $"Failed to download archiving resource. HttpCode: {res.StatusCode} - Message: {res.ReasonPhrase}";
      }
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"An error occurred while downloading archive content data for ID [ {id} ]");

      pr.ErrorCode = ResponseCodes.ArchivingExportRequest.DownloadFailed;
      pr.Message = $"An internal error occurred while downloading archive content data for ID [ {id} ]";
    }
    return pr;
  }

  private static string SetUriParameter(string url, string val, string placeholder)
  {
    return url.Replace(placeholder, val);
  }
}
