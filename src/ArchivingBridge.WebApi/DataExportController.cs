// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.WebApi;

[ApiVersion("1.0")]
[ApiController]
[Route("archiving-api/v{version:apiVersion}/{tenantId}/export")]
public class DataExportController: BaseController
{
  /// <inheritdoc />
  public DataExportController(ILogger<DataExportController> logger) : base(logger) { }
}