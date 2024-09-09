using System.Security.Cryptography;
using System.Text;
using System.Xml;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.Security
{
  public static class XmlDocumentSigner
  {
    #region Constants

    /// <summary>
    /// Byte Format
    /// </summary>
    private const string BYTE_FORMAT = "X2";

    /// <summary>
    /// XML-Node Name for Signature
    /// </summary>
    private const string XML_NODE_SIGNATURE = "SIGNATURE";

    #endregion

    #region Public Methods

    /// <summary>
    /// Generates a SHA-512 signature from the provided <see cref="XmlDocument"/>'s <see cref="XmlDocument.InnerXml"/>.
    /// </summary>
    /// <param name="document"><see cref="XmlDocument"/> to be created a signature of.</param>
    /// <returns>Returns the SHA-512 signature of the provided XML document.</returns>
    /// <exception cref="ArgumentNullException">Occurs if the provided <paramref name="document"/> is a <c>null</c> reference.</exception>
    /// <exception cref="XmlException">Occurs if the provided <paramref name="document"/>'s <see cref="XmlDocument.InnerXml"/> is <c>null</c> or empty.</exception>
    public static string Get(XmlDocument document)
    {
      if (document == null)
        throw new ArgumentNullException("document");

      //Make sure the document has a content
      if (string.IsNullOrEmpty(document.InnerXml))
        throw new XmlException("XML empty");

      //Generate a SHA-512 hash signature from the current unformatted XML text
      SHA512 sha = new SHA512Managed();
      var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(document.InnerXml));
      //Convert the signature into a human readable format (string)
      var hashCode = ByteArrayToString(hash);

      return hashCode;
    }

    /// <summary>
    /// Generates a SHA-512 hash signature from the provided <see cref="XmlDocument"/>'s <see cref="XmlDocument.InnerXml"/> 
    /// and afterwards appends the signature as a new child element to the document.
    /// </summary>
    /// <param name="document"><see cref="XmlDocument"/> to be created a signature of.</param>
    /// <returns>Returns the SHA-512 signature of the provided XML document.</returns>
    /// <exception cref="ArgumentNullException">Occurs if the provided <paramref name="document"/> is a <c>null</c> reference.</exception>
    /// <exception cref="XmlException">Occurs if the XML document does not contain a root element.</exception>
    public static string Add(ref XmlDocument document)
    {
      if (document == null)
        throw new ArgumentNullException("document");

      //Make sure there is a root XML node
      XmlNode root = document.DocumentElement!;
      if (root == null)
        throw new XmlException("No root Element");

      //Get the SHA-512 hash code for the current document
      var hashCode = Get(document);

      //Append the hash code as SIGNATURE to root node of the current XmlDocument
      XmlNode newNode = document.CreateElement(XML_NODE_SIGNATURE);
      root.AppendChild(newNode);
      //Set the SIGNATURE node's inner text to the current hash value
      newNode.InnerText = hashCode;

      return hashCode;
    }

    /// <summary>
    /// Deletes the SHA-512 hash signature from the provided <see cref="XmlDocument"/>.
    /// </summary>
    /// <param name="document"><see cref="XmlDocument"/> to delete the signature in.</param>
    /// <returns>
    /// Returns <b>true</b> when the signature could be deleted successfully; otherwise, <b>false</b>.<br/>
    /// Will also return <b>true</b> even if there was no signature or root element found in the current document.
    /// </returns>
    /// <exception cref="ArgumentNullException">Occurs if the provided <paramref name="document"/> is a <c>null</c> reference.</exception>
    public static bool Delete(ref XmlDocument document)
    {
      if (document == null)
        throw new ArgumentNullException("document");

      XmlNode node = document.DocumentElement!;
      if (node != null)
      {
        XmlNode removeNode = node.SelectSingleNode(XML_NODE_SIGNATURE)!;
        if (removeNode == null)
          return true;
        return node.RemoveChild(removeNode) != null;
      }

      return true;
    }

    /// <summary>
    /// Reads the SHA-512 hash signature from the provided <see cref="XmlDocument"/>.
    /// </summary>
    /// <param name="document"><see cref="XmlDocument"/> to read the signature from.</param>
    /// <returns>Returns the signature <see cref="string"/>; otherwise, <c>null</c>.</returns>
    /// <exception cref="ArgumentNullException">Occurs if the provided <paramref name="document"/> is a <c>null</c> reference.</exception>
    public static string Read(XmlDocument document)
    {
      if (document == null)
        throw new ArgumentNullException("document");

      XmlNode node = document.DocumentElement!;
      if (node != null)
      {
        XmlNode removeNode = node.SelectSingleNode(XML_NODE_SIGNATURE)!;
        if (removeNode != null)
          return removeNode.InnerText;
      }

      return null!;
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Converts the provided byte[] to a string.
    /// </summary>
    /// <param name="array">A byte[] array with the max. length of the int32's maximum.</param>
    /// <returns>Returns a string representing the provided byte[].</returns>
    private static string ByteArrayToString(byte[] array)
    {
      var output = new StringBuilder();
      for (var i = 0; i < array.Length; i++)
      {
        output.Append(array[i].ToString(BYTE_FORMAT));
      }
      return output.ToString();
    }

    #endregion
  }
}
