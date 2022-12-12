// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json;
using Bosch.Foundation.Abstractions;
using Bosch.Nexeed.ArchivingBridge.Abstraction.Clients;
using Bosch.Nexeed.ArchivingBridge.Configuration;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport;

public class ArchivingSourceServiceClient : IArchivingSourceServiceClient //: ServiceClientBase
{
  private readonly ILogger<ArchivingSourceServiceClient> _logger;
  private readonly IHttpClientFactory _httpClientFactory;
  private readonly ICorrelationIdAccessor? _correlationIdAccessor;
  private readonly JsonSerializerOptions? _serializerOptions;
  private const string CONTENT_TYPE_ZIP = "application/zip";
  private const string PLACEHOLDER_TENANT_ID = "{tenantId}";
  private const string PLACEHOLDER_ID = "{id}";

  public ArchivingSourceServiceClient(ILogger<ArchivingSourceServiceClient> logger,
    IHttpClientFactory httpClientFactory,
    ICorrelationIdAccessor? correlationIdAccessor = null,
    JsonSerializerOptions? serializerOptions = null) //: base(logger, httpClientFactory, null, null, correlationIdAccessor, serializerOptions)
  {
    _logger = logger;
    _httpClientFactory = httpClientFactory;
    _correlationIdAccessor = correlationIdAccessor;
    _serializerOptions = serializerOptions;
  }

  public async Task<byte[]> GetData(string id, SourceModuleConfig smc, string tenantId)
  {
    var client = _httpClientFactory.CreateClient(smc.ClientName);

    var targetUrl = SetUriParameter(smc.Url, tenantId, PLACEHOLDER_TENANT_ID);
    targetUrl = SetUriParameter(targetUrl, id, PLACEHOLDER_ID);

    var res = await client.GetAsync(new Uri(targetUrl));

    return await res.Content.ReadAsByteArrayAsync();
  }

  //public async Task<TResponsePayload> Get<TResponsePayload>(string relativePath) where TResponsePayload : class
  //{
  //  return await Send<object, TResponsePayload>(HttpMethod.Get, relativePath, null);
  //}


  private static string SetUriParameter(string url, string val, string placeholder)
  {
    return url.Replace(placeholder, val);
  }

  ///// <inheritdoc />
  //protected override async Task<TPayload> DeserializeResponse<TPayload>(HttpResponseMessage response)
  //{
  //  if (typeof(TPayload) != typeof(byte[]))
  //  {
  //    throw new InvalidOperationException("Binary clients will only return binary/byte[] content!");
  //  }

  //  return (TPayload)(object)await response.Content.ReadAsByteArrayAsync();
  //}

  ///// <inheritdoc />
  //protected override HttpRequestMessage AddContentToRequest(HttpRequestMessage request, object payload)
  //{
  //  if (request == null)
  //  {
  //    throw new ArgumentNullException(nameof(request));
  //  }

  //  var modifiedRequest = base.AddHeadersToRequest(request);

  //  if (request.Method == HttpMethod.Get)
  //  {
  //    modifiedRequest.Headers.Add("accept", CONTENT_TYPE_ZIP);
  //  }
  //  else
  //  {
  //    modifiedRequest.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(CONTENT_TYPE_ZIP);
  //  }

  //  return modifiedRequest;
  //}
}