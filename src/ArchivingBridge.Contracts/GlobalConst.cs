// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Contracts;

/// <summary>
/// GlobalConst class. Provides global (constant) value definitions.
/// </summary>
public static class GlobalConst
{
  /// <summary>
  /// The public ArchivingBridge API name.
  /// </summary>
  public const string ApiName = "ArchivingBridge API";
  public static class AppSettings
  {
    public const string SWAGGER_ENABLED = "SWAGGER:ENABLED";
  }

  /// <summary>
  /// Internal error message texts (EN only) that can be used for response- or log-messages regarding appropriate issues
  /// </summary>
  internal static class ErrorMessages
  {
    public const string GuidValExpected = "Invalid content. Value is expected to be a string representation of a GUID.";
    public const string IdValExceeded = "Invalid content. Value length exceeded.";
    public const string MaxValueLength = "Maximum value length exceeded.";
  }

  /// <summary>
  /// Default values for special fields (lengths) like identifiers a.s. .
  /// </summary>
  public static class ValueDefaults
  {
    /// <summary>
    /// Default GUID string length.
    /// </summary>
    public const int GuidLength = 36;
    /// <summary>
    /// Max. length of an ID field.
    /// </summary>
    public const int IdLength = 80;
  }

  /// <summary>
  /// The names of all currently supported long-term archiving systems (target adapters)
  /// </summary>
  public static class SupportedArchivingSystems
  {
    /// <summary>
    /// Adapter type name for "BD Production Archive": prod-archive
    /// </summary>
    public const string ProductionArchive = "prod-archive";
    /// <summary>
    /// Adapter type name for "BD Production Archive": filesystem
    /// </summary>
    public const string FileSystem = "filesystem";
  }

  /// <summary>
  /// Environment related definitions.
  /// </summary>
  public static class Environment
  {
    /// <summary>
    /// Prefix for service related environment variables.
    /// </summary>
    public const string Prefix = "NEXEED_AB_SVC_";

    public const string SWAGGER_PREFIX = "SWAGGER:PREFIX";
  }

  /// <summary>
  /// Authorization related resource definitions.
  /// </summary>
  public static class AuthResources
  {
    public const string RESOURCE_ID_HEALTH = "Health";
    public const string RESOURCE_TYPE_HEALTH = "urn:com:bosch:bci:operation";
    public const string OPENID_SERVICEURL_CONFIG_NAME = "OIDC:ServiceUrl";
  }
  public static class ConfigSections
  {
    /// <summary>
    /// Auth config section
    /// </summary>
    public const string OIDC = "OIDC";

    /// <summary>
    /// Deployment config section
    /// </summary>
    public const string DEPLOYMENT = "DeploymentSettings";
  }
}
