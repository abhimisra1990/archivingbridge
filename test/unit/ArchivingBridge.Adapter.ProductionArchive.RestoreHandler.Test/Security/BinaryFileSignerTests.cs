using System.Reflection;
using System.Text;
using Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.Security;
using Bosch.Nexeed.ArchivingBridge.Exceptions;

namespace ArchivingBridge.Adapter.ProductionArchive.RestoreHandler.Test.Security
{
  [TestClass]
  public class BinaryFileSignerTests
  {
    private BinaryFileSigner _binaryFileSigner = null!;
    private MethodInfo _byteArrayToStringMethod = null!;

    [TestInitialize]
    public void Setup()
    {
      _binaryFileSigner = new BinaryFileSigner();

      _byteArrayToStringMethod = typeof(BinaryFileSigner).GetMethod("ByteArrayToString", BindingFlags.NonPublic | BindingFlags.Instance)!;
    }

    [TestMethod]
    public void AddFiletoHash_AddsFileCorrectly()
    {
      // Arrange
      var inputFile = Encoding.UTF8.GetBytes("TestFileContent");

      // Act
      _binaryFileSigner.AddFiletoHash(inputFile);
      var hash = _binaryFileSigner.GetByteHash();

      // Assert
      Assert.IsNotNull(hash);
    }

    [TestMethod]
    [ExpectedException(typeof(HashClosedException))]
    public void AddFiletoHash_ThrowsException_WhenHashIsFinalized()
    {
      // Arrange
      var inputFile = Encoding.UTF8.GetBytes("TestFileContent");

      // Act
      _binaryFileSigner.GetByteHash(); // Finalize the hash
      _binaryFileSigner.AddFiletoHash(inputFile); // This should throw an exception
    }

    [TestMethod]
    public void GetByteHash_ReturnsCorrectHash()
    {
      // Arrange
      var inputFile = Encoding.UTF8.GetBytes("TestFileContent");

      // Act
      _binaryFileSigner.AddFiletoHash(inputFile);
      var hash = _binaryFileSigner.GetByteHash();

      // Assert
      Assert.IsNotNull(hash);
      Assert.AreEqual(64, hash.Length); // SHA-512 hash length is 64 bytes
    }

    [TestMethod]
    public void GetStringHash_ReturnsCorrectHashString()
    {
      // Arrange
      var inputFile = Encoding.UTF8.GetBytes("TestFileContent");

      // Act
      _binaryFileSigner.AddFiletoHash(inputFile);
      var hashString = _binaryFileSigner.GetStringHash();

      // Assert
      Assert.IsNotNull(hashString);
      Assert.AreEqual(128, hashString.Length); // SHA-512 hash string length is 128 characters
    }

    [TestMethod]
    public void ByteArrayToString_ShouldConvertByteArrayToHexString()
    {
      // Arrange
      var byteArray = new byte[] { 0, 255, 16, 128 };

      // Act
      var result = (string)_byteArrayToStringMethod!.Invoke(_binaryFileSigner, new object[] { byteArray })!;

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
      var result = (string)_byteArrayToStringMethod.Invoke(_binaryFileSigner, new object[] { byteArray })!;

      // Assert
      var expected = string.Empty;
      Assert.AreEqual(expected, result);
    }
  }
}
