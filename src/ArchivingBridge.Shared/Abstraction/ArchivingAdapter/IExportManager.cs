// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Nexeed.ArchivingBridge.Model.Export;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.ArchivingAdapter;

public interface IExportManager : IDisposable
{
  /// <summary>
  /// Setups the archiving export environment and starts listening to incoming archiving events.
  /// </summary>
  /// <returns><c>True</c> if startup process succeeds; otherwise <c>false</c>.</returns>
  bool Start();

  /// <summary>
  /// Stops current export processing and ends listing on incoming archiving request events.
  /// </summary>
  void Stop();

  /// <summary>
  /// Starts (async) processing of a specific archiving request.
  /// </summary>
  /// <param name="exportNotification">Object containing information about the request and related adapter configuration.</param>
  void Process(ExportNotification exportNotification);

  /// <summary>
  /// Initializes the archiving export environment using the current configuration.
  /// Depending on provided configuration key, initialization is limited on a single client module configuration.
  /// </summary>
  /// <param name="configKey">(Optional) Key of the client module configuration to initialize. In case of <c>null</c> value, all configured client modules will be set up.</param>
  /// <returns><c>True</c> if initialization succeeds; otherwise <c>false</c>.</returns>
  bool Initialize(Guid? configKey = null);

  /// <summary>
  /// Starts (async) processing of a specific archiving request.
  /// </summary>
  /// <param name="exportNotification">Object containing information about the request and related adapter configuration.</param>
  bool RemoveIdentifierFromAdapters(Guid identifier);
}
