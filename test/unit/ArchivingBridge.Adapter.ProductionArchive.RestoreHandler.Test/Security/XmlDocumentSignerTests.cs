using System.Reflection;
using System.Xml;
using Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.Security;

namespace ArchivingBridge.Adapter.ProductionArchive.RestoreHandler.Test.Security
{
  [TestClass]
  public class XmlDocumentSignerTests
  {
    private XmlDocument _document = null!;
    private MethodInfo _byteArrayToStringMethod = null!;

    [TestInitialize]
    public void Setup()
    {
      _document = new XmlDocument();
      _document.LoadXml("<root><test>data</test></root>");
      _byteArrayToStringMethod = typeof(XmlDocumentSigner).GetMethod("ByteArrayToString", BindingFlags.NonPublic | BindingFlags.Static)!;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Get_ShouldThrowArgumentNullException_WhenDocumentIsNull()
    {
      // Act
      XmlDocumentSigner.Get(null!);
    }

    [TestMethod]
    [ExpectedException(typeof(XmlException))]
    public void Get_ShouldThrowXmlException_WhenDocumentIsEmpty()
    {
      // Arrange
      var emptyDocument = new XmlDocument();

      // Act
      XmlDocumentSigner.Get(emptyDocument);
    }

    [TestMethod]
    public void Get_ShouldReturnSignature_WhenDocumentIsValid()
    {
      // Act
      var signature = XmlDocumentSigner.Get(_document);

      // Assert
      Assert.IsNotNull(signature);
      Assert.AreEqual(128, signature.Length); // SHA-512 hash length in hex
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Add_ShouldThrowArgumentNullException_WhenDocumentIsNull()
    {
      // Arrange
      XmlDocument nullDocument = null!;

      // Act
      XmlDocumentSigner.Add(ref nullDocument);
    }

    [TestMethod]
    [ExpectedException(typeof(XmlException))]
    public void Add_ShouldThrowXmlException_WhenDocumentHasNoRoot()
    {
      // Arrange
      var noRootDocument = new XmlDocument();

      // Act
      XmlDocumentSigner.Add(ref noRootDocument);
    }

    [TestMethod]
    public void Add_ShouldAddSignature_WhenDocumentIsValid()
    {
      // Act
      var signature = XmlDocumentSigner.Add(ref _document);

      // Assert
      Assert.IsNotNull(signature);
      Assert.AreEqual(128, signature.Length); // SHA-512 hash length in hex
      var signatureNode = _document?.DocumentElement?.SelectSingleNode("SIGNATURE");
      Assert.IsNotNull(signatureNode);
      Assert.AreEqual(signature, signatureNode.InnerText);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Delete_ShouldThrowArgumentNullException_WhenDocumentIsNull()
    {
      // Arrange
      XmlDocument nullDocument = null!;

      // Act
      XmlDocumentSigner.Delete(ref nullDocument);
    }

    [TestMethod]
    public void Delete_ShouldReturnTrue_WhenDocumentHasNoSignature()
    {
      // Act
      var result = XmlDocumentSigner.Delete(ref _document);

      // Assert
      Assert.IsTrue(result);
    }

    [TestMethod]
    public void Delete_ShouldRemoveSignature_WhenDocumentHasSignature()
    {
      // Arrange
      XmlDocumentSigner.Add(ref _document);

      // Act
      var result = XmlDocumentSigner.Delete(ref _document);

      // Assert
      Assert.IsTrue(result);
      var signatureNode = _document?.DocumentElement?.SelectSingleNode("SIGNATURE");
      Assert.IsNull(signatureNode);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Read_ShouldThrowArgumentNullException_WhenDocumentIsNull()
    {
      // Act
      XmlDocumentSigner.Read(null!);
    }

    [TestMethod]
    public void Read_ShouldReturnNull_WhenDocumentHasNoSignature()
    {
      // Act
      var signature = XmlDocumentSigner.Read(_document);

      // Assert
      Assert.IsNull(signature);
    }

    [TestMethod]
    public void Read_ShouldReturnSignature_WhenDocumentHasSignature()
    {
      // Arrange
      var expectedSignature = XmlDocumentSigner.Add(ref _document);

      // Act
      var signature = XmlDocumentSigner.Read(_document);

      // Assert
      Assert.IsNotNull(signature);
      Assert.AreEqual(expectedSignature, signature);
    }

    [TestMethod]
    public void ByteArrayToString_ShouldConvertByteArrayToHexString()
    {
      // Arrange
      var byteArray = new byte[] { 0, 255, 16, 128 };

      // Act
      var result = (string)_byteArrayToStringMethod!.Invoke(null, new object[] { byteArray })!;

      // Assert
      var expected = "00FF1080";
      Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void ByteArrayToString_EmptyArray_ShouldReturnEmptyString()
    {
      // Arrange
      var byteArray = new byte[0];

      // Act
      var result = (string)_byteArrayToStringMethod.Invoke(null, new object[] { byteArray })!;

      // Assert
      var expected = string.Empty;
      Assert.AreEqual(expected, result);
    }
  }
}
