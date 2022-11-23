// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration;

public class ModuleConfig
{
  public Guid Identifier { get; set; }

  [Required(AllowEmptyStrings = true)]
  public string ModuleId { get; set; }

  public string AdapterType { get; set; }

  public Dictionary<string, JsonDocument>? Settings { get; set; }
}
