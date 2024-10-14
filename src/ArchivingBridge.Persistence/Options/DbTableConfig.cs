// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Persistence.Options;

/// <summary>
/// Class to control a table's name and schema.
/// </summary>
public class DbTableConfig
{

  /// <summary>
  /// Initializes a new instance of the <see cref="DbTableConfig"/> class.
  /// </summary>
  /// <param name="name">The name.</param>
  public DbTableConfig(string name)
  {
    this.Name = name;
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="DbTableConfig" /> class.
  /// </summary>
  /// <param name="name">The name.</param>
  /// <param name="schema">The schema.</param>
  public DbTableConfig(string name, string schema)
  {
    this.Name = name;
    this.Schema = schema;
  }

  /// <summary>
  /// Gets or sets the name.
  /// </summary>
  public string Name { get; set; }

  /// <summary>
  /// Gets or sets the schema.
  /// </summary>
  public string Schema { get; set; } = string.Empty;
}
