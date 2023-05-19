using System.Data.Common;
using System.Data;

using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.DirectDatabaseAccess
{
  /// <summary>
  /// OracleAPIHelperInternal class.
  /// Helper class that provides several methods to manage DB accessor objects like parameters, commands and data-adapters.
  /// </summary>
  public static class OracleAPIHelperInternal
  {
    private const string ANONYMOUS_BLOCK = "begin dbms_output.get_line(:1, :2); end;";
    private const string ANONYMOUS_BLOCK_MULTI = "begin dbms_output.get_lines(:1, :2); end;";
    private const int NUM_FETCHROWS = 32;
    private const string PATTERN_DATETIME = "------{0} {1}:{2}:{3}:{4}------";
    private const string PATTERN_END = "----------------END------------------------------------";
    private const string ENV_VAR_TZ = "ORA_SDTZ";
    private const string ENV_TZ_VALUE = "DB_TZ";
    private const string EX_NOSELECTCOMMAND = "The provided dataAdapter object contains no valid select-command.";
    private const string EX_DBTYPENOTSUPPORTED = "Type of the provided 'oraDbType' [ {0} ] argment is currently not supported.";

    /// <summary>
    /// Initializes the <see cref="T:Bosch.OpCon.DataServices.Oracle.OracleAPIHelperInternal" /> class.
    /// </summary>
    /// <remarks>
    /// Each time the OracleAPIHelperInternal type is initialized by default, the oracle environment variable 'ORA_SDTZ' will be checked for existence.
    /// If it hasn't already been set, it's created using the default value 'DB_TZ' (i.e. value is inherited from related database).
    /// </remarks>
    static OracleAPIHelperInternal()
    {
      OracleAPIHelperInternal.SetClientTimeZone();
      //OraEnvironmentHelper.InitializeUdtMappings();
    }

    /// <summary>
    /// Sets/creates the ORACLE client time zone environment variable "ORA_SDTZ" (if not already present).
    /// </summary>
    public static void SetClientTimeZone()
    {
      try
      {
        if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ORA_SDTZ", EnvironmentVariableTarget.Machine)))
          return;
        Environment.SetEnvironmentVariable("ORA_SDTZ", "DB_TZ", EnvironmentVariableTarget.Machine);
        Environment.SetEnvironmentVariable("ORA_SDTZ", "DB_TZ", EnvironmentVariableTarget.Process);
      }
      catch (Exception ex)
      {
      }
    }

    /// <summary>
    /// Creates a new input parameter using the provided data and adds it to the specified <see cref="T:System.Data.IDbCommand" /> object.
    /// </summary>
    /// <param name="cmd">The command object.</param>
    /// <param name="paramName">Name of the parameter to create.</param>
    /// <param name="type">The DbType of the parameter value.</param>
    /// <param name="size">The DB size of the parameter value.</param>
    /// <param name="val">The parameter value.</param>
    public static IDbDataParameter AddInParameter(
      IDbCommand cmd,
      string paramName,
      DbType type,
      int size,
      object val)
    {
      IDbDataParameter parameter = cmd.CreateParameter();
      cmd.Parameters.Add((object)parameter);
      parameter.ParameterName = paramName;
      if (val == null)
        val = (object)DBNull.Value;
      if (size > 0)
        parameter.Size = size;
      if (parameter is OracleParameter)
      {
        if (val is Array)
        {
          ((OracleParameter)parameter).CollectionType = OracleCollectionType.PLSQLAssociativeArray;
          parameter.Size = ((Array)val).Length;
        }
        switch (type)
        {
          case DbType.Binary:
            OracleAPIHelperInternal.CreateFinalBinaryParam(parameter, val);
            return parameter;
          case DbType.Boolean:
            OracleAPIHelperInternal.CreateFinalBoolParam(parameter, val);
            return parameter;
          case DbType.Guid:
            OracleAPIHelperInternal.CreateFinalGuidParam(parameter, val);
            return parameter;
          case DbType.Object:
            if (val is TimeSpan)
            {
              OracleAPIHelperInternal.CreateFinalTimeSpanParam(parameter, val);
              return parameter;
            }
            break;
          case DbType.Xml:
            OracleAPIHelperInternal.CreateFinalXmlParam(parameter, val);
            return parameter;
          case DbType.DateTime2:
            OracleAPIHelperInternal.CreateFinalTimestampParam(parameter, val);
            return parameter;
          case DbType.DateTimeOffset:
            OracleAPIHelperInternal.CreateFinalDateTimeOffsetParam(parameter, val);
            return parameter;
        }
      }
      parameter.DbType = type;
      parameter.Value = val;
      return parameter;
    }

    /// <summary>
    /// Creates a new input parameter using the provided data and adds it to the specified <see cref="T:Oracle.ManagedDataAccess.Client.OracleCommand" /> object.
    /// Used if a specific OracleDbType is needed and the System.Data.DbType is not sufficient (e.g. if NVARCHAR2 is needed)
    /// </summary>
    /// <param name="cmd">The OracleCommand object.</param>
    /// <param name="paramName">Name of the parameter to create.</param>
    /// <param name="type">The OracleDbType of the parameter value.</param>
    /// <param name="size">The DB size of the parameter value.</param>
    /// <param name="val">The parameter value.</param>
    public static IDbDataParameter AddInParameter(
      OracleCommand cmd,
      string paramName,
      OracleDbType type,
      int size,
      object val)
    {
      OracleParameter parameter = cmd.CreateParameter();
      cmd.Parameters.Add(parameter);
      if (val == null)
        val = (object)DBNull.Value;
      if (size > 0)
        parameter.Size = size;
      if (val is Array)
      {
        parameter.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
        parameter.Size = ((Array)val).Length;
      }
      parameter.ParameterName = paramName;
      parameter.OracleDbType = type;
      parameter.Value = val;
      return (IDbDataParameter)parameter;
    }

    /// <summary>
    /// Creates a new input parameter using the provided data and adds it to the specified <see cref="T:System.Data.IDbCommand" /> object
    /// in case of the provided value isn't a <c>null</c> reference or <see cref="F:System.DBNull.Value" />.
    /// </summary>
    /// <param name="cmd">The command object.</param>
    /// <param name="paramName">Name of the parameter to create.</param>
    /// <param name="type">The DbType of the parameter value.</param>
    /// <param name="size">The DB size of the parameter value.</param>
    /// <param name="val">The parameter value.</param>
    public static IDbDataParameter AddOptionalInParameter(
      IDbCommand cmd,
      string paramName,
      DbType type,
      int size,
      object val)
    {
      return val != null && val != DBNull.Value ? OracleAPIHelperInternal.AddInParameter(cmd, paramName, type, size, val) : (IDbDataParameter)null;
    }

    /// <summary>
    /// Creates a new input parameter using the provided data and adds it to the specified <see cref="T:Oracle.ManagedDataAccess.Client.OracleCommand" /> object
    /// in case of the provided value isn't a <c>null</c> reference or <see cref="F:System.DBNull.Value" />.
    /// Used if a specific OracleDbType is needed and the System.Data.DbType is not sufficient (e.g. if NVARCHAR2 is needed)
    /// </summary>
    /// <param name="cmd">The command object.</param>
    /// <param name="paramName">Name of the parameter to create.</param>
    /// <param name="type">The DbType of the parameter value.</param>
    /// <param name="size">The DB size of the parameter value.</param>
    /// <param name="val">The parameter value.</param>
    public static IDbDataParameter AddOptionalInParameter(
      OracleCommand cmd,
      string paramName,
      OracleDbType type,
      int size,
      object val)
    {
      return val != null && val != DBNull.Value ? OracleAPIHelperInternal.AddInParameter(cmd, paramName, type, size, val) : (IDbDataParameter)null;
    }

    /// <summary>
    /// Creates a new output parameter using the provided data and adds it to the specified <see cref="T:System.Data.IDbCommand" /> object.
    /// </summary>
    /// <param name="cmd">The command object.</param>
    /// <param name="paramName">Name of the parameter to create.</param>
    /// <param name="type">The DbType of the parameter value.</param>
    /// <param name="size">The DB size of the parameter value.</param>
    public static IDbDataParameter AddOutParameter(
      IDbCommand cmd,
      string paramName,
      DbType type,
      int size)
    {
      IDbDataParameter parameter = cmd.CreateParameter();
      parameter.Direction = ParameterDirection.Output;
      parameter.ParameterName = paramName;
      switch (type)
      {
        case DbType.Boolean:
          OracleAPIHelperInternal.CreateFinalBoolParam(parameter, (object)null);
          break;
        case DbType.Guid:
          OracleAPIHelperInternal.CreateFinalGuidParam(parameter, (object)null);
          break;
        case DbType.Object:
          ((OracleParameter)parameter).OracleDbType = OracleDbType.RefCursor;
          break;
        case DbType.DateTime2:
          OracleAPIHelperInternal.CreateFinalTimestampParam(parameter, (object)null);
          break;
        case DbType.DateTimeOffset:
          OracleAPIHelperInternal.CreateFinalDateTimeOffsetParam(parameter, (object)null);
          break;
        default:
          parameter.DbType = type;
          break;
      }
      if (size > 0)
        parameter.Size = size;
      cmd.Parameters.Add((object)parameter);
      return parameter;
    }

    /// <summary>
    /// Creates a new output parameter using the provided data and adds it to the specified <see cref="T:System.Data.IDbCommand" /> object.
    /// </summary>
    /// <typeparam name="T">Type of the requested parameter.</typeparam>
    /// <param name="cmd">The command object.</param>
    /// <param name="paramName">Name of the parameter to create.</param>
    /// <param name="type">The DbType of the parameter value.</param>
    /// <param name="size">The DB size of the parameter value.</param>
    /// <returns>DB parameter object that has already been added to the commands parameter list.</returns>
    public static T AddOutParameter<T>(IDbCommand cmd, string paramName, DbType type, int size) where T : IDbDataParameter
    {
      IDbDataParameter parameter = cmd.CreateParameter();
      parameter.Direction = ParameterDirection.Output;
      parameter.ParameterName = paramName;
      if (type.Equals((object)DbType.Object) && typeof(T) == typeof(OracleParameter))
        ((OracleParameter)parameter).OracleDbType = OracleDbType.RefCursor;
      else
        parameter.DbType = type;
      if (size > 0)
        parameter.Size = size;
      cmd.Parameters.Add((object)parameter);
      return (T)parameter;
    }

    /// <summary>
    /// Creates a new output parameter using the provided data and adds it to the specified <see cref="T:System.Data.IDbCommand" /> object.
    /// </summary>
    /// <typeparam name="T">Type of the requested parameter.</typeparam>
    /// <typeparam name="K">Database parameter type.</typeparam>
    /// <param name="cmd">The command object.</param>
    /// <param name="paramName">Name of the parameter to create.</param>
    /// <param name="oraDbType">The oracle database type of the parameter value.</param>
    /// <param name="size">The DB size of the parameter value.</param>
    /// <returns>
    /// DB parameter object that has already been added to the commands parameter list.
    /// </returns>
    public static T AddOutParameter<T, K>(IDbCommand cmd, string paramName, K oraDbType, int size) where T : IDbDataParameter
    {
      IDbDataParameter parameter = cmd.CreateParameter();
      parameter.Direction = ParameterDirection.Output;
      parameter.ParameterName = paramName;
      if (typeof(K) == typeof(OracleDbType))
      {
        OracleDbType oracleDbType = (OracleDbType)(object)oraDbType;
        ((OracleParameter)parameter).OracleDbType = oracleDbType;
      }
      else
      {
        if (!(typeof(K) == typeof(DbType)))
          throw new NotSupportedException(string.Format("Type of the provided 'oraDbType' [ {0} ] argment is currently not supported.", (object)oraDbType.GetType()));
        DbType dbType = (DbType)(object)oraDbType;
        parameter.DbType = dbType;
      }
      if (size > 0)
        parameter.Size = size;
      cmd.Parameters.Add((object)parameter);
      return (T)parameter;
    }

    /// <summary>
    /// Requests the value of a specific output parameter in the specified command object.
    /// </summary>
    /// <typeparam name="T">Assumed type of the DB output parameter value.</typeparam>
    /// <param name="cmd">The command object containing the requested parameter.</param>
    /// <param name="paramName">The name of the parameter.</param>
    /// <returns>
    /// Typed value of the requested parameter. If the parameter does not exist in the provided command object,
    /// the default value of the specified type will be returned.
    /// </returns>
    public static T GetDbParameterValue<T>(IDbCommand cmd, string paramName)
    {
      if (cmd == null)
        throw new ArgumentNullException(nameof(cmd));
      if (paramName == null)
        throw new ArgumentNullException(nameof(paramName));
      if (!cmd.Parameters.Contains(paramName))
        return default(T);
      IDataParameter parameter = (IDataParameter)cmd.Parameters[paramName];
      object obj = parameter.Value;
      if (parameter is OracleParameter oracleParameter)
      {
        if (oracleParameter.Status == OracleParameterStatus.NullFetched)
          return default(T);
        //if (typeof(T) == typeof(Guid))
        //  return (T)(System.ValueType)new Guid(((OracleBinary)obj).Value);
      }
      if (obj is IConvertible)
        return (T)Convert.ChangeType(obj, typeof(T));
      try
      {
        return (T)parameter.Value;
      }
      catch (Exception ex)
      {
        return default(T);
      }
    }

    /// <summary>
    /// Requests the value of a specific output parameter in the specified command object.
    /// </summary>
    /// <typeparam name="T">Assumed type of the DB output parameter value.</typeparam>
    /// <param name="cmd">The command object containing the requested parameter.</param>
    /// <param name="paramName">The name of the parameter.</param>
    /// <param name="defaultVal">The default value to return, if the parameter could not be found in the provided command object.</param>
    /// <returns>
    /// Typed value of the requested parameter. If the parameter does not exist in the command object,
    /// the provided default value will be returned.
    /// </returns>
    public static T GetDbParameterValue<T>(IDbCommand cmd, string paramName, T defaultVal)
    {
      object dbParameterValue = (object)OracleAPIHelperInternal.GetDbParameterValue<T>(cmd, paramName);
      if (cmd.Parameters.Contains(paramName))
      {
        IDbDataParameter parameter = (IDbDataParameter)cmd.Parameters[paramName];
        if (parameter.Value == null || parameter.Value == DBNull.Value)
          return defaultVal;
      }
      return (T)dbParameterValue;
    }

    /// <summary>
    /// Generates a new <see cref="T:Oracle.ManagedDataAccess.Client.OracleCommand" /> object using the provided settings.
    /// </summary>
    /// <param name="conn">The database connection object to use for the command execution.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="cmdType">Type of the command object to create.</param>
    /// <returns>A new <see cref="T:Oracle.ManagedDataAccess.Client.OracleCommand" /> object.</returns>
    public static OracleCommand CreateCommand(
      IDbConnection conn,
      string commandText,
      CommandType cmdType)
    {
      if (conn == null)
        throw new ArgumentNullException(nameof(conn));
      if (commandText == null)
        throw new ArgumentNullException(nameof(commandText));
      IDbCommand command = conn.CreateCommand();
      command.CommandText = commandText;
      command.CommandType = cmdType;
      return (OracleCommand)command;
    }

    /// <summary>
    /// Generates a new <see cref="T:Oracle.ManagedDataAccess.Client.OracleCommand" /> object using the provided settings.
    /// </summary>
    /// <param name="conn">The database connection object to use for the command execution.</param>
    /// <param name="commandText">The command text.</param>
    /// <param name="cmdType">Type of the command object to create.</param>
    /// <param name="bindByName">If set to <c>true</c> parameter-binding by name will be enabled.</param>
    /// <returns>
    /// A new <see cref="T:Oracle.ManagedDataAccess.Client.OracleCommand" /> object.
    /// </returns>
    public static OracleCommand CreateCommand(
      IDbConnection conn,
      string commandText,
      CommandType cmdType,
      bool bindByName)
    {
      if (!bindByName)
        return OracleAPIHelperInternal.CreateCommand(conn, commandText, cmdType);
      OracleCommand command = OracleAPIHelperInternal.CreateCommand(conn, commandText, cmdType);
      command.BindByName = true;
      return command;
    }

    /// <summary>
    /// Uses the provided command object (<see cref="T:System.Data.Common.DbDataAdapter" />) to fill the query results into a <see cref="T:System.Data.DataSet" />.
    /// </summary>
    /// <param name="adapter">The dataAdapter object to use for DataSet filling operation.</param>
    /// <returns>DataSet containing the query result(s).</returns>
    public static DataSet ExecuteDataSet(DbDataAdapter adapter)
    {
      DbCommand dbCommand = adapter != null ? adapter.SelectCommand : throw new ArgumentNullException(nameof(adapter));
      if (dbCommand == null)
        throw new NullReferenceException("The provided dataAdapter object contains no valid select-command.");
      using (adapter)
      {
        if (dbCommand.Connection.State != ConnectionState.Open)
          dbCommand.Connection.Open();
        DataSet dataSet = new DataSet();
        adapter.Fill(dataSet);
        return dataSet;
      }
    }

    /// <summary>
    /// Uses the provided command object (<see cref="T:System.Data.Common.DbDataAdapter" />) to fill the query results into a <see cref="T:System.Data.DataSet" />.
    /// </summary>
    /// <param name="adapter">The dataAdapter object to use for DataSet filling operation.</param>
    /// <param name="sourceData">Object containing the source data.</param>
    /// <returns>DataSet containing the query result(s).</returns>
    public static DataSet ExecuteDataSet(DbDataAdapter adapter, DataSet sourceData)
    {
      if (adapter == null)
        throw new ArgumentNullException(nameof(adapter));
      using (adapter)
      {
        DbCommand selectCommand = adapter.SelectCommand;
        if (selectCommand != null && selectCommand.Connection.State != ConnectionState.Open)
          selectCommand.Connection.Open();
        if (sourceData == null)
          sourceData = new DataSet();
        adapter.Fill(sourceData);
        return sourceData;
      }
    }

    /// <summary>
    /// fetches one single line of procedure debug information, added by means of "dbms_output.put_line" in the procedure script code
    /// and writes it to the debug console ("dbms_output.enable;" must be set within the procedure)
    /// </summary>
    /// <param name="con">oracle connection</param>
    /// <remarks>
    /// See also http://oradim.blogspot.com/2007/05/odpnet-tip-retrieving-dbmsoutput-text.html"/&gt;.
    /// </remarks>
    public static void GetDbmsOutputSingleLine(OracleConnection con)
    {
      OracleParameter oracleParameter1 = new OracleParameter(string.Empty, OracleDbType.Varchar2, 32000, (object)string.Empty, ParameterDirection.Output);
      OracleParameter oracleParameter2 = new OracleParameter(string.Empty, OracleDbType.Decimal, ParameterDirection.Output);
      OracleCommand command = con.CreateCommand();
      command.CommandText = "begin dbms_output.get_line(:1, :2); end;";
      command.CommandType = CommandType.Text;
      command.Parameters.Add(oracleParameter1);
      command.Parameters.Add(oracleParameter2);
      command.ExecuteNonQuery();
      DateTime now = DateTime.Now;
      oracleParameter1.Dispose();
      oracleParameter2.Dispose();
      command.Dispose();
    }

    /// <summary>
    /// fetches multiple lines of procedure debug information, added by means of "dbms_output.put_line" in the procedure script code
    /// and writes it to the debug console ("dbms_output.enable;" must be set within the procedure)
    /// </summary>
    /// <param name="con">oracle connection</param>
    /// <remarks>
    /// See http://oradim.blogspot.com/2007/05/odpnet-tip-retrieving-dbmsoutput-text.html for more details.
    /// </remarks>
    public static void GetDbmsOuptputMultipleLines(OracleConnection con)
    {
      DateTime now = DateTime.Now;
      OracleCommand command = con.CreateCommand();
      OracleParameter oracleParameter1 = new OracleParameter(string.Empty, OracleDbType.Varchar2, 32, (object)string.Empty, ParameterDirection.Output)
      {
        CollectionType = OracleCollectionType.PLSQLAssociativeArray,
        ArrayBindSize = new int[32]
      };
      for (int index = 0; index < 32; ++index)
        oracleParameter1.ArrayBindSize[index] = 32000;
      OracleParameter oracleParameter2 = new OracleParameter(string.Empty, OracleDbType.Decimal, (object)string.Empty, ParameterDirection.InputOutput);
      oracleParameter2.Value = (object)32;
      command.CommandText = "begin dbms_output.get_lines(:1, :2); end;";
      command.CommandType = CommandType.Text;
      command.Parameters.Add(oracleParameter1);
      command.Parameters.Add(oracleParameter2);
      command.ExecuteNonQuery();
      OracleDecimal oracleDecimal = (OracleDecimal)oracleParameter2.Value;
      for (int int32 = oracleDecimal.ToInt32(); int32 > 0; int32 = oracleDecimal.ToInt32())
      {
        int num = 0;
        while (num < int32)
          ++num;
        command.ExecuteNonQuery();
        oracleDecimal = (OracleDecimal)oracleParameter2.Value;
      }
      oracleParameter2.Dispose();
      oracleParameter1.Dispose();
      command.Dispose();
    }

    /// <summary>Releases the specified Oracle command object.</summary>
    /// <param name="cmd">The command object to release.</param>
    public static void Release(this OracleCommand cmd)
    {
      using (cmd)
      {
        try
        {
          foreach (OracleParameter parameter in (DbParameterCollection)cmd.Parameters)
          {
            if (parameter is null)
            {
              continue;
            }
            using (parameter)
            {
              if (parameter.Value != null)
              {
                ReleaseParameterBaseOnType(parameter);
                if (parameter.Value is IDisposable)
                  ((IDisposable)parameter.Value).Dispose();
                parameter.Value = (object)null;
              }
              parameter.Dispose();
            } 
          }
          cmd.Parameters.Clear();
        }
        finally
        {
          cmd.Dispose();
        }
      }
    }

    /// <summary>
    /// Dispose parameter base on its oracle type
    /// </summary>
    /// <param name="parameter">Oracle parameter to be released</param>
    private static void ReleaseParameterBaseOnType(OracleParameter parameter)
    {
      switch (parameter.OracleDbType)
      {
        case OracleDbType.Blob:
          if (parameter.Value is OracleBlob oracleBlob)
          {
            oracleBlob.Dispose();
            break;
          }

          break;
        case OracleDbType.Clob:
        case OracleDbType.NClob:
          if (parameter.Value is OracleClob oracleClob)
          {
            oracleClob.Dispose();
            break;
          }

          break;
        case OracleDbType.XmlType:
          if (parameter.Value is OracleXmlType oracleXmlType)
          {
            oracleXmlType.Dispose();
            break;
          }

          break;
      }
    }

    /// <summary>Releases the specified Oracle command object.</summary>
    /// <param name="cmd">The command object to release.</param>
    public static void DisposeParameters(this OracleCommand cmd) => cmd.Release();

    /// <summary>
    /// Evaluates and sets the final parameter value, depending if the provided source value is an array or single value.
    /// </summary>
    /// <param name="prm">The source parameter.</param>
    /// <param name="val">The essential parameter value.</param>
    private static void CreateFinalGuidParam(IDbDataParameter prm, object val)
    {
      ((OracleParameter)prm).OracleDbType = OracleDbType.Raw;
      if (val == null)
        return;
      if (val is Guid[])
      {
        Guid[] guidArray = (Guid[])val;
        List<byte[]> numArrayList = new List<byte[]>(guidArray.Length);
        foreach (Guid guid in guidArray)
          numArrayList.Add(guid.ToByteArray());
        prm.Value = (object)numArrayList.ToArray();
      }
      else
      {
        if (val == DBNull.Value)
          return;
        prm.Value = (object)((Guid)val).ToByteArray();
      }
    }

    /// <summary>
    /// Evaluates and sets the final parameter value, depending if the provided source value is an array or single value.
    /// </summary>
    /// <param name="prm">The source parameter.</param>
    /// <param name="val">The essential parameter value.</param>
    private static void CreateFinalBoolParam(IDbDataParameter prm, object val)
    {
      ((OracleParameter)prm).OracleDbType = OracleDbType.Int32;
      if (val == null)
        return;
      if (val is bool[])
      {
        bool[] flagArray = (bool[])val;
        List<int> intList = new List<int>(flagArray.Length);
        foreach (bool flag in flagArray)
          intList.Add(flag ? 1 : 0);
        prm.Value = (object)intList.ToArray();
      }
      else
      {
        if (val == DBNull.Value)
          return;
        prm.Value = (object)((bool)val ? 1 : 0);
      }
    }

    /// <summary>
    /// Evaluates and sets the final parameter value or a binary/blob parameter
    /// </summary>
    /// <param name="prm">The source parameter.</param>
    /// <param name="val">The essential parameter value.</param>
    private static void CreateFinalBinaryParam(IDbDataParameter prm, object val)
    {
      ((OracleParameter)prm).OracleDbType = OracleDbType.Blob;
      if (val is byte[])
      {
        ((OracleParameter)prm).CollectionType = OracleCollectionType.None;
        prm.Size = 0;
      }
      prm.Value = val;
    }

    /// <summary>
    /// Evaluates and sets the final parameter value, depending if the provided source value is an array or single value.
    /// </summary>
    /// <param name="prm">The source parameter.</param>
    /// <param name="val">The essential parameter value.</param>
    private static void CreateFinalDateTimeOffsetParam(IDbDataParameter prm, object val)
    {
      ((OracleParameter)prm).OracleDbType = OracleDbType.TimeStampTZ;
      if (val == null || val == DBNull.Value)
        return;
      OracleTimeStampTZ oracleTimeStampTz = !(val is DateTimeOffset dateTimeOffset) ? new OracleTimeStampTZ((DateTime)val) : new OracleTimeStampTZ(dateTimeOffset.DateTime, dateTimeOffset.Offset.ToString());
      prm.Value = (object)oracleTimeStampTz;
    }

    /// <summary>
    /// Evaluates and sets the final parameter value, depending if the provided source value is an array or single value.
    /// </summary>
    /// <param name="prm">The source parameter.</param>
    /// <param name="val">The essential parameter value.</param>
    private static void CreateFinalTimestampParam(IDbDataParameter prm, object val)
    {
      ((OracleParameter)prm).OracleDbType = OracleDbType.TimeStamp;
      if (val == null || val == DBNull.Value)
        return;
      OracleTimeStamp oracleTimeStamp = !(val is DateTimeOffset dateTimeOffset) ? new OracleTimeStamp((DateTime)val) : new OracleTimeStamp(dateTimeOffset.ToLocalTime().DateTime);
      prm.Value = (object)oracleTimeStamp;
    }

    /// <summary>
    /// Evaluates and sets the final parameter value, depending if the provided source value is an array or single value.
    /// In order that OracleDbType.IntervalDS can be used, oracle db type must be set to IntervalDS explicitly.
    /// Furthermore use Object as DbType.
    /// </summary>
    /// <param name="prm">The source parameter.</param>
    /// <param name="val">The essential parameter value.</param>
    private static void CreateFinalTimeSpanParam(IDbDataParameter prm, object val)
    {
      ((OracleParameter)prm).OracleDbType = OracleDbType.IntervalDS;
      if (val == null || val == DBNull.Value)
        return;
      prm.Value = val;
    }

    /// <summary>
    /// Evaluates and sets the final parameter value, depending if the provided source value is an array or single value.
    /// In order that OracleDbType.Clob can be used, oracle db type must be set to Clob explicitly.
    /// Furthermore use Object as DbType.
    /// </summary>
    /// <param name="prm">The source parameter.</param>
    /// <param name="val">The essential parameter value.</param>
    private static void CreateFinalXmlParam(IDbDataParameter prm, object val)
    {
      ((OracleParameter)prm).OracleDbType = OracleDbType.Clob;
      if (val == null || val == DBNull.Value)
        return;
      prm.Value = val;
    }
  }
}
