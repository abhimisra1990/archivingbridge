// Copyright (C) 2022 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.
namespace Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;

//
// Summary:
//     Class for storing messaging results
public class MessagingResult
{
  //
  // Summary:
  //     Property to define if messaging was successful
  public bool IsSuccessful { get; set; }
  //
  // Summary:
  //     Property to define error messages
  public string ErrorMessage { get; set; }

  //
  // Summary:
  //     Property to define exceptions if any
  public Exception Exception { get; set; }
}
