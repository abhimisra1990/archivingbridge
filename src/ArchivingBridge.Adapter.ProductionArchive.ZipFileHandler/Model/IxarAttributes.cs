using System.Globalization;
using System.Text.Json;

using Microsoft.Extensions.Logging;

using Bosch.Nexeed.ArchivingBridge.Adapter.ProductionArchive.Shared.Configuration;

using ZfhConstants = ArchivingBridge.Adapter.ZipFileHandler.Constants.Constants;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.ZipFileHandler.Model
{

  /// <summary>
  /// Class <see cref="IxarAttributes"/> implements the IXAR attributes data class.
  /// </summary>
  internal class IxarAttributes
  {
    #region Member Var(s)

    private Dictionary<string, string> _dataTypeMappings;

    private Dictionary<string, JsonElement> _dictDynamicJsonData;
    private Dictionary<string, string> _dictDynamicData;
    private readonly Dictionary<string, string> _dictConfigData;

    private ILogger _logger;

    #endregion Member Var(s)

    #region Public Properties

    /// <summary>
    /// Gets or sets the commands comp.
    /// </summary>
    /// <value>
    /// The commands comp.
    /// </value>
    public string CommandsComp { get; set; }

    /// <summary>
    /// Gets the json attributes.
    /// </summary>
    /// <value>
    /// The json attributes.
    /// </value>
    public IDictionary<string, JsonElement> JsonAttributes => _dictDynamicJsonData;

    /// <summary>
    /// Gets the dictionary dynamic data.
    /// </summary>
    /// <value>
    /// The dictionary dynamic data.
    /// </value>
    public Dictionary<string, string> Attributes => _dictDynamicData;

    /// <summary>
    /// Gets the data type mappings.
    /// </summary>
    /// <value>
    /// The data type mappings.
    /// </value>
    public IDictionary<string, string> DataTypeMappings => _dataTypeMappings;

    #endregion Public Properties

    #region Constructor(s)

    /// <summary>
    /// Initializes a new instance of the <see cref="IxarAttributes" /> class.
    /// </summary>
    /// <param name="prodArchiveConfig">the production archive configuration</param>
    /// <param name="logger">The logger.</param>
    public IxarAttributes(ProdArchiveConfig prodArchiveConfig, ILogger logger)
    {
      _dataTypeMappings = new Dictionary<string, string>();
      _dictDynamicJsonData = new Dictionary<string, JsonElement>();
      _dictDynamicData = new Dictionary<string, string>();
      _dictConfigData = new Dictionary<string, string>();

      FillConfigDataFromModuleConfig(prodArchiveConfig);

      //FillConfigDataForTesting();
      _logger = logger;
    }

    /// <summary>Initializes a new instance of the <see cref="IxarAttributes"/> class.</summary>
    /// <param name="dictConfigData">The dictionary configuration data.</param>
    public IxarAttributes(Dictionary<string, string> dictConfigData)
    {
      _dictDynamicData = new Dictionary<string, string>();
      _dictConfigData = dictConfigData;
    }

    #endregion Constructor(s)

    #region Public Methods

    /// <summary>
    /// Clears the dynamic json data.
    /// </summary>
    public void ClearDynamicJsonData()
    {
      _dictDynamicJsonData.Clear();
    }

    /// <summary>Clears the dynamic attributes data.</summary>
    public void ClearDynamicData()
    {
      _dictDynamicData = new Dictionary<string, string>();
    }

    /// <summary>
    /// Adds the json attribute.
    /// </summary>
    /// <param name="attributeName">Name of the attribute.</param>
    /// <param name="jsonElement">The json element.</param>
    public void AddJsonAttribute(string attributeName, JsonElement jsonElement)
    {
      _dictDynamicJsonData.Add(attributeName.ToUpper(CultureInfo.CurrentCulture), jsonElement);
    }

    /// <summary>Adds the attribute.</summary>
    /// <param name="attributeName">Name of the attribute.</param>
    /// <param name="attributeValue">The attribute value.</param>
    public void AddAttribute(string attributeName, string attributeValue)
    {
      _dictDynamicData.Add(attributeName.ToUpper(CultureInfo.CurrentCulture), attributeValue);
    }

    /// <summary>Gets the settings.</summary>
    /// <param name="settingsName">Name of the settings.</param>
    /// <returns>the settings value</returns>
    public string GetSettings(string settingsName)
    {
      return _dictConfigData[settingsName];
    }

    /// <summary>Gets the attribute.</summary>
    /// <param name="attributeName">Name of the attribute.</param>
    /// <returns>the attribute value</returns>
    public string GetAttribute(string attributeName)
    {
      return _dictDynamicData[attributeName];
    }

    #endregion Public Methods


    #region Private Methods

    /// <summary>
    /// Fills the configuration data from module configuration.
    /// </summary>
    /// <param name="prodArchiveConfig">The product archive configuration.</param>
    private void FillConfigDataFromModuleConfig(ProdArchiveConfig prodArchiveConfig)
    {
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxattrDbAccessTableName, prodArchiveConfig.IxAttrib.AccessTableNamePattern);
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxattrDbTableName, prodArchiveConfig.IxAttrib.TableNamePattern);
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxattrDocformat, prodArchiveConfig.IxAttrib.DocumentFormat);
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxattrArchdate, prodArchiveConfig.IxAttrib.ArchivingDateExpression);
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxattrDocid, prodArchiveConfig.IxAttrib.DocIdType);
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxattrArchivid, prodArchiveConfig.IxAttrib.ArchiveIdType);
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxattrDatetimeformat, prodArchiveConfig.IxAttrib.DateTimeFormat);

      if (DateTime.TryParse(prodArchiveConfig.Export.ExportTimeout, out var exportTimeout))
      {
        var exportTimeoutMinutes = (int)(exportTimeout - exportTimeout.Date).TotalMinutes;
        _dictConfigData.Add(ZfhConstants.SettingsKeyIxarCiProdArchiveTimeOutMinutes, exportTimeoutMinutes.ToString());
      }
      else
      {
        _logger.LogWarning($"Configuration parameter \"Export.ExportTimeout\" has an invalid date time value: \"{prodArchiveConfig.Export.ExportTimeout}\".");
      }

      _dictConfigData.Add(ZfhConstants.SettingsKeyIxarRestorePoint, prodArchiveConfig.Import.Datasource.Url);
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxarArchiveName, prodArchiveConfig.ArchiveId);
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxarConnectionString, prodArchiveConfig.Export.TargetDbConnectionString);
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxarIdentifierPropertyName, prodArchiveConfig.Export.UniqueIdentifierPropertyName);
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxarIdentifierColumnName, prodArchiveConfig.Export.UniqueIdentifierColumnName);
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxarDatePropertyName, prodArchiveConfig.Export.UniqueDatePropertyName);
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxarDateColumnName, prodArchiveConfig.Export.UniqueDateColumnName);

      foreach (var curDataType in prodArchiveConfig.DataTypes)
      {
        _dataTypeMappings.Add(curDataType.Key.ToUpper(CultureInfo.CurrentCulture), curDataType.Value);
      }

      _dictConfigData.Add(ZfhConstants.SettingsKeyCommandsDoctype, prodArchiveConfig.Commmands.DocType);
      _dictConfigData.Add(ZfhConstants.SettingsKeyCommandsArchivid, prodArchiveConfig.Commmands.ArchiveId);

      _dictConfigData.Add(ZfhConstants.SettingsKeyModuleCiInputShare, prodArchiveConfig.Export.CiInputShare);
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxarTempDir, prodArchiveConfig.Export.TempDataPath);
      _dictConfigData.Add(ZfhConstants.BundleSize, prodArchiveConfig.Export.MaxBundleSize.ToString());
      _dictConfigData.Add(ZfhConstants.BundleProductPrefix, prodArchiveConfig.IxAttrib.TableNamePattern);
    }

    private void FillConfigDataForTesting()
    {
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxattrDbAccessTableName, "ERC_DATA.T_NEXEED_TEST");
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxattrDbTableName, "T_NEXEED_TEST");
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxattrDocformat, "application/x-zip-compressed");
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxattrArchdate, "to_date(sysdate)");
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxattrDocid, "%s");
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxattrArchivid, "%s");
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxattrDatetimeformat, "YYYY-MM-DD HH24:MI:SS.FF TZH:TZM");

      _dictConfigData.Add(ZfhConstants.SettingsKeyIxarCiProdArchiveTimeOutMinutes, "2880");
      //_dictConfigData.Add(SettingsKeyIxarVerifyArchiveFiles, "true");
      //_dictConfigData.Add(SettingsKeyIxarExportSystemKey, "Export1");
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxarRestorePoint, "http://RB-ARC-AS-Q01.de.bosch.com:8080/archive?get&amp;pVersion=0045&amp;contRep={0}&amp;docId={1}");
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxarArchiveName, "ZM");
      //_dictConfigData.Add(SettingsKeyIxarTableNameUniquePartsParse, "UNIQUEPARTS_PARSE");
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxarConnectionString, "Data Source=rb0orarac35.de.bosch.com:38000/asb1273_RB0ORARAC35.DE.BOSCH.COM;Persist Security Info=True;User Id=T_NEXEED_TEST_USER;Password=ke4w_9w2g4;Enlist=true;HA events=true;Min Pool Size=10;Decr Pool Size=3;Connection Lifetime=180;Connection Timeout=60;Validate Connection=true");
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxarIdentifierPropertyName, "uniquepart_id");
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxarIdentifierColumnName, "UNIQUEPART_ID");
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxarDatePropertyName, "progress_date");
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxarDateColumnName, "PROGRESS_DATE");
      _dictConfigData.Add(ZfhConstants.SettingsKeyIxarTempDir, @"C:\Temp\ArchivingBridgeTest\WorkingTmpDir");

      _dictConfigData.Add(ZfhConstants.SettingsKeyCommandsDoctype, "application/x-zip-compressed");
      //_dictConfigData.Add(SettingsKeyCommandsRetentionPeriod, ""); <-- Should not be used as it limits the time an archive document is available in prod. archive.
      _dictConfigData.Add(ZfhConstants.SettingsKeyCommandsArchivid, "ZM");

      _dictConfigData.Add(ZfhConstants.SettingsKeyModuleSource, @"C:\Temp\ArchivingBridgeTest\Source");
      _dictConfigData.Add(ZfhConstants.SettingsKeyModuleSourceCache, @"C:\Temp\ArchivingBridgeTest\SourceCache");
      _dictConfigData.Add(ZfhConstants.SettingsKeyModuleDestination, @"C:\Temp\ArchivingBridgeTest\Destination");
      _dictConfigData.Add(ZfhConstants.SettingsKeyModuleDestinationRawdataSuccessful, @"C:\Temp\ArchivingBridgeTest\Result\successful");
      _dictConfigData.Add(ZfhConstants.SettingsKeyModuleDestinationRawdataFailed, @"C:\Temp\ArchivingBridgeTest\Result\failed");
      _dictConfigData.Add(ZfhConstants.SettingsKeyModuleCiInputShare, @"\\rb-arc-ps-q01.de.bosch.com\Opcon_test_zip");

      //_dictConfigData.Add(SettingsKeyModuleCiInputShare, @"C:\Temp\ArchivingBridgeTest\CiInputShare");

      _dictConfigData.Add(ZfhConstants.BundleSize, "5000");
      _dictConfigData.Add(ZfhConstants.BundleProductPrefix, "Qd_FeP_Cp4");
    }

    #endregion Private Methods
  }
}
