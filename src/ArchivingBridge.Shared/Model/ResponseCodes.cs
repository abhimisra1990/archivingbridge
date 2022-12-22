// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Model;

public static class ResponseCodes
{
  public const int Success = 0;
  public const int Failed = 1;
  public const int InternalError = 2;

  public static class Runtime
  {
    public const int PendingInitialization = 10;
  }

  public static class ArchivingExportRequest
  {
    public const int UnknownModule = 110;
    public const int InvalidTenant = 111;
    public const int MetaInfoSerializationError = 112;
    public const int DownloadFailed = 113;
    public const int StoreFailed = 115;


  }
}