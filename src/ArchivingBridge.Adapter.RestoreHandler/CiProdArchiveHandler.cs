using System.Data;
using System.Diagnostics;
using System.Text;

using ArchivingBridge.Adapter.RestoreHandler.DataContracts;
using ArchivingBridge.Adapter.RestoreHandler.Logging;

using Bosch.OpCon.DataServices.Oracle;
using Oracle.ManagedDataAccess.Client;

namespace ArchivingBridge.Adapter.RestoreHandler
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

    private const string SelectMissingIdInProdArchiveTable = "SELECT * FROM {0} WHERE (ARCHIVID = :ArchiveId) " + 
                                                               "AND (top.{1} IS NULL) AND (top.RESULT_DATE IS NULL) " +
                                                               "AND top.{1} IN ({2})";

    private const string SelectMissingUpIdInProdArchiveTable = "SELECT upa.UNIQUEPART_ID, upa.RESULT_DATE FROM UNIQUEPARTS_PARSE upa " +
                                                               "LEFT OUTER JOIN {0} top ON (sys_extract_utc(upa.RESULT_DATE) = sys_extract_utc(top.RESULT_DATE)) " +
                                                               "WHERE (top.UNIQUEPART_ID IS NULL) AND (top.RESULT_DATE IS NULL)";

    #endregion Constants

    #region Private Var(s)

    private string _signature;

    private string _ixarRestorePoint;
    private string _ixarArchiveName;
    private string _tableNameUniquePartsParse;
    private string _tableNameTOpcon;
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

    ///// <summary>Gets or sets the table name unique parts parse.</summary>
    ///// <value>The table name unique parts parse.</value>
    //public string TableNameUniquePartsParse
    //{
    //  get => _tableNameUniquePartsParse;
    //  set => _tableNameUniquePartsParse = value;
    //}

    /// <summary>
    /// Gets or sets the name of the identifier column.
    /// </summary>
    /// <value>
    /// The name of the identifier column.
    /// </value>
    public string IdentifierColumnName { get; set; }

    /// <summary>Gets or sets the table name t opcon.</summary>
    /// <value>The table name t opcon.</value>
    public string TableNameTOpcon
    {
      get => _tableNameTOpcon;
      set => _tableNameTOpcon = value;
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
    /// <param name="connectionString">The connection string.</param>
    /// <param name="identifierColumnName">Name of the identifier column.</param>
    public CiProdArchiveHandler(string connectionString, string identifierColumnName)
    {
      _connectionString = connectionString;

      IdentifierColumnName = identifierColumnName;

      RestoreOptions = new RestoreOptions { MetaFileName = "Teilinfo.xml", ChecksumFileName = "checksum.txt" };
    }

    #endregion Constructor(s)

    #region Properties

    /// <summary>Gets the restore options.</summary>
    /// <value>The restore options.</value>
    public RestoreOptions RestoreOptions { get; }

    #endregion Properties

    #region Public Methods

    /// <summary>Refreshes the unique parts light table.</summary>
    /// <param name="uniquePartsData">The unique parts data.</param>
    public void RefreshUniquePartsLightTable(IEnumerable<ArchivingItem> uniquePartsData)
    {
      try
      {
        FillUniquePartsLightTable(_connectionString, uniquePartsData);

#if BulkInsertTest
        var testList = new List<ArchivingItem>();

        for (var idx = 0; idx < 50000; idx++)
          testList.Add(new ArchivingItem { UniquePartId = Guid.NewGuid().ToString(), ResultDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss zzz"), ArchiveName = $"Test{idx}.zip"});

        LogWriter.LogInstance.WriteLine($"Before Bulk Insert: {DateTime.Now:yyyy-MM-dd HH:mm:ss zzz}");
        FillUniquePartsLightTable(_connectionString, testList);
        LogWriter.LogInstance.WriteLine($"After Bulk Insert: {DateTime.Now:yyyy-MM-dd HH:mm:ss zzz}");
#endif // BulkInsertTest
      }
      catch (Exception exc)
      {
        LogWriter.LogInstance.WriteLine($"An error occured when refreshing the unique parts light table - \"{exc.Message}\".");
        throw;
      }
    }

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
          LogWriter.LogInstance.WriteLine($"An exception occured while verifying archive file with doc id \"{args.DocId}\" - \"{args.Exception}\".");
          success = false;
        };

        restoreHandler.ExecuteProductionArchiveRestore();
      }
      catch (Exception exc)
      {
        LogWriter.LogInstance.WriteLine($"An exception occured while verifying archive files - \"{exc.Message}\".");
        // OnErrorOccurred?.Invoke(this, new ErrorOccurredAventArgs<Exception>(lastDocId, ex));
        success = false;
      }

      return success;
    }

    #endregion Public Methods

    #region Protected Methods

    /// <summary>Gets the unique parts not imported result.</summary>
    /// <param name="connectionString">The connection string.</param>
    /// <param name="archivingItems">The unique parts data.</param>
    /// <returns>the unique parts not imported result set</returns>
    /// <exception cref="ArgumentNullException">connectionString</exception>
    protected DataSet GetArchivingItemsNotImportedResult(string connectionString, IEnumerable<ArchivingItem> archivingItems)
    {
      #region Check arguments

      if (connectionString == null)
        throw new ArgumentNullException("connectionString");

      if (archivingItems == null)
        throw new ArgumentNullException("archivingItems");

      #endregion Check arguments

      var inSb = new StringBuilder();

      foreach (var curArchivingItem in archivingItems)
      {
        inSb.Append($"'{curArchivingItem.Identifier}', ");
      }

      var inValueString = inSb.ToString().TrimEnd(',', ' ').Replace(";", ""); // remove trailing ", " and prevent SQL injection

      using (var conn = new OracleConnection(connectionString))
      {
        var selectStatement = String.Format(SelectMissingIdInProdArchiveTable,
          _tableNameTOpcon.Replace(";", ""), IdentifierColumnName.Replace(";", ""), inValueString);

        var cmd = (OracleCommand)OracleAPIHelper.CreateCommand(conn, selectStatement, CommandType.Text, true);
        cmd.BindByName = true;

        OracleAPIHelper.AddInParameter(cmd, ":ArchiveId", DbType.String, 0, _ixarArchiveName);

        var adapter = new OracleDataAdapter(cmd);
        var res = OracleAPIHelper.ExecuteDataSet(adapter);

        return res;
      }
    }

    /// <summary>Fills the unique parts light table.</summary>
    /// <param name="connectionString">The connection string.</param>
    /// <param name="archivingItems">The unique parts data.</param>
    /// <exception cref="ArgumentNullException">connectionString</exception>
    protected void FillUniquePartsLightTable(string connectionString, IEnumerable<ArchivingItem> archivingItems)
    {
      #region Check arguments

      if (connectionString == null)
        throw new ArgumentNullException("connectionString");

      #endregion Check arguments

      using (var conn = new OracleConnection(connectionString))
      {
        #region Empty Table UniquePartsParse

        var stopWatch = new Stopwatch();

        LogWriter.LogInstance.WriteLine($"Empty table UniqueParts_Parse.");

        stopWatch.Start();

        var deleteStatement = String.Format(DeleteFromUniquePartsLightTable, _tableNameUniquePartsParse.Replace(";", ""));

        var cmd = (OracleCommand)OracleAPIHelper.CreateCommand(conn, deleteStatement, CommandType.Text, true);
        cmd.BindByName = true;

        var adapter = new OracleDataAdapter(cmd);
        var res = OracleAPIHelper.ExecuteDataSet(adapter);
        stopWatch.Stop();

        LogWriter.LogInstance.WriteLine($"Table UniqueParts_Parse emptied within {stopWatch.Elapsed.ToString()}.");

        stopWatch.Reset();

        #endregion Empty Table UniquePartsParse

        #region Bulk Insert Into Table UniquePartsParse

        LogWriter.LogInstance.WriteLine($"Insert values into table UniqueParts_Parse.");

        stopWatch.Start();

        var insertStatement = String.Format(InsertEntryIntoUniquePartsLightTable, _tableNameUniquePartsParse.Replace(";", ""));

        cmd = (OracleCommand)OracleAPIHelper.CreateCommand(conn, insertStatement, CommandType.Text, true);
        cmd.BindByName = true;

        var uniquePartIdParam = OracleAPIHelper.AddInParameter(cmd, "UniquePartId", DbType.String, 0, DBNull.Value);
        var resultDateParam = OracleAPIHelper.AddInParameter(cmd, "ResultDate", DbType.String, 0, DBNull.Value);
        var timeFormatResultDate = OracleAPIHelper.AddInParameter(cmd, "TimeFormatResultDate", DbType.String, 0, DBNull.Value);
        var archDate = OracleAPIHelper.AddInParameter(cmd, "ArchDate", DbType.String, 0, DBNull.Value);
        var timeFormatArchDate = OracleAPIHelper.AddInParameter(cmd, "TimeFormatArchDate", DbType.String, 0, DBNull.Value);

        var archivingItemIds = new List<string>();
        var resultDates = new List<string>();
        var archDates = new List<string>();
        var timeFormats = new List<string>();

        foreach (var curArchivingItem in archivingItems)
        {
          archivingItemIds.Add(curArchivingItem.Identifier);
          resultDates.Add(curArchivingItem.ResultDate.Replace('T', ' '));
          archDates.Add(DateTime.Today.ToString("yyyy-MM-dd"));
          timeFormats.Add(_dateTimeFormat);
        }

        uniquePartIdParam.Value = archivingItemIds.ToArray();
        resultDateParam.Value = resultDates.ToArray();
        timeFormatResultDate.Value = timeFormats.ToArray();
        archDate.Value = archDates.ToArray();
        timeFormatArchDate.Value = timeFormats.ToArray();

        cmd.ArrayBindCount = archivingItemIds.Count;

        stopWatch.Stop();

        LogWriter.LogInstance.WriteLine($"Step 4: Values into table UniqueParts_Parse were inserted within {stopWatch.Elapsed.ToString()}.");

        #endregion Bulk Insert Into Table UniquePartsParse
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
        var selectStatement = String.Format(SelectProdArchiveTableContent, _tableNameTOpcon.Replace(";", ""));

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
