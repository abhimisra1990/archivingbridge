using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bosch.Nexeed.ArchivingBridge.Contracts.Model.Messaging;
using Bosch.Nexeed.ArchivingBridge.Messaging.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ArchivingBridge.Messaging.Test
{
  [TestClass]
  public class MessageExtensionsTests
  {
    [TestMethod]
    public void Acknowledgement_ShouldReturnCorrectArchivingExportAck()
    {
      var request = new ArchivingExportRequest
      {
        ContentId = "content-id",
        MsgId = "msg-id",
        CorrelationId = "correlation-id",
        OwnerId = "owner-id"
      };

      var ack = MessageExtensions.Acknowledgement(request);

      Assert.AreEqual(request.ContentId, ack.ContentId);
      Assert.AreEqual(request.MsgId, ack.MsgId);
      Assert.AreEqual(request.CorrelationId, ack.CorrelationId);
      Assert.AreEqual(request.OwnerId, ack.OwnerId);
    }

    [TestMethod]
    public void SetError_ShouldSetErrorDetailsCorrectly()
    {
      var ack = new ArchivingExportAck();
      var errorCode = 123;
      var errorMessage = "Test error message";

      MessageExtensions.SetError(ack, errorCode, errorMessage);

      Assert.IsNotNull(ack.PayLoad);
      var errorPayload = ack.PayLoad as ArchivingErrorPayload;
      Assert.IsNotNull(errorPayload);
      Assert.AreEqual(errorCode, errorPayload.Error.Code);
      Assert.AreEqual(errorMessage, errorPayload.Error.Description);
    }
  }
}
