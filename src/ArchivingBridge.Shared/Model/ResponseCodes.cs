// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Model;

public static class ResponseCodes
{
  public const int Accepted = -1;
  public const int Success = 0;
  public const int Failed = 1;
  public const int InternalError = 2;

  public static class Runtime
  {
    public const int PendingInitialization = 10;
  }

  public static class ArchivingExportRequest
  {
    public const int InternalAppError = 100;
    public const int NotInitialized = 104;
    public const int NotConfigured = 105;
    public const int UnknownModule = 110;
    public const int InvalidTenant = 111;
    public const int MetaInfoSerializationError = 112;
    public const int DownloadFailed = 113;
    public const int StoreFailed = 115;
    public const int SchemaValidationError = 120;

    public const int SchemaValidationFailed = 121;
    public const int NoSchemaAvailable = 122;

    public const int InvalidHashcode = 130;
    public const int MissingDataForHashValidation = 131;
    public const int MissingHashcode = 132;
  }
}
