namespace Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.CustomEventArgs
{
  public class ProgressCounterChangedEventArgs
  {
    #region Private Members

    /// <summary>
    /// Counter
    /// </summary>
    private int _counter;
    
    #endregion Private Members

    #region Public Properties

    /// <summary>
    /// Counter Property
    /// </summary>
    public int Counter
    {
      get { return _counter; }
      set { _counter = value; }
    }

    #endregion Public Properties

    #region Constructor

    /// <summary>
    /// Creates a new Instance
    /// </summary>
    /// <param name="counter"></param>
    public ProgressCounterChangedEventArgs(int counter)
    {
      Counter = counter;
    }

    #endregion Constructor
  }
}
