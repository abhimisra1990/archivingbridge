// Copyright (C) 2023 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json;
using Bosch.Nexeed.ArchivingBridge.Model;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction;

public interface ISchemaValidator
{
  void RegisterSchema(Guid schemaId, JsonDocument sourceSchema);

  ProcResult Validate(Guid schemaId, string jsonData);
}
