namespace Fanex.Data
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Common;
    using System.Threading;
    using System.Threading.Tasks;

    public interface IObjectDb : IDisposable
    {
        #region Properties

        IDbSetting DbSetting { get; }

        string SettingKey { get; }

        int CommandTimeout { get; }

        #endregion Properties

        #region Connection and Command

        DbConnection CreateDbConnection();

        DbCommand CreateDbCommand();

        IObjectDb UseStream();

        #endregion Connection and Command

        #region In/Out Parameter

        IObjectDb AssignParamValues(IDictionary parameterSet);

        IObjectDb SetParameterValue(string parameterName, object value);

        IObjectDb SetParameterValues(object[] values);

        object GetParameterValue(string name);

        Hashtable GetOutputParams();

        DbParameter[] GetAddedParameters();

        #endregion In/Out Parameter

        #region ADO.Net Extensions

        DataSet ExecuteDataSet(object parameterSet = default, DbTransaction transaction = default);

        Task<DataSet> ExecuteDataSetAsync(
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default);

        int ExecuteNonQuery(object parameterSet = default, DbTransaction transaction = default);

        Task<int> ExecuteNonQueryAsync(
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default);

        IDataReader ExecuteReader(object parameterSet = default, DbTransaction transaction = default);

        Task<IDataReader> ExecuteReaderAsync(
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default);

        object ExecuteScalar(object parameterSet = default, DbTransaction transaction = default);

        Task<object> ExecuteScalarAsync(
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default);

        #endregion ADO.Net Extensions

        #region Query

        IEnumerable<TReturn> Query<TReturn>(object parameterSet = default, DbTransaction transaction = default);

        IEnumerable<TReturn> Query<TFirst, TSecond, TReturn>(
            Func<TFirst, TSecond, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default);

        IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TReturn>(
            Func<TFirst, TSecond, TThird, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default);

        IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TFourth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default);

        IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TFourth, TFifth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default);

        IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default);

        IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default);

        IEnumerable<TReturn> Query<TReturn>(
            Type[] types,
            Func<object[], TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default);

        Task<IEnumerable<TReturn>> QueryAsync<TReturn>(
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default);

        Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TReturn>(
            Func<TFirst, TSecond, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default);

        Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TReturn>(
            Func<TFirst, TSecond, TThird, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default);

        Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default);

        Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TFifth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default);

        Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default);

        Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default);

        Task<IEnumerable<TReturn>> QueryAsync<TReturn>(
            Type[] types,
            Func<object[], TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default);

        #endregion Query

        #region QueryMultiple

        IMultiResultReader QueryMultiple(object parameterSet = default, DbTransaction transaction = default);

        Task<IMultiResultReader> QueryMultipleAsync(
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default);

        #endregion QueryMultiple

        #region QueryEntity

        TReturn QueryEntity<TReturn>(object parameterSet = default, DbTransaction transaction = default);

        TReturn QueryEntity<TFirst, TSecond, TReturn>(
            Func<TFirst, TSecond, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default);

        TReturn QueryEntity<TFirst, TSecond, TThird, TReturn>(
            Func<TFirst, TSecond, TThird, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default);

        TReturn QueryEntity<TFirst, TSecond, TThird, TFourth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default);

        TReturn QueryEntity<TFirst, TSecond, TThird, TFourth, TFifth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default);

        TReturn QueryEntity<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default);

        TReturn QueryEntity<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default);

        Task<TReturn> QueryEntityAsync<TReturn>(
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default);

        Task<TReturn> QueryEntityAsync<TFirst, TSecond, TReturn>(
            Func<TFirst, TSecond, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default);

        Task<TReturn> QueryEntityAsync<TFirst, TSecond, TThird, TReturn>(
            Func<TFirst, TSecond, TThird, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default);

        Task<TReturn> QueryEntityAsync<TFirst, TSecond, TThird, TFourth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default);

        Task<TReturn> QueryEntityAsync<TFirst, TSecond, TThird, TFourth, TFifth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default);

        Task<TReturn> QueryEntityAsync<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default);

        Task<TReturn> QueryEntityAsync<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default);

        #endregion QueryEntity

        #region Reset

        IObjectDb Reset();

        #endregion Reset
    }
}