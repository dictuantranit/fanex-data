namespace Fanex.Data
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Common;
    using System.Threading.Tasks;

    public interface IStoredProcedureRunner
    {
        #region Properties

        string ConnectionAlias { get; }

        string ConnectionString { get; }

        int ParameterIndexShift { get; }

        bool OptionalParameterSupported { get; }

        #endregion Properties

        #region Connection

        DbConnection CreateConnection();

        #endregion Connection

        #region Command

        DbCommand GetStoredProcedureCommand(string storedProcedureName);

        DbCommandDefinition CreateDbCommandDefinition(
            string storedProcedureName,
            int commandTimeout,
            bool ignoreRedundantParameters);

        DbCommandDefinition CreateDbCommandDefinition(
            string storedProcedureName,
            int commandTimeout,
            bool ignoreRedundantParameters,
            IDictionary<string, string> columnMaps);

        #endregion Command

        #region Parameter

        DbParameter CreateParameter();

        #endregion Parameter

        #region Derive Parameter Definitions

        Dictionary<string, DbParameterDefinition> DeriveParameterDefinitions(string storedProcedureName);

        #endregion Derive Parameter Definitions

        #region Execute DataSet

        DataSet ExecuteDataSet(DbCommandDefinition commandDefinition);

        Task<DataSet> ExecuteDataSetAsync(DbCommandDefinition commandDefinition);

        #endregion Execute DataSet

        #region Execute NonQuery

        int ExecuteNonQuery(DbCommandDefinition commandDefinition);

        Task<int> ExecuteNonQueryAsync(DbCommandDefinition commandDefinition);

        #endregion Execute NonQuery

        #region Execute Reader

        IDataReader ExecuteReader(DbCommandDefinition commandDefinition);

        Task<IDataReader> ExecuteReaderAsync(DbCommandDefinition commandDefinition);

        #endregion Execute Reader

        #region Execute Scalar

        object ExecuteScalar(DbCommandDefinition commandDefinition);

        Task<object> ExecuteScalarAsync(DbCommandDefinition commandDefinition);

        #endregion Execute Scalar

        #region Query Multiple

        CustomMapGridReader QueryMultiple(DbCommandDefinition commandDefinition);

        Task<CustomMapGridReader> QueryMultipleAsync(DbCommandDefinition commandDefinition);

        #endregion Query Multiple

        #region Query

        IEnumerable<TReturn> Query<TReturn>(DbCommandDefinition commandDefinition);

        Task<IEnumerable<TReturn>> QueryAsync<TReturn>(DbCommandDefinition commandDefinition);

        IEnumerable<TReturn> Query<TFirst, TSecond, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TReturn> mapFunc,
            string splitOn);

        Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TReturn> mapFunc,
            string splitOn);

        IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TThird, TReturn> mapFunc,
            string splitOn);

        Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TThird, TReturn> mapFunc,
            string splitOn);

        IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TFourth, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TThird, TFourth, TReturn> mapFunc,
            string splitOn);

        Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TThird, TFourth, TReturn> mapFunc,
            string splitOn);

        IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TFourth, TFifth, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TReturn> mapFunc,
            string splitOn);

        Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TFifth, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TReturn> mapFunc,
            string splitOn);

        IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn> mapFunc,
            string splitOn);

        Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn> mapFunc,
            string splitOn);

        IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn> mapFunc,
            string splitOn);

        Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(
            DbCommandDefinition commandDefinition,
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn> mapFunc,
            string splitOn);

        IEnumerable<TReturn> Query<TReturn>(
            DbCommandDefinition commandDefinition,
            Type[] types,
            Func<object[], TReturn> mapFunc,
            string splitOn);

        Task<IEnumerable<TReturn>> QueryAsync<TReturn>(
            DbCommandDefinition commandDefinition,
            Type[] types,
            Func<object[], TReturn> mapFunc,
            string splitOn);

        #endregion Query
    }
}