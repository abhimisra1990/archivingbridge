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
    public void Constructor_ShouldInitializeWithMethodName()
    {
      Assert.AreEqual("TestMethod", _profiler.MethodName);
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

    [TestMethod]
    public void Start_ShouldStartStopwatch_WhenValidIdIsProvided()
    {
      _profiler.Start("task1");

      Thread.Sleep(20); // Simulate work

      _profiler.Stop("task1");

      Assert.IsTrue(_profiler.ToString().Contains("task1:"));
    }

    [TestMethod]
    public void Measure_ShouldStartStopwatch_WhenCalledWithValidId()
    {
      using (_profiler.Measure("task1"))
      {
        Thread.Sleep(20);
      }

      var result = _profiler.ToString();

      Assert.IsTrue(result.Contains("task1:"));
      Assert.IsTrue(result.Contains("Total:"));
    }

    [TestMethod]
    public void Measure_ShouldReturnDisposableObject()
    {
      var disposable = _profiler.Measure("task1");

      Assert.IsNotNull(disposable);
      Assert.IsInstanceOfType(disposable, typeof(IDisposable));
    }
  }
}
