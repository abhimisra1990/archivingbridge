using System.Security.Cryptography;
using System.Text;
using Bosch.Nexeed.ArchivingBridge.Exceptions;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.Security
{
  internal class BinaryFileSigner
  {
    #region Private Members
    /// <summary>
    /// SHA51 key
    /// </summary>
    private readonly SHA512 _sha;

    /// <summary>
    /// SHA is finalized flag
    /// </summary>
    private bool _Finalized = false;

    #endregion

    #region Constructor


    /// <summary>
    /// Creates a new Instance
    /// </summary>
    public BinaryFileSigner()
    {
      _sha = SHA512.Create();
      _sha.Initialize();
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Add´s a file to the SHA-512 Hash
    /// </summary>
    /// <param name="inputFile"></param>
    public void AddFiletoHash(byte[] inputFile)
    {
      if (!_Finalized)
      {
        _sha.TransformBlock(inputFile, 0, inputFile.Length, null, 0);
      }
      else
      {
        throw new HashClosedException("Hash Closed");
      }
    }

    /// <summary>
    /// Returns the hash value for all added files
    /// </summary>
    /// <returns>Hash value as Byte[]</returns>
    public Byte[] GetByteHash()
    {
      if (!_Finalized)
      {
        _sha.TransformFinalBlock(new byte[0], 0, 0);
        _Finalized = true;
      }
      return _sha.Hash!;

    }

    /// <summary>
    /// Return the hash for all files
    /// </summary>
    /// <returns>Hash as string</returns>
    public string GetStringHash()
    {
      if (!_Finalized)
      {
        _sha.TransformFinalBlock(new byte[0], 0, 0);
        _Finalized = true;
      }
      return ByteArrayToString(_sha.Hash!);

    }
    #endregion

    #region Private Methods

    /// <summary>
    /// Generates a String for a Byte array
    /// </summary>
    /// <param name="array"></param>
    /// <returns>String from Byte array</returns>
    private string ByteArrayToString(byte[] array)
    {
      var output = new StringBuilder();
      for (var i = 0; i < array.Length; i++)
      {
        output.Append(array[i].ToString("X2"));
      }
      return output.ToString();
    }

    #endregion
  }
}
