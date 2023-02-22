using System.Data;
using System.Globalization;
using System.Text;
using Microsoft.Extensions.Logging;
using Oracle.ManagedDataAccess.Client;

using Bosch.OpCon.DataServices.Oracle;

using Bosch.Nexeed.ArchivingBridge.Adapter.Shared.Model;

using Microsoft.Win32.SafeHandles;
using SimpleImpersonation;
using System.Diagnostics;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler
{
  public class CiProdArchiveHandler
  {
    #region Constants

    /// <summary>
    /// Meta Extension
    /// </summary>
    private const string META_EXTENSION = "_META.XML";

    /// <summary>
    /// XML extension .xml
    /// </summary>
    private const string EXTENSION_XML = ".XML";

    /// <summary>
    /// Zip Extension .zip
    /// </summary>
    private const string EXTENSION_ZIP = ".ZIP";

    /// <summary>
    /// XML-TAG for Archive Export
    /// </summary>
    private const string XMLTAG_ARCHIVE_EXPORT = "ARCHIVE_EXPORT";

    /// <summary>
    /// XML-TAG for Signature
    /// </summary>
    private const string XMLTAG_SIGNATURE = "SIGNATURE";

    private const string SelectProdArchiveTableContent = "SELECT * FROM {0} WHERE ((ARCHIVID = :ArchiveId) AND (rownum <= 20)) ORDER BY ARCHDATE DESC";

    private const string DeleteFromUniquePartsLightTable = "DELETE FROM {0}";

    private const string InsertEntryIntoUniquePartsLightTable = "INSERT INTO {0} (UNIQUEPART_ID, RESULT_DATE, ARCHIVE_DATE) VALUES (:UniquePartId, TO_TIMESTAMP_TZ(:ResultDate, :TimeFormatResultDate), TO_TIMESTAMP_TZ(:ArchDate, :TimeFormatArchDate))";

    // Example:
    //SELECT * FROM ERC_DATA.T_NEXEED_TEST tnx WHERE tnx.DOCID NOT IN
    //  (SELECT tnx2.DOCID FROM ERC_DATA.T_NEXEED_TEST tnx2 WHERE (tnx2.ARCHIVID = :ArchiveId) AND (tnx2.UNIQUEPART_ID, tnx2.PROGRESS_DATE) IN
    //    (('hup2', TO_TIMESTAMP_TZ('2021-11-01 09:24:01.000000 +00:00', 'YYYY-MM-DD HH24:MI:SS.FF TZH:TZM')),
    //    ('hup1', TO_TIMESTAMP_TZ('2021-11-01 09:23:04.000000 +00:00', 'YYYY-MM-DD HH24:MI:SS.FF TZH:TZM'))))
    //  AND (tnx.UNIQUEPART_ID IN ('hup2', 'hup1'))
    private const string SelectMissingIdsInProdArchiveTable = "SELECT * FROM {0} tnx WHERE tnx.DOCID NOT IN (" +
                                                             "SELECT tnx2.DOCID FROM {0} tnx2 " +
                                                              "WHERE (tnx2.ARCHIVID = :ArchiveId) " +
                                                                "AND (tnx2.{1}, tnx2.{2}) IN ({3})) " +
                                                                "AND (tnx.{1} IN ({4}))";

    // Example:
    //SELECT tnx.DOCID FROM ERC_DATA.T_NEXEED_TEST tnx WHERE (tnx.ARCHIVID = :ArchiveId) AND (tnx.UNIQUEPART_ID, tnx.PROGRESS_DATE) IN
    //   (('hup2', TO_TIMESTAMP_TZ('2021-11-01 09:24:01.000000 +00:00', 'YYYY-MM-DD HH24:MI:SS.FF TZH:TZM')),
    //   ('hup1', TO_TIMESTAMP_TZ('2021-11-01 09:23:04.000000 +00:00', 'YYYY-MM-DD HH24:MI:SS.FF TZH:TZM')))
    private const string SelectExistingIdsInProdArchiveTable = "SELECT * FROM {0} tnx " +
                                                               "WHERE (tnx.ARCHIVID = :ArchiveId) " +
                                                               "AND (tnx.{1}, tnx.{2}) IN ({3})";


    // Example: SELECT * FROM T_NEXEED_QD_CP4 tnx WHERE (tnx.ARCHIVID = :ArchiveId) AND (tnx.UNIQUEPART_ID = 'hup2') AND (sys_extract_utc(tnx.PROGRESS_DATE) = sys_extract_utc('2021-11-01 09:24:01.000000 +00:00'))
    private const string SelectExistingIdInProdArchiveTable = "SELECT * FROM {0} tnx WHERE (tnx.ARCHIVID = :ArchiveId) " +
                                                              "AND (tnx.{1} = {2}) AND (sys_extract_utc(tnx.{3}) = sys_extract_utc(({4}))";

    private const string SelectMissingUpIdInProdArchiveTable = "SELECT upa.UNIQUEPART_ID, upa.RESULT_DATE FROM UNIQUEPARTS_PARSE upa " +
                                                               "LEFT OUTER JOIN {0} top ON (sys_extract_utc(upa.RESULT_DATE) = sys_extract_utc(top.RESULT_DATE)) " +
                                                               "WHERE (top.UNIQUEPART_ID IS NULL) AND (top.RESULT_DATE IS NULL)";

    #endregion Constants

    #region Private Var(s)

    private ILogger _logger;

    private string _signature;

    private string _ixarRestorePoint;
    private string _ixarArchiveName;
    private string _tableNameUniquePartsParse;
    private string _tableNameTNexeed;
    private string _dateTimeFormat;

    private string _connectionString;

    #endregion Private Var(s)

    #region Properties

    /// <summary>Gets or sets the ixar restore point.</summary>
    /// <value>The ixar restore point.</value>
    public string IxarRestorePoint
    {
      get => _ixarRestorePoint;
      set => _ixarRestorePoint = value;
    }

    /// <summary>Gets or sets the name of the ixar archive.</summary>
    /// <value>The name of the ixar archive.</value>
    public string IxarArchiveName
    {
      get => _ixarArchiveName;
      set => _ixarArchiveName = value;
    }

    /// <summary>
    /// Gets or sets the name of the identifier column.
    /// </summary>
    /// <value>
    /// The name of the identifier column.
    /// </value>
    public string IdentifierColumnName { get; set; }

    /// <summary>
    /// Gets or sets the name of the date column.
    /// </summary>
    /// <value>
    /// The name of the date column.
    /// </value>
    public string DateColumnName { get; set; }

    /// <summary>
    /// Gets or sets the t-nexeed table name.
    /// </summary>
    /// <value>
    /// The t-nexeed table name.
    /// </value>
    public string TableNameTNexeed
    {
      get => _tableNameTNexeed;
      set => _tableNameTNexeed = value;
    }

    /// <summary>Gets or sets the date time format.</summary>
    /// <value>The date time format.</value>
    public string DateTimeFormat
    {
      get => _dateTimeFormat;
      set => _dateTimeFormat = value;
    }

    #endregion Properties

    #region Constructor(s)

    /// <summary>
    /// Initializes a new instance of the <see cref="CiProdArchiveHandler" /> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="connectionString">The connection string.</param>
    /// <param name="identifierColumnName">Name of the identifier column.</param>
    /// <param name="dateColumnName">Name of the date column.</param>
    public CiProdArchiveHandler(ILogger logger, string connectionString, string identifierColumnName, string dateColumnName)
    {
      _logger = logger;

      _connectionString = connectionString;

      IdentifierColumnName = identifierColumnName;
      DateColumnName = dateColumnName;

      RestoreOptions = new RestoreOptions { MetaFileName = "Teilinfo.xml", ChecksumFileName = "checksum.txt" };

      MountTest();
    }

    private void MountTest()
    {
      _logger.LogInformation($"Mount test started.");

      UserCredentials credentials = new UserCredentials("DE", "DHB7FE", "9wPzmD;UtWly");
      using SafeAccessTokenHandle userHandle = credentials.LogonUser(LogonType.Interactive);

      if (userHandle != null)
      {
        _logger.LogInformation($"Logon User was successful.");
      }
      else
      {
        _logger.LogInformation($"Logon User failed.");
      }

      MountNetworkDrive();

      _logger.LogInformation($"Mount test finished.");
    }

    /// <summary>
    /// Mounts network drive on linux container
    /// </summary>
    public bool MountNetworkDrive()
    {
      string dir1 = "/tmp/dir1";
      bool result = false;

      try
      {
        if (!Directory.Exists(dir1))
          Directory.CreateDirectory(dir1);

        //Replace these values with actual one
        string mountPath = dir1; // i.e. /LocalFolderName
        string sharePath = "//rb-arc-ps-q01.de.bosch.com/Opcon_test_zip";
        string username = "DE\\DHB7FE";
        string password = "9wPzmD;UtWly";

        string mkdirArgs = $"-p \"{mountPath}\"";
        string mountArgs = $"-t cifs -o username={username},password={password} {sharePath} {mountPath}";

        if (RunCommand("mkdir", mkdirArgs, out var message))
        {
          _logger.LogInformation($"Output 1: {message}");

          if (RunCommand("mount", mountArgs, out message))
          {
            _logger.LogInformation($"Output 2: {message}");

            string connectingTestingFile = $"{Guid.NewGuid()}.txt";
            string filePath = Path.Combine(mountPath, connectingTestingFile);

            _logger.LogInformation("Testing file path: " + filePath);

            File.Create(filePath);
            if (File.Exists(filePath))
            {
              File.Delete(filePath);
              result = true;
            }
            if (result)
            {
              _logger.LogInformation("Network drive mounted successfully");
            }
            else
            {
              _logger.LogError("Network drive mounting failed");
            }
          }
          else
          {
            _logger.LogError($"Error Output 2: {message}");
          }
        }
        else
        {
          _logger.LogError($"Error Output 2: {message}");
        }
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, $"Error message - {ex.Message}");
      }

      return result;
    }

    /// <summary>
    /// This method runs command on shell/bash
    /// </summary>
    /// <param name="command">Command name</param>
    /// <param name="args">Command argument</param>
    /// <param name="message">Output message</param>
    public static bool RunCommand(string command, string args, out string message)
    {
      var process = new Process()
      {
        StartInfo = new ProcessStartInfo
        {
          FileName = command,
          Arguments = args,
          RedirectStandardOutput = true,
          RedirectStandardError = true,
          UseShellExecute = false,
          CreateNoWindow = true,
        }
      };
      process.Start();
      string output = process.StandardOutput.ReadToEnd();
      string error = process.StandardError.ReadToEnd();
      process.WaitForExit();

      if (string.IsNullOrEmpty(error))
      {
        message = output;
        return true;
      }
      else
      {
        message = error;
        return false;
      }
    }

    #endregion Constructor(s)

    #region Properties

    /// <summary>Gets the restore options.</summary>
    /// <value>The restore options.</value>
    public RestoreOptions RestoreOptions { get; }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Gets the failed archiving items.
    /// </summary>
    /// <param name="archivingItems">The archiving items.</param>
    /// <param name="idColumnName">Name of the identifier column, e.g.: "UNIQUEPART_ID".</param>
    /// <returns>
    /// the failed archiving items
    /// </returns>
    public IEnumerable<ArchivingItem> GetFailedArchivingItems(IEnumerable<ArchivingItem> archivingItems, string idColumnName)
    {
      var archivingItemsList = archivingItems.ToList();

      var failedArchivingItems = GetArchivingItemsNotImported(_connectionString, archivingItemsList);
      
      return failedArchivingItems;
    }

    /// <summary>
    /// Gets the failed archiving items.
    /// </summary>
    /// <param name="archivingItems">The archiving items.</param>
    /// <param name="idColumnName">Name of the identifier column, e.g.: "UNIQUEPART_ID".</param>
    /// <returns>
    /// the failed archiving items
    /// </returns>
    public IEnumerable<ArchivingItem> GetFailedArchivingItemsLegacy(IEnumerable<ArchivingItem> archivingItems, string idColumnName)
    {
      var failedArchivingItems = new List<ArchivingItem>();

      var archivingItemsList = archivingItems.ToList();
      var res = GetArchivingItemsNotImportedResult(_connectionString, archivingItemsList);

      if ((res != null) && (res.Tables.Count > 0) && (res.Tables[0].Rows.Count > 0))
      {
        for (var index = 0; index < res.Tables[0].Rows.Count; index++)
        {
          var identifier = res.Tables[0].Rows[index][idColumnName] as string;
          //var identifier = res.Tables[0].Rows[index]["UNIQUEPART_ID"] as string;

          var foundArchivingItems = from ai in archivingItemsList
                                 where (ai.Identifier == identifier) /* && (up.ResultDateDt == resultDate) */
                                 select ai;

          var archItems = foundArchivingItems as ArchivingItem[] ?? foundArchivingItems.ToArray();
          if (archItems.Any())
            failedArchivingItems.Add(archItems.First());
        }
      }

      return failedArchivingItems;
    }

    /// <summary>Gets the last twenty document ids.</summary>
    /// <returns>the last twenty document ids</returns>
    public IEnumerable<string> GetLastTwentyDocIds()
    {
      var docIds = new List<string>();

      var res = GetIxarDbTableContent(_connectionString);

      if ((res != null) && (res.Tables.Count > 0) && (res.Tables[0]
                                                         .Rows.Count > 0))
      {
        for (var index = 0;
             index < res.Tables[0]
                        .Rows.Count;
             index++)
          docIds.Add(res.Tables[0].Rows[index]["DOCID"] as string);
      }

      return docIds;
    }

    /// <summary>Verifies the archive files.</summary>
    /// <param name="listDocId">The list document identifier.</param>
    /// <returns><c>true</c> if successfully verified; otherwise <c>false</c></returns>
    public bool VerifyArchiveFiles(IEnumerable<string> listDocId)
    {
      var success = true;

      try
      {
        var restoreHandler = new RestoreHandler(String.Empty, RestoreOptions, new List<string>(listDocId),
          _ixarRestorePoint, _ixarArchiveName);

        restoreHandler.OnErrorOccurred += (sender, args) =>
        {
          _logger.LogError($"An exception occured while verifying archive file with doc id \"{args.DocId}\" - \"{args.Exception}\".");
          success = false;
        };

        restoreHandler.ExecuteProductionArchiveRestore();
      }
      catch (Exception exc)
      {
        _logger.LogError($"An exception occured while verifying archive files - \"{exc.Message}\".");
        // OnErrorOccurred?.Invoke(this, new ErrorOccurredAventArgs<Exception>(lastDocId, ex));
        success = false;
      }

      return success;
    }

    #endregion Public Methods

    #region Protected Methods


    /// <summary>Gets the archiving items not imported successfully yet.</summary>
    /// <param name="connectionString">The connection string.</param>
    /// <param name="archivingItems">The archiving items.</param>
    /// <returns>the archiving items not imported successfully yet</returns>
    /// <exception cref="ArgumentNullException">connectionString</exception>
    protected IEnumerable<ArchivingItem> GetArchivingItemsNotImported(string connectionString,
      IEnumerable<ArchivingItem> archivingItems)
    {
      #region Check arguments

      if (connectionString == null)
        throw new ArgumentNullException("connectionString");

      if (archivingItems == null)
        throw new ArgumentNullException("archivingItems");

      #endregion Check arguments

      var importedArchivingItems = new List<ArchivingItem>();

      var archivingItemsArray = archivingItems as ArchivingItem[] ?? archivingItems.ToArray();

      var tnxInSb = new StringBuilder();

      foreach (var curArchivingItem in archivingItemsArray)
      {
        var timeStampString = curArchivingItem.IdDate.ToUniversalTime()
          .ToString("yyyy-MM-dd HH:mm:ss.000000 zzz", CultureInfo.CurrentCulture);
        tnxInSb.Append(
          $"('{curArchivingItem.Identifier}', TO_TIMESTAMP_TZ('{timeStampString}', 'YYYY-MM-DD HH24:MI:SS.FF TZH:TZM')), ");
      }

      var tnxInValueString =
        tnxInSb.ToString().TrimEnd(',', ' ').Replace(";", ""); // remove trailing ", " and prevent SQL injection

      using (var conn = new OracleConnection(connectionString))
      {
        // Example:
        //SELECT * FROM ERC_DATA.T_NEXEED_TEST tnx WHERE (tnx.ARCHIVID = :ArchiveId) AND (tnx.UNIQUEPART_ID, tnx.PROGRESS_DATE) IN
        //   (('hup2', TO_TIMESTAMP_TZ('2021-11-01 09:24:01.000000 +00:00', 'YYYY-MM-DD HH24:MI:SS.FF TZH:TZM')),
        //   ('hup1', TO_TIMESTAMP_TZ('2021-11-01 09:23:04.000000 +00:00', 'YYYY-MM-DD HH24:MI:SS.FF TZH:TZM')))
        //private const string SelectExistingIdsInProdArchiveTable = "SELECT * FROM {0} tnx " +
        //                                                           "WHERE (tnx.ARCHIVID = :ArchiveId) " +
        //                                                           "AND (tnx.{1}, tnx.{2}) IN ({3})";

        var selectStatement = String.Format(SelectExistingIdsInProdArchiveTable, _tableNameTNexeed.Replace(";", ""),
          IdentifierColumnName.Replace(";", ""), DateColumnName.Replace(";", ""), tnxInValueString);

        var cmd = (OracleCommand)OracleAPIHelper.CreateCommand(conn, selectStatement, CommandType.Text, true);
        cmd.BindByName = true;

        OracleAPIHelper.AddInParameter(cmd, ":ArchiveId", DbType.String, 0, _ixarArchiveName);

        var adapter = new OracleDataAdapter(cmd);
        var res = OracleAPIHelper.ExecuteDataSet(adapter);

        if ((res != null) && (res.Tables.Count > 0) && (res.Tables[0].Rows.Count > 0))
        {
          for (var index = 0; index < res.Tables[0].Rows.Count; index++)
          {
            var identifier = res.Tables[0].Rows[index][IdentifierColumnName] as string;

            var importedArchivingItem = new List<ArchivingItem>(from ai in archivingItemsArray
              where (ai.Identifier == identifier)
              select ai);

            if (importedArchivingItem.Count > 0)
            {
              importedArchivingItems.Add(importedArchivingItem[0]);
            }
          }
        }

        var notImportedArchivingItems = (importedArchivingItems.Count == 0) ? new List<ArchivingItem>(archivingItemsArray) : archivingItemsArray.Except(archivingItemsArray.Where(nai =>
          importedArchivingItems.Select(ai => ai.Identifier).ToList().Contains(nai.Identifier))).ToList();

        return notImportedArchivingItems;
      }
    }

    /// <summary>Gets the unique parts not imported result.</summary>
    /// <param name="connectionString">The connection string.</param>
    /// <param name="archivingItems">The unique parts data.</param>
    /// <returns>the unique parts not imported result set</returns>
    /// <exception cref="ArgumentNullException">connectionString</exception>
    protected DataSet GetArchivingItemsNotImportedResult(string connectionString,
      IEnumerable<ArchivingItem> archivingItems)
    {
      #region Check arguments

      if (connectionString == null)
        throw new ArgumentNullException("connectionString");

      if (archivingItems == null)
        throw new ArgumentNullException("archivingItems");

      #endregion Check arguments

      var tnxInSb = new StringBuilder();
      var tnx2InSb = new StringBuilder();

      foreach (var curArchivingItem in archivingItems)
      {
        tnxInSb.Append($"'{curArchivingItem.Identifier}', ");

        var timeStampString = curArchivingItem.IdDate.ToUniversalTime()
          .ToString("yyyy-MM-dd HH:mm:ss.000000 zzz", CultureInfo.CurrentCulture);
        tnx2InSb.Append(
          $"('{curArchivingItem.Identifier}', TO_TIMESTAMP_TZ('{timeStampString}', 'YYYY-MM-DD HH24:MI:SS.FF TZH:TZM')), ");
      }

      var tnxInValueString = tnxInSb.ToString().TrimEnd(',', ' ').Replace(";", ""); // remove trailing ", " and prevent SQL injection

      var tnx2InValueString =
        tnx2InSb.ToString().TrimEnd(',', ' ').Replace(";", ""); // remove trailing ", " and prevent SQL injection

      using (var conn = new OracleConnection(connectionString))
      {
        // Example:
        //SELECT * FROM ERC_DATA.T_NEXEED_TEST tnx WHERE tnx.DOCID NOT IN
        //  (SELECT tnx2.DOCID FROM ERC_DATA.T_NEXEED_TEST tnx2 WHERE (tnx2.ARCHIVID = :ArchiveId) AND (tnx2.UNIQUEPART_ID, tnx2.PROGRESS_DATE) IN
        //    (('hup2', TO_TIMESTAMP_TZ('2021-11-01 09:24:01.000000 +00:00', 'YYYY-MM-DD HH24:MI:SS.FF TZH:TZM')),
        //    ('hup1', TO_TIMESTAMP_TZ('2021-11-01 09:23:04.000000 +00:00', 'YYYY-MM-DD HH24:MI:SS.FF TZH:TZM'))))
        //  AND (tnx.UNIQUEPART_ID IN ('hup2', 'hup1'))
        //private const string SelectMissingIdInProdArchiveTable = "SELECT * FROM {0} tnx WHERE tnx.DOCID NOT IN (" +
        //                                                         "SELECT tnx2.DOCID FROM {0} tnx2 " +
        //                                                         "WHERE (tnx2.ARCHIVID = :ArchiveId) " +
        //                                                         "AND (tnx2.{1}, tnx2.{2}) IN ({3})) " +
        //                                                         "AND (tnx.{1} IN ({4}))";

        var selectStatement = String.Format(SelectMissingIdsInProdArchiveTable, _tableNameTNexeed.Replace(";", ""),
          IdentifierColumnName.Replace(";", ""), DateColumnName.Replace(";", ""), tnx2InValueString, tnxInValueString);

        var cmd = (OracleCommand)OracleAPIHelper.CreateCommand(conn, selectStatement, CommandType.Text, true);
        cmd.BindByName = true;

        OracleAPIHelper.AddInParameter(cmd, ":ArchiveId", DbType.String, 0, _ixarArchiveName);

        var adapter = new OracleDataAdapter(cmd);
        var res = OracleAPIHelper.ExecuteDataSet(adapter);

        return res;
      }
    }

    /// <summary>Gets the content of the ixar database table.</summary>
    /// <param name="connectionString">The connection string.</param>
    /// <returns>the content of the ixar database table</returns>
    /// <exception cref="ArgumentNullException">connectionString</exception>
    protected DataSet GetIxarDbTableContent(string connectionString)
    {
      #region Check arguments

      if (connectionString == null)
        throw new ArgumentNullException("connectionString");

      #endregion Check arguments

      using (var conn = new OracleConnection(connectionString))
      {
        var selectStatement = String.Format(SelectProdArchiveTableContent, _tableNameTNexeed.Replace(";", ""));

        var cmd = (OracleCommand)OracleAPIHelper.CreateCommand(conn, selectStatement, CommandType.Text, true);
        cmd.BindByName = true;

        OracleAPIHelper.AddInParameter(cmd, ":ArchiveId", DbType.String, 0, _ixarArchiveName);

        var adapter = new OracleDataAdapter(cmd);
        var res = OracleAPIHelper.ExecuteDataSet(adapter);

        return res;
      }
    }

    #endregion Protected Methods
  }

}
