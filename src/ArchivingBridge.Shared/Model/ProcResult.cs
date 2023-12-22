// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Model;

public class ProcResult<T> : ProcResult
{
  public T? Data { get; set; }
}

public class ProcResult
{
  public int ErrorCode { get; set; }
  public string? Message { get; set; }

  public ProcResult Update(int errorCode, string? message)
  {
    ErrorCode = errorCode;
    Message = message;

    return this;
  }
}

