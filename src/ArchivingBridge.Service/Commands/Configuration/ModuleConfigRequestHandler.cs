// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;
using Bosch.Nexeed.ArchivingBridge.Commands.Configuration;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;
using MediatR;

namespace Bosch.Nexeed.ArchivingBridge.Service.Commands.Configuration;

public class ModuleConfigRequestHandler : IRequestHandler<ModuleConfigRequest, ModuleConfig?>
{
  private readonly ILogger<ModuleConfigRequestHandler> _logger;
  private readonly IConfigDataRepo _configDataRepo;
  public ModuleConfigRequestHandler(ILogger<ModuleConfigRequestHandler> logger, IConfigDataRepo configDataRepo)
  {
    _logger = logger;
    _configDataRepo = configDataRepo;
  }

  /// <inheritdoc />
  public async Task<ModuleConfig?> Handle(ModuleConfigRequest request, CancellationToken cancellationToken)
  {
    try
    {
      return await _configDataRepo.Read(request.ModuleId, request.TenantId);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"Error occured on  ModuleConfigRequestHandler: Handle : {ex.Message}");
    }

    return null;
  }
}
