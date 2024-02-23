using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

class Program
{
  static void Main()
  {
    string filePath = "./swagger-ui-bundle.js";

    // Compute SHA-256 hash
    string hash = ComputeSHA256(filePath);

    Console.WriteLine("SHA-256 hash: " + hash);
  }

  static string ComputeSHA256(string filePath)
  {
    using (var sha256 = SHA256.Create())
    {
      using (var stream = File.OpenRead(filePath))
      {
        byte[] hashBytes = sha256.ComputeHash(stream);
        return Convert.ToBase64String(hashBytes);
      }
    }
  }
}
