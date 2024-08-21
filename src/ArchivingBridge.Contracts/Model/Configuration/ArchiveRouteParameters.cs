// Copyright (C) 2024 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.
namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Configuration
{
  public class ArchiveRouteParameters
  {
    public ArchiveRouteParameters()
    {
    }
    public ArchiveRouteParameters(string? plant, string? product)
    {
      this.Plant = plant;
      this.Product = product;
    }
    public string? Plant { get; set; }
    public string? Product { get; set; }
  }
}
