
namespace ArchivingBridge.Adapter.Shared.Exceptions
{
  /// <summary>
  /// Class <see cref="JsonPropertyParseException"/> implements a json property parse exception.
  /// </summary>
  /// <seealso cref="System.Exception" />
  public class JsonPropertyParseException : ParseException
  {
    /// <summary>
    /// Initializes a new instance of the <see cref="JsonPropertyParseException"/> class.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public JsonPropertyParseException(string? message)
      : base(message)
    { }

    /// <summary>
    /// Initializes a new instance of the <see cref="JsonPropertyParseException"/> class.
    /// </summary>
    /// <param name="message">The error message that explains the reason for the exception.</param>
    /// <param name="innerException">The exception that is the cause of the current exception, or a null reference (<see langword="Nothing" /> in Visual Basic) if no inner exception is specified.</param>
    public JsonPropertyParseException(string? message, Exception innerException)
    : base(message, innerException)
    { }

    /// <summary>
    /// Initializes a new instance of the <see cref="JsonPropertyParseException"/> class.
    /// </summary>
    /// <param name="jsonPropertyName">Name of the json property.</param>
    /// <param name="errorMessage">The error message.</param>
    public JsonPropertyParseException(string jsonPropertyName, string? errorMessage)
      : this($"Parsing error in JSON property \"{jsonPropertyName}\":  {errorMessage}.")
    { }
  }
}
