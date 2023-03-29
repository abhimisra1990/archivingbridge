namespace Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.CustomEventArgs
{
  public class ErrorOccurredAventArgs<T> : EventArgs
  {
    #region Public Properties

    /// <summary>
    /// Gets or sets the document identifier.
    /// </summary>
    /// <value>
    /// The document identifier.
    /// </value>
    public string DocId { get; set; }

    /// <summary>
    /// Exception Property
    /// </summary>
    public T Exception { get; set; }

    #endregion Public Properties

    #region Constructor(s)

    /// <summary>
    /// Initializes a new instance of the <see cref="ErrorOccurredAventArgs{T}"/> class.
    /// </summary>
    /// <param name="docId">The document identifier.</param>
    /// <param name="exception">The exception.</param>
    public ErrorOccurredAventArgs(string docId, T exception)
    {
      DocId = docId;
      Exception = exception;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ErrorOccurredAventArgs{T}"/> class.
    /// </summary>
    /// <param name="exception">The exception.</param>
    public ErrorOccurredAventArgs(T exception)
      : this(String.Empty, exception)
    { }

    #endregion Constructor(s)
  }
}
