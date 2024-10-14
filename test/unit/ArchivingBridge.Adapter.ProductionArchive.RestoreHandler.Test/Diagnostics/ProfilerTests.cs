using Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.Diagnostics;

namespace ArchivingBridge.Adapter.ProductionArchive.RestoreHandler.Test.Diagnostics
{
  [TestClass]
  public class ProfilerTests
  {
    private Profiler _profiler = null!;

    [TestInitialize]
    public void Setup()
    {
      _profiler = new Profiler("TestMethod");
    }

    [TestMethod]
    public void Trace_ShouldOutputTraceMessageAsString()
    {
      // Arrange
      _profiler.Start("TestID1");
      _profiler.Stop("TestID1");
      _profiler.AddMessage("TestMessage");

      // Act
      var traceOutput = _profiler.ToString();

      // Assert
      Assert.IsTrue(traceOutput.Contains("TestMethod"));
      Assert.IsTrue(traceOutput.Contains("TestID1"));
      Assert.IsTrue(traceOutput.Contains("TestMessage"));
    }
  }
}
