using Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.Diagnostics;

namespace ArchivingBridge.Adapter.ProductionArchive.RestoreHandler.Test.Diagnostics
{
  [TestClass]
  public class EventTracerTests
  {
    private string source = "TestSource";
    private string description = "TestDescription";

    [TestMethod]
    [ExpectedException(typeof(NotImplementedException))]
    public void Debug_ThrowsNotImplementedException()
    {
      // Act
      EventTracer.Debug(source, description);
    }

    [TestMethod]
    [ExpectedException(typeof(NotImplementedException))]
    public void Info_ThrowsNotImplementedException()
    {
      // Act
      EventTracer.Info(source, description);
    }

    [TestMethod]
    [ExpectedException(typeof(NotImplementedException))]
    public void Warning_ThrowsNotImplementedException()
    {
      // Act
      EventTracer.Warning(source, description);
    }

    [TestMethod]
    [ExpectedException(typeof(NotImplementedException))]
    public void Error_ThrowsNotImplementedException()
    {
      // Act
      EventTracer.Error(source, description);
    }
  }
}
