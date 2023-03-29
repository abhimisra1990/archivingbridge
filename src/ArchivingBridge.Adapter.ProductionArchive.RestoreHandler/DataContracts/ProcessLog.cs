using System.Text;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.DataContracts
{
  public class ProcessLog
  {
    #region Private Members

    /// <summary>
    /// Path
    /// </summary>
    private string _path;

    /// <summary>
    /// Result xml found flag
    /// </summary>
    private bool _resultXmlFound = false;


    /// <summary>
    /// Signature correct flag
    /// </summary>
    private bool _signatureCorrect = false;

    /// <summary>
    /// Binary files found flag
    /// </summary>
    private bool _binFilesFound = false;


    /// <summary>
    /// Checksum correct flag
    /// </summary>
    private bool _checksumCorrect = false;

    /// <summary>
    /// Counter for binary files
    /// </summary>
    private int _binFilesCount = 0;

    /// <summary>
    /// Import successfull flag
    /// </summary>
    private bool _importSuccessfull = false;

    /// <summary>
    /// Message string
    /// </summary>
    private string _Message;

    /// <summary>
    /// Exception occured flag
    /// </summary>
    private bool _exceptionOccured = false;

    /// <summary>
    /// Exception message
    /// </summary>
    private string _exceptionMessage;

    /// <summary>
    /// file deleted flag
    /// </summary>
    private bool _deleted = false;

    /// <summary>
    /// Deleted Message
    /// </summary>
    private string _deletedMessage = "";
    #endregion

    #region Properties
    /// <summary>
    /// Path Property
    /// </summary>
    public string Path
    {
      get { return _path; }
      set { _path = value; }
    }

    /// <summary>
    /// ResultXmlFound Property
    /// </summary>
    public bool ResultXmlFound
    {
      get { return _resultXmlFound; }
      set { _resultXmlFound = value; }
    }

    /// <summary>
    /// SignatureCorrect Property
    /// </summary>
    public bool SignatureCorrect
    {
      get { return _signatureCorrect; }
      set { _signatureCorrect = value; }
    }

    /// <summary>
    /// BinFilesFound Property
    /// </summary>
    public bool BinFilesFound
    {
      get { return _binFilesFound; }
      set { _binFilesFound = value; }
    }

    /// <summary>
    /// ChecksumCorrect Property
    /// </summary>
    public bool ChecksumCorrect
    {
      get { return _checksumCorrect; }
      set { _checksumCorrect = value; }
    }

    /// <summary>
    /// BinFilesCount Property
    /// </summary>
    public int BinFilesCount
    {
      get { return _binFilesCount; }
      set { _binFilesCount = value; }
    }

    /// <summary>
    /// ImportSuccessfull Property
    /// </summary>
    public bool ImportSuccessfull
    {
      get { return _importSuccessfull; }
      set { _importSuccessfull = value; }
    }

    /// <summary>
    /// Get Message
    /// Generate the Import Message based on the flags
    /// </summary>
    public string Message
    {
      get
      {
        StringBuilder errorString = new StringBuilder();
        if (_importSuccessfull)
        {
          errorString.AppendLine(Localization.Resources.Field_ImportSuccessfull);
        }
        else
        {
          if (ExceptionOccured)
          {
            errorString.Append(_exceptionMessage);
          }
          else
          {
            //Check the Parameter and generate a detailed ErrorMessage
            if (!ResultXmlFound)
            {
              errorString.AppendLine(Localization.Resources.Error_NoResultXML);
            }

            if (!SignatureCorrect)
            {
              errorString.AppendLine(Localization.Resources.Error_ResultSignatureWrong);
            }

            if (BinFilesFound && !ChecksumCorrect)
            {
              errorString.AppendLine(Localization.Resources.Error_BinaryChecksumWrong);
            }
          }
        }

        _Message = errorString.ToString();

        return _Message;
      }

    }

    /// <summary>
    /// Get/Set ExceptionOccured
    /// </summary>
    public bool ExceptionOccured
    {
      get { return _exceptionOccured; }
      set { _exceptionOccured = value; }
    }

    /// <summary>
    /// Get/Set Exception Message
    /// </summary>
    public string ExceptionMessage
    {
      get { return _exceptionMessage; }
      set { _exceptionMessage = value; }
    }

    /// <summary>
    /// Get/Set Deleted flag
    /// </summary>
    public bool Deleted
    {
      get { return _deleted; }
      set { _deleted = value; }
    }
    /// <summary>
    /// Get/Set DeletedMessage
    /// </summary>
    public string DeletedMessage
    {
      get
      {
        if (_deleted)
        {
          return Localization.Resources.Yes;
        }
        else
        {
          return Localization.Resources.No;

        }
      }
      set
      {
        _deletedMessage = value;
      }
    }
    #endregion
  }
}
