// Copyright (C) 2023 Robert Bosch Manufacturing Solutions GmbH, Germany. All rights reserved.

using Microsoft.Extensions.Logging;
using Moq;

namespace Bosch.Nexeed.ArchivingBridge.DataExport.Test;

public class TestHelpers
{
  public static string ReadJsonData(string resourceName)
  {
    var str = typeof(MetaDataValidatorTest).Assembly.GetManifestResourceStream(resourceName);
    using var reader = new StreamReader(str!);

    return reader.ReadToEnd();
  }

  public static byte[] ReadBinData(string resourceName)
  {
    var str = typeof(MetaDataValidatorTest).Assembly.GetManifestResourceStream(resourceName);
    using var reader = new MemoryStream();
    str!.CopyTo(reader);

    return reader.ToArray();
  }

  public static ILogger<T> GetLoggerMock<T>()
  {
    var lm = new Mock<ILogger<T>>();
    return lm.Object;
  }
}
