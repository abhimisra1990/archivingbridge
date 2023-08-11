// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using System.Text.Json.Serialization;

namespace Bosch.Nexeed.ArchivingBridge.Configuration;

/// <summary>
/// Configuration structure class providing information about an archiving client and its settings.
/// </summary>
public class SourceModuleConfig
{
  private const short MAX_WORKERS = 10;
  private const short DL_RETRY_COUNT = 3;
  private const short DL_RETRY_DELAY = 2000;

  /// <summary>
  /// Gets or sets the clients' URL to archiving repo download.
  /// </summary>
  [JsonPropertyName("url")]
  public string Url { get; set; } = null!;

  /// <summary>
  /// Gets or sets the (unique) client name.
  /// </summary>
  [JsonPropertyName("clientName")]
  public string ClientName { get; set; } = null!;

  /// <summary>
  /// Gets or sets the value indicating if the hash validation option is activated or not.
  /// </summary>
  [JsonPropertyName("validateHash")]
  public bool ValidateHash { get; set; }

  /// <summary>
  /// Gets or sets the maximum numbers of parallel running archiving request "workers" (threads).
  /// </summary>
  [JsonPropertyName("maxWorkers")]
  public short MaxWorkers { get; set; }

  /// <summary>
  /// Gets or sets the value defining the number of "retries" when a repo download attempt has failed.
  /// </summary>
  [JsonPropertyName("downloadRetryCount")]
  public short DownloadRetryCount { get; set; }

  /// <summary>
  /// Gets or sets the value defining the delay time for "retries" when a repo download attempt has failed.
  /// </summary>
  [JsonPropertyName("downloadRetryDelayMs")]
  public short DownloadRetryDelayMs { get; set; }


  /// <summary>
  /// Creates a new instance of type <see cref="SourceModuleConfig"/>.
  /// </summary>
  public SourceModuleConfig()
  {
    ValidateHash = true;
    MaxWorkers = MAX_WORKERS;
    DownloadRetryCount = DL_RETRY_COUNT;
    DownloadRetryDelayMs = DL_RETRY_DELAY;
  }
}