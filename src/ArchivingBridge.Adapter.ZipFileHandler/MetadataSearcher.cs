#region Using Directives

using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Xml;

#endregion Using Directives

namespace ArchivingBridge.Adapter.ZipFileHandler
{
  /// <summary>
  /// Class <see cref="QualityDataSearcher"/> implements a searcher class for quality data.
  /// </summary>
  public class MetadataSearcher
  {
    #region Constants

    private const string SettingsKeyQualityDataDirectory = "QualityDataDirectory.Source";
    private const string SettingsKeyResultsDirectory = "Results.Directory";
    private const string SettingsKeyResultsNamePrefix = "Results.NamePrefix";

    private const string TestFName = "QdsTestFile1.tst";

    #endregion Constants

    #region Private Var(s)

    private readonly string _configFileNameSearch;

    private long _countArchives;
    private Stopwatch _stopWatch;
    private static string _qualityDataDirectory = string.Empty;

    private readonly InternalLogWriter _printer;
    private List<string> _resultsDirectories;

    #endregion Private Var(s)

    /// <summary>
    /// Gets the log writer.
    /// </summary>
    /// <value>
    /// The log writer.
    /// </value>
    internal InternalLogWriter InternalLogWriter => InternalLogWriter.LogInstance;

    /// <summary>
    /// Gets the log printer.
    /// </summary>
    /// <value>
    /// The log printer.
    /// </value>
    internal InternalLogWriter LogPrinter => _printer;

    #region Constructor(s)

    /// <summary>Initializes a new instance of the <see cref="MetadataSearcher"/> class.</summary>
    /// <param name="dictConfigData">The dictionary configuration data.</param>
    /// <param name="configFileNameSearch">The config file name search.</param>
    /// <exception cref="ArgumentException"></exception>
    public MetadataSearcher(Dictionary<string, string> dictConfigData, string configFileNameSearch)
    {
      InternalLogWriter.LogInstance.WriteLine();
      InternalLogWriter.LogInstance.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss zzz"));

      _qualityDataDirectory = dictConfigData[SettingsKeyQualityDataDirectory];
      if (!Directory.Exists(_qualityDataDirectory))
        throw new ArgumentException($"The directory {_qualityDataDirectory} for the key QualityDataDirectory.Source does not exist.");

      //if (new List<string>(Directory.EnumerateFiles(_qualityDataDirectory)).Count == 0)
      //  throw new ArgumentException($"The directory {_qualityDataDirectory} for the key QualityDataDirectory.Source is empty.");

      var keyResultsDirectory = dictConfigData[SettingsKeyResultsDirectory];
      if (!Directory.Exists(keyResultsDirectory))
        throw new ArgumentException($"The directory {keyResultsDirectory} for the key {SettingsKeyResultsDirectory} does not exist!");

      if (!CanWriteToPath(keyResultsDirectory))
        throw new ArgumentException($"The directory {keyResultsDirectory} for the key {SettingsKeyResultsDirectory} does not allow write access.");

      _configFileNameSearch = configFileNameSearch;

      _printer = new InternalLogWriter(false);
      _printer.SetLogFilePath(dictConfigData[SettingsKeyResultsDirectory]);
      _printer.SetLogFileNamePrefix(dictConfigData[SettingsKeyResultsNamePrefix]);
      _printer.WriteLogFNameInfoToConsole("results");
      _printer.WriteLine();
      _printer.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss zzz"));
    }

    #endregion Constructor(s)

    #region Public Methods

