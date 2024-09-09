// Copyright (C) 2023 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

namespace Bosch.Nexeed.ArchivingBridge.Model;

public class WorkItem<T> : WorkItem
{
  public T Context { get; set; }


  public WorkItem(T context)
  {
    Context = context;
  }

  public WorkItem(T context, object transactionId) : this(context)
  {
    TransactionId = transactionId;
  }
}

public class WorkItem
{
  public ProcResult? Result { get; set; }

  public object? TransactionId { get; set; }

  public string? ResponseTopic { get; set; }
}
