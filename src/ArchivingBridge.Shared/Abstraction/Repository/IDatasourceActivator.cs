// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.Repository;

/// <summary>
/// IDatasourceActivator interface. 
/// Exposes access to the initialization process of a entityframework-based datalayer component.
/// </summary>
/// <typeparam name="T">Type of the DB contextoptions builder to use.</typeparam>
public interface IDatasourceActivator<in T>
{
  /// <summary>
  /// Initializes the context of a specific database for entityframework usage.
  /// </summary>
  /// <param name="dbContextOptionsBuilder">The database context options builder.</param>
  /// <param name="datasourceInfo">The database configuration.</param>
  void Initialize(T dbContextOptionsBuilder, IDataSourceInfo datasourceInfo);
}
