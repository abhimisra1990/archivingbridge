// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.


namespace Bosch.Nexeed.ArchivingBridge.Contracts;

public static class GlobalConst
{
  public const string ApiName = "ArchivingBridge API";

  internal static class ErrorMessages
  {
    public const string GuidValExpected = "Invalid content. Value is expected to be a string representation of a GUID.";
    public const string IdValExceeded = "Invalid content. Value length exceeded.";
    public const string MaxValueLength = "Maximum value length exceeded.";
  }

  public static class ValueDefaults
  {
    public const int GuidLength = 36;
    public const int IdLength = 80;
  }

  public static class SupportedValues
  {
    public static Dictionary<string, string> MimeTypes = new Dictionary<string, string>() { { "zip", "application/zip" } };
  }

  public static class SupportedArchivingSystems
  {
    public const string ProductionArchive = "prod-archive";
    public const string FileSystem = "filesystem";
  }

  public static class Environment
  {
    public const string Prefix = "NEXEED_AB_SVC_";
  }

  public static class AuthResources
  {
    public const string RESOURCE_ID_HEALTH = "Health";
    public const string RESOURCE_TYPE_HEALTH = "urn:bosch:nexeed:archivingbridge:health";
    public const string OPENID_SERVICEURL_CONFIG_NAME = "OIDC:ServiceUrl";
  }
}
