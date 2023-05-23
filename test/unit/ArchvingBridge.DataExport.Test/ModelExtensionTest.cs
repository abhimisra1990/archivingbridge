// Copyright (C) 2023 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Bosch.Foundation.Messaging.Shared.Serialization;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Bosch.Nexeed.ArchivingBridge.DataExport.Test.TestModels;
using Newtonsoft.Json;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Test;

[TestClass]
public class ModelExtensionTest
{
  private const string RES_EXPORT_MSG = "Bosch.Nexeed.ArchivingBridge.DataExport.Test.Resources.ExportRequestMsg.json";

  [TestMethod]
  public void DeserializeTest()
  {
    var msgRaw = TestHelpers.ReadJsonData(RES_EXPORT_MSG);

    var jss = new JsonSerializerSettings();
    jss.AddTypedJsonConverter();
    jss.UseTypeIdentifiers();

    var msg = JsonConvert.DeserializeObject<ExportRequestTestMsg>(msgRaw, jss);

    Assert.IsNotNull(msg);
  }
  
}