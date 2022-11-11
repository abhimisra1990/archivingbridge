
namespace Bosch.Nexeed.ArchivingBridge.Exceptions
{
  public class HashClosedException : Exception
  {
    #region Constructor(s)

    /// <summary>
    /// Constructor with no message
    /// </summary>
    public HashClosedException()
    { }

    /// <summary>
    /// Constructor with exception message
    /// </summary>
    /// <param name="message">Text for the Exception</param>
    public HashClosedException(string message)
      : base(message)
    { }

    /// <summary>
    /// Constructor with exception message and inner Exception
    /// </summary>
    /// <param name="message">Text for the Exception</param>
    /// <param name="innerException">Inner Exception</param>
    public HashClosedException(string message, Exception innerException)
      : base(message, innerException)
    { }

    #endregion Constructor(s)
  }
}
