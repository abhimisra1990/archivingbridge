using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.Diagnostics
{
  /// <summary>
  /// Helps to measure execution times and writes them to the eventlog.
  /// Creating an instance of <see cref="T:ArchivingBridge.Adapter.RestoreHandler.Diagnostics.Profiler" /> creates and starts a Stopwatch intended to measure the
  /// overall execution time of a certain method. Calling the method <see cref="M:ArchivingBridge.Adapter.RestoreHandler.Diagnostics.Profiler.Trace(System.String)" /> stops this Stopwatch and creates
  /// an eventlog entry. Additional Stopwatch instances can be created and started by calling <see cref="M:ArchivingBridge.Adapter.RestoreHandler.Diagnostics.Profiler.Start(System.String)" />. These additional
  /// Stopwatches can be stopped by calling <see cref="M:ArchivingBridge.Adapter.RestoreHandler.Diagnostics.Profiler.Stop(System.String)" />.
  /// </summary>
  public class Profiler
  {
    private const string NOTAVAILABLE = "n/a";
    private const string PATTERN = "{0}: #{1}# ms";
    private Dictionary<string, Stopwatch> _stopwatches;
    private readonly Stopwatch _swTotal;
    private StringBuilder _messages;
    private readonly ReaderWriterLockSlim _rwLock = new ReaderWriterLockSlim();

    /// <summary>
    /// Gets or sets the object identifier, if the current operation involves a part
    /// </summary>
    public string Identifier { get; set; }

    /// <summary>
    /// Gets or sets a flag that controls whether the Identifier is removed from the trace output if it is empty. The default is false.
    /// </summary>
    public bool HideEmptyIdentifier { get; set; }

    /// <summary>
    /// Gets or sets the location string, if the current operation involves a location
    /// </summary>
    public string Location { get; set; }

    /// <summary>
    /// Gets or sets a flag that controls whether the Location is removed from the trace output if it is empty. The default is false.
    /// </summary>
    public bool HideEmptyLocation { get; set; }

    /// <summary>
    /// Gets the method name (settable through the constructor)
    /// </summary>
    public string MethodName { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="T:ArchivingBridge.Adapter.RestoreHandler.Diagnostics.Profiler" /> class.
    /// </summary>
    /// <param name="methodName">Name of the method.</param>
    public Profiler(string methodName)
    {
      this.Init(methodName);
      this._swTotal = Stopwatch.StartNew();
    }

    ///// <summary>
    ///// Initializes a new instance of the <see cref="T:ArchivingBridge.Adapter.RestoreHandler.Diagnostics.Profiler" /> class.
    ///// </summary>
    ///// <param name="methodName">Name of the method.</param>
    ///// <param name="startTotalTimeWatch">if set to <c>true</c> immediately starts the total time watch.</param>
    //public Profiler(string methodName, bool startTotalTimeWatch = true)
    //{
    //  this.Init(methodName);
    //  if (startTotalTimeWatch)
    //    this._swTotal = Stopwatch.StartNew();
    //  else
    //    this._swTotal = new Stopwatch();
    //}

    /// <summary>Creates and starts a new Stopwatch instance.</summary>
    /// <param name="id">The id. Use a descriptive text as this text will appear in the eventlog entry.</param>
    public void Start(string id)
    {
      if (string.IsNullOrEmpty(id))
        throw new ArgumentNullException(nameof(id));
      this._rwLock.EnterUpgradeableReadLock();
      try
      {
        Stopwatch stopwatch;
        if (this._stopwatches.TryGetValue(id, out stopwatch))
        {
          stopwatch.Start();
        }
        else
        {
          this._rwLock.EnterWriteLock();
          try
          {
            this._stopwatches[id] = Stopwatch.StartNew();
          }
          finally
          {
            this._rwLock.ExitWriteLock();
          }
        }
      }
      finally
      {
        this._rwLock.ExitUpgradeableReadLock();
      }
    }

    /// <summary>
    /// Stops the stopwatch that was previously created by calling <see cref="M:ArchivingBridge.Adapter.RestoreHandler.Diagnostics.Profiler.Start(System.String)" />.
    /// </summary>
    /// <param name="id">The id.</param>
    public void Stop(string id)
    {
      if (string.IsNullOrEmpty(id))
        throw new ArgumentNullException(nameof(id));
      try
      {
        this._rwLock.EnterReadLock();
        Stopwatch stopwatch;
        if (!this._stopwatches.TryGetValue(id, out stopwatch))
          return;
        stopwatch.Stop();
      }
      finally
      {
        this._rwLock.ExitReadLock();
      }
    }

    /// <summary>
    /// Allows to measure the execution time of a code section.
    /// </summary>
    /// <example>
    /// using(profiler.Measure("ExecutionTimeOfMyCodeSection")
    /// {
    ///   DoSomething();
    /// }
    /// </example>
    /// <param name="id">The id.</param>
    public IDisposable Measure(string id)
    {
      if (string.IsNullOrEmpty(id))
        throw new ArgumentNullException(nameof(id));
      this.Start(id);
      return (IDisposable)new Profiler.MeasureHelper(this, id);
    }

    /// <summary>Adds a message that gets traced to the eventlog.</summary>
    /// <param name="message">The message.</param>
    public void AddMessage(string message)
    {
      if (string.IsNullOrEmpty(message))
        return;
      try
      {
        this._rwLock.EnterWriteLock();
        if (this._messages == null)
          this._messages = new StringBuilder();
        this._messages.AppendLine(string.Format("- {0}", (object)message));
      }
      finally
      {
        this._rwLock.ExitWriteLock();
      }
    }

    /// <summary>
    /// Stops the stopwatch measuring the overall execution time and all stopwatches started by calling
    /// <see cref="M:ArchivingBridge.Adapter.RestoreHandler.Diagnostics.Profiler.Start(System.String)" /> that have not been stopped, yet. Finally, all the execution times will be written to
    /// the eventlog.
    /// </summary>
    public void Trace(string eventSource)
    {
      string description = this.ToString();
      EventTracer.Info(eventSource, description);
    }

    /// <summary>Returns the trace message as string</summary>
    /// <returns></returns>
    public override string ToString()
    {
      this._swTotal.Stop();
      StringBuilder stringBuilder1 = new StringBuilder();
      stringBuilder1.AppendLine(string.Format("Execution times [ {0} ]", (object)this.MethodName));
      stringBuilder1.AppendLine();
      if (!string.IsNullOrEmpty(this.Identifier) || !this.HideEmptyIdentifier)
        stringBuilder1.AppendLine(string.Format("Identifier [ {0} ]", (object)(this.Identifier ?? "n/a")));
      if (!string.IsNullOrEmpty(this.Location) || !this.HideEmptyLocation)
        stringBuilder1.AppendLine(string.Format("Location [ {0} ]", (object)(this.Location ?? "n/a")));
      stringBuilder1.AppendLine("***");
      StringBuilder stringBuilder2 = stringBuilder1;
      TimeSpan elapsed = this._swTotal.Elapsed;
      string str1 = string.Format("{0}: #{1}# ms", (object)"Total", (object)elapsed.TotalMilliseconds);
      stringBuilder2.AppendLine(str1);
      stringBuilder1.AppendLine("***");
      try
      {
        this._rwLock.EnterReadLock();
        double num = this._stopwatches.Values.Sum<Stopwatch>((Func<Stopwatch, double>)(p => p.Elapsed.TotalMilliseconds));
        foreach (KeyValuePair<string, Stopwatch> stopwatch in this._stopwatches)
        {
          bool isRunning = stopwatch.Value.IsRunning;
          if (isRunning)
            stopwatch.Value.Stop();
          StringBuilder stringBuilder3 = stringBuilder1;
          string key = stopwatch.Key;
          string str2;
          if (!isRunning)
          {
            elapsed = stopwatch.Value.Elapsed;
            str2 = elapsed.TotalMilliseconds.ToString((IFormatProvider)CultureInfo.InvariantCulture);
          }
          else
            str2 = "???";
          string str3 = string.Format("{0}: #{1}# ms", (object)key, (object)str2);
          stringBuilder3.AppendLine(str3);
        }
        stringBuilder1.AppendLine("---");
        stringBuilder1.AppendLine(string.Format("{0}: #{1}# ms", (object)"Sum", (object)num));
        if (this._messages != null)
        {
          stringBuilder1.AppendLine("***");
          stringBuilder1.Append((object)this._messages);
        }
        return stringBuilder1.ToString();
      }
      finally
      {
        this._rwLock.ExitReadLock();
      }
    }

    private void Init(string methodName)
    {
      this.MethodName = string.IsNullOrEmpty(methodName) ? "n/a" : methodName;
      this._stopwatches = new Dictionary<string, Stopwatch>();
    }

    /// <summary>Helper class to measure execution time.</summary>
    private class MeasureHelper : IDisposable
    {
      private readonly Profiler _profiler;
      private readonly string _id;

      /// <summary>
      /// Initializes a new instance of the <see cref="T:ArchivingBridge.Adapter.RestoreHandler.Diagnostics.Profiler.MeasureHelper" /> class.
      /// </summary>
      /// <param name="profiler">The profiler.</param>
      /// <param name="id">The identifier.</param>
      public MeasureHelper(Profiler profiler, string id)
      {
        this._profiler = profiler;
        this._id = id;
      }

      /// <summary>
      /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
      /// Calls the "Stop" method of current profiler instance using the provided 'id'.
      /// </summary>
      public void Dispose() => this._profiler.Stop(this._id);
    }
  }
}