    /// <summary>Searches the specified directory path.</summary>
    /// <param name="directoryPath">The directory path.</param>
    /// <param name="filter">The filter.</param>
    /// <returns>the search results</returns>
    public List<string> Search(string directoryPath, MetadataFilter filter)
    {
      _resultsDirectories = new List<string>();

      InternalLogWriter.LogInstance.WriteLine("Search started:");

      // Performance measurements
      var threadMeasure = new Thread(MeasureThroughput);
      _countArchives = 0;
      threadMeasure.Start();
      _stopWatch = new Stopwatch();
      _stopWatch.Start();
      //SearchRecursive(directoryPath, filter);
      _stopWatch.Stop();
      Thread.Sleep(250);
      LogMeasurement();
      _countArchives = 0;

      InternalLogWriter.LogInstance.WriteLine("Search finished.");

      return _resultsDirectories;
    }

    /// <summary>Searches this instance.</summary>
    /// <returns>the search results</returns>
    public List<string> Search()
    {
      var filter = GetQualityDataFilter();
      return Search(_qualityDataDirectory, filter);
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>Gets the quality data filter.</summary>
    /// <returns>the quality data filter</returns>
    private MetadataFilter GetQualityDataFilter()
    {
      var filter = new MetadataFilter();

      using (var reader = XmlReader.Create(_configFileNameSearch))
      {
        while (reader.ReadToFollowing("parameter"))
        {
          filter.AddFilterParameter(reader["tag"], reader["attribute"], reader["value"]);
          _printer.WriteLine($"Parameter> Tag: {reader["tag"]}; Attribute: {reader["attribute"]}; Value: {reader["value"]};");
        }
      }

      return filter;
    }

    /// <summary>Measures the throughput.</summary>
    private void MeasureThroughput()
    {
      Thread.Sleep(100);
      while (_stopWatch.IsRunning)
      {
        LogMeasurement();
        Thread.Sleep(100);
      }
    }

    /// <summary>Logs the measurement.</summary>
    private void LogMeasurement()
    {
      // Calculate throughput
      var elapsedMilliseconds = _stopWatch.ElapsedMilliseconds;
      var archivesPerTime = (_countArchives / ((double)elapsedMilliseconds / 1000));
      InternalLogWriter.LogInstance.WriteLine($"Totally {_countArchives} archives in {elapsedMilliseconds} ms. Rate: {archivesPerTime} archives/sec");
    }

    ///// <summary>Searches the recursive.</summary>
    ///// <param name="directoryPath">The directory path.</param>
    ///// <param name="filter">The filter.</param>
    //private void SearchRecursive(string directoryPath, MetadataFilter filter)
    //{
    //  var childDirectories = Directory.GetDirectories(directoryPath);
    //  foreach (var child in childDirectories)
    //  {
    //    SearchRecursive(child, filter);
    //  }

    //  var zipArchives = Directory.GetFiles(directoryPath, "*.zip");

    //  foreach (var archivePath in zipArchives)
    //  {
    //    var zipMetadata = new ZipMetadata(archivePath);
    //    if (!zipMetadata.IsSuccessfullyCreated())
    //    {
    //      zipMetadata.ZipArchive?.Dispose();
    //      InternalLogWriter.LogInstance.WriteLine($"Can not read archive {archivePath} or no xml file found in archive!");
    //    }
    //    else
    //    {
    //      ExecuteParser(filter, zipMetadata);
    //      zipMetadata.ZipArchive.Dispose();
    //    }

    //    _countArchives++;
    //  }
    //}

    /// <summary>Executes the parser.</summary>
    /// <param name="filter">The filter.</param>
    /// <param name="zipMetadata">The zip metadata.</param>
    private void ExecuteParser(MetadataFilter filter, ZipMetadata zipMetadata)
    {
      var successful = false;

      using (var reader = XmlReader.Create(zipMetadata.XmlFileEntry.Open()))
      {
        var setFilterTagsMatchedInXml = new HashSet<string>();

        int numberOfFilterTags = filter.GetTags().Count;
        while (reader.Read())
        {
          if (filter.ContainsTag(reader.Name) &&
            !setFilterTagsMatchedInXml.Contains(reader.Name) &&
            IsFilterMatched(reader, filter, reader.Name))
          {
            setFilterTagsMatchedInXml.Add(reader.Name);

            if (setFilterTagsMatchedInXml.Count == numberOfFilterTags)
            {
              successful = true;
              _resultsDirectories.Add(zipMetadata.ZipPath);
              _printer.WriteLine($"Archive matches filter. Name: {zipMetadata.XmlFileEntry.Name}, Path: {zipMetadata.ZipPath}");
            }
          }
        }
      }

      if (successful)
        ExtractInformation(zipMetadata);
    }

    /// <summary>Extracts the information.</summary>
    /// <param name="zipMetadata">The zip metadata.</param>
    /// <returns><c>true</c> if successful; otherwise <c>false</c>.</returns>
    private bool ExtractInformation(ZipMetadata zipMetadata)
    {
      var extractFields = GetExtractFields();

      using (var reader = XmlReader.Create(zipMetadata.XmlFileEntry.Open()))
      {
        foreach (var tagFilter in extractFields)
        {
          var tagExists = reader.ReadToFollowing(tagFilter.Key);
          if (!tagExists)
          {
            _printer.WriteLine($"Extraction Failed! Tag {tagFilter.Key} does not exist in {zipMetadata.ZipPath}");
            return false;
          }

          foreach (var attributeName in tagFilter.Value)
            _printer.WriteLine($"Attribute: {attributeName}, Value: {reader[attributeName]}");
        }
      }

      return true;
    }

    /// <summary>Gets the extract fields.</summary>
    /// <returns>the extract fields</returns>
    private Dictionary<string, List<string>> GetExtractFields()
    {
      var extractFields = new Dictionary<string, List<string>>
      {
        {"OPCON_DATA", new List<string>()}, {"UNIQUEPART_DATA", new List<string>()}
      };

      extractFields["OPCON_DATA"].Add("PLANT");
      extractFields["OPCON_DATA"].Add("PRODUCT");
      extractFields["UNIQUEPART_DATA"].Add("UNIQUEPART_ID");
      extractFields["UNIQUEPART_DATA"].Add("TYPE_NUMBER");
      extractFields["UNIQUEPART_DATA"].Add("RESULT_DATE_UTC");
      extractFields["UNIQUEPART_DATA"].Add("PACKAGE_ID");
      extractFields["UNIQUEPART_DATA"].Add("LINE");

      return extractFields;
    }

    /// <summary>
    /// Checks if all filter conditions of a tag are fulfilled.
    /// </summary>
    /// <param name="reader"></param>
    /// <param name="filter"></param>
    /// <param name="tag"></param>
    /// <returns>True if all conditions are fulfilled.</returns>
    private static bool IsFilterMatched(XmlReader reader, MetadataFilter filter, string tag)
    {
      foreach (string attribute in filter.GetAttributes(tag))
      {
        var attributeValue = reader[attribute];
        if (attributeValue == null)
          return false;

        var expectedAttributeValues = filter.GetAttributeValues(tag, attribute);

        foreach (string expectedAttributeValue in expectedAttributeValues)
        {
          if (!Regex.IsMatch(attributeValue, expectedAttributeValue))
            return false;
        }
      }
      return true;
    }

    /// <summary>Determines whether this instance can write to specified path.</summary>
    /// <param name="path">The path.</param>
    /// <returns>
    ///   <c>true</c> if this instance can write to specified path; otherwise, <c>false</c>.</returns>
    private bool CanWriteToPath(string path)
    {
      var filePath = Path.Combine(path, TestFName);

      try
      {
        var streamWriter = File.CreateText(filePath);
        streamWriter.WriteLine("Test");
        streamWriter.Flush();
        streamWriter.Close();

        Thread.Sleep(500);
      }
      catch (Exception exc)
      {
        return false;
      }

      for (var idx = 0; File.Exists(filePath) && (idx < 4); idx++)
      {
        File.Delete(filePath);

        Thread.Sleep(500);
      }

      return true;
    }
  }

  #endregion Private Methods
}
