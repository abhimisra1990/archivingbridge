// Copyright (C) 2023 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Clients;
using Bosch.Nexeed.ArchivingBridge.Commands.Export;
using Bosch.Nexeed.ArchivingBridge.Model;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Commands;

/// <summary>
/// Mediator pattern handler implementation to request (download) data from an archiving client.
/// </summary>
public class DownloadRepoHandler : CommandHandlerBase, IRequestHandler<RepoDataDownload, ProcResult<byte[]>>
{
  /// <inheritdoc />
  public DownloadRepoHandler(ILogger<DownloadRepoHandler> logger, IServiceScopeFactory serviceScopeFactory) : base(logger, serviceScopeFactory) { }

  /// <inheritdoc />
  public async Task<ProcResult<byte[]>> Handle(RepoDataDownload request, CancellationToken cancellationToken)
  {
    var res = new ProcResult<byte[]>();

    try
    {
      for (var i = 0; i < request.ClientConfig!.DownloadRetryCount; i++)
      {
        res = await Download(request);

        if (res.ErrorCode == ResponseCodes.Success) break;

        _logger.LogDebug("Download was not successful, retrying zipfile download after [ {DownloadRetryDelayMs} ] ms.", request.ClientConfig.DownloadRetryDelayMs);
        Thread.Sleep(request.ClientConfig.DownloadRetryDelayMs);
      }
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "An error occurred in the Handle method of DownloadRepoHandler class");
    }

    if (res.ErrorCode != ResponseCodes.Success)
    {
      _logger.LogWarning("Retry-Count [ {retryCount} ] for archive repo data reached.", request.ClientConfig!.DownloadRetryCount);
    }

    return res;
  }

  internal async Task<ProcResult<byte[]>> Download(RepoDataDownload request)
  {
    var res = new ProcResult<byte[]>();
    try
    {
      using var scope = _serviceScopeFactory.CreateScope();

      var client = scope.ServiceProvider.GetService<IArchivingSourceServiceClient>()!;

      res = await client.GetData(request.Id, request.ClientConfig!, request.TenantId);

    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"Failed to create client for archiving repo download. Request ID: {request.Id} ");
      res.Update(ResponseCodes.InternalError, $"Failed to create client for archiving repo download. Request ID: {request.Id} ");
    }

    return res;
  }
}
