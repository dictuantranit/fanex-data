namespace Fanex.Data
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Common;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Fanex.Data.Extensions;

    public class ObjectDb : IObjectDb
    {
        #region Fields and Constructors

        public const int DefaultCommandTimeout = 120;

        private DbCommandDefinition _commandDefinition;

        protected ObjectDb()
        {
        }

        protected ObjectDb(string key, int? commandTimeout)
        {
            var settingProvider = DbSettingProviderManager.GetCurrentDbSettingProvider();

            IgnoreRedundantParameters = settingProvider.IgnoreRedundantParameters;
            SettingKey = key;
            DbSetting = settingProvider.GetSetting(key);
            CommandTimeout = commandTimeout ?? DbSetting.CommandTimeout ?? DefaultCommandTimeout;
        }

        #endregion Fields and Constructors

        #region Properties

        public IDbSetting DbSetting { get; protected set; }

        public string SettingKey { get; protected set; }

        public int CommandTimeout { get; protected set; }

        protected IStoredProcedureRunner Runner { get; set; }

        protected DbCommandDefinition CommandDefinition
        {
            get
            {
                return _commandDefinition ??= Runner.CreateDbCommandDefinition(DbSetting, CommandTimeout, IgnoreRedundantParameters);
            }

            set => _commandDefinition = value;
        }

        protected bool IgnoreRedundantParameters { get; set; }

        #endregion Properties

        #region Connection and Command

        public DbConnection CreateDbConnection()
            => Runner.CreateConnection();

        public DbCommand CreateDbCommand()
            => CommandDefinition.ToDbCommand();

        public IObjectDb UseStream()
        {
            CommandDefinition.WithBuffer(false);

            return this;
        }

        #endregion Connection and Command

        #region In/Out Parameter

        public IObjectDb AssignParamValues(IDictionary parameterSet)
        {
            try
            {
                CommandDefinition.AssignParameters(parameterSet);

                return this;
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public IObjectDb SetParameterValue(string parameterName, object value)
        {
            try
            {
                CommandDefinition.SetParameter(parameterName, value);

                return this;
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public IObjectDb SetParameterValues(object[] values)
        {
            try
            {
                CommandDefinition.SetParameterValues(values);

                return this;
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public object GetParameterValue(string name)
            => CommandDefinition.GetParameterValue(name);

        public Hashtable GetOutputParams()
            => CommandDefinition.GetOutputParameters();

        public DbParameter[] GetAddedParameters()
            => CommandDefinition.GetAddedParameters();

        #endregion In/Out Parameter

        #region ADO.Net Extensions

        public DataSet ExecuteDataSet(object parameterSet = default, DbTransaction transaction = default)
        {
            try
            {
                CommandDefinition.With(transaction).AssignParameters(parameterSet);

                return Runner.ExecuteDataSet(CommandDefinition);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<DataSet> ExecuteDataSetAsync(
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default)
        {
            try
            {
                CommandDefinition
                    .With(transaction)
                    .With(cancellationToken)
                    .AssignParameters(parameterSet);

                return await Runner.ExecuteDataSetAsync(CommandDefinition).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public int ExecuteNonQuery(object parameterSet = default, DbTransaction transaction = default)
        {
            try
            {
                CommandDefinition.With(transaction).AssignParameters(parameterSet);

                return Runner.ExecuteNonQuery(CommandDefinition);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<int> ExecuteNonQueryAsync(
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default)
        {
            try
            {
                CommandDefinition
                    .With(transaction)
                    .With(cancellationToken)
                    .AssignParameters(parameterSet);

                return await Runner.ExecuteNonQueryAsync(CommandDefinition).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public IDataReader ExecuteReader(object parameterSet = default, DbTransaction transaction = default)
        {
            try
            {
                CommandDefinition.With(transaction).AssignParameters(parameterSet);

                return Runner.ExecuteReader(CommandDefinition);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<IDataReader> ExecuteReaderAsync(
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default)
        {
            try
            {
                CommandDefinition
                    .With(transaction)
                    .With(cancellationToken)
                    .AssignParameters(parameterSet);

                return await Runner.ExecuteReaderAsync(CommandDefinition).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public object ExecuteScalar(object parameterSet = default, DbTransaction transaction = default)
        {
            try
            {
                CommandDefinition.With(transaction).AssignParameters(parameterSet);

                return Runner.ExecuteScalar(CommandDefinition);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<object> ExecuteScalarAsync(
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default)
        {
            try
            {
                CommandDefinition
                    .With(transaction)
                    .With(cancellationToken)
                    .AssignParameters(parameterSet);

                return await Runner.ExecuteScalarAsync(CommandDefinition).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        #endregion ADO.Net Extensions

        #region Query

        public IEnumerable<TReturn> Query<TReturn>(object parameterSet = default, DbTransaction transaction = default)
        {
            try
            {
                CommandDefinition.With(transaction).AssignParameters(parameterSet);

                return Runner.Query<TReturn>(CommandDefinition);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public IEnumerable<TReturn> Query<TFirst, TSecond, TReturn>(
            Func<TFirst, TSecond, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default)
        {
            try
            {
                CommandDefinition.With(transaction).AssignParameters(parameterSet);

                return Runner.Query(CommandDefinition, func, splitOn);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TReturn>(
            Func<TFirst, TSecond, TThird, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default)
        {
            try
            {
                CommandDefinition.With(transaction).AssignParameters(parameterSet);

                return Runner.Query(CommandDefinition, func, splitOn);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TFourth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default)
        {
            try
            {
                CommandDefinition.With(transaction).AssignParameters(parameterSet);

                return Runner.Query(CommandDefinition, func, splitOn);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TFourth, TFifth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default)
        {
            try
            {
                CommandDefinition.With(transaction).AssignParameters(parameterSet);

                return Runner.Query(CommandDefinition, func, splitOn);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default)
        {
            try
            {
                CommandDefinition.With(transaction).AssignParameters(parameterSet);

                return Runner.Query(CommandDefinition, func, splitOn);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default)
        {
            try
            {
                CommandDefinition.With(transaction).AssignParameters(parameterSet);

                return Runner.Query(CommandDefinition, func, splitOn);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public IEnumerable<TReturn> Query<TReturn>(
            Type[] types,
            Func<object[], TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default)
        {
            try
            {
                CommandDefinition.With(transaction).AssignParameters(parameterSet);

                return Runner.Query(CommandDefinition, types, func, splitOn);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<IEnumerable<TReturn>> QueryAsync<TReturn>(
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default)
        {
            try
            {
                CommandDefinition
                    .With(transaction)
                    .With(cancellationToken)
                    .AssignParameters(parameterSet);

                return await Runner.QueryAsync<TReturn>(CommandDefinition).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TReturn>(
            Func<TFirst, TSecond, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default)
        {
            try
            {
                CommandDefinition
                    .With(transaction)
                    .With(cancellationToken)
                    .AssignParameters(parameterSet);

                return await Runner.QueryAsync(CommandDefinition, func, splitOn).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TReturn>(
            Func<TFirst, TSecond, TThird, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default)
        {
            try
            {
                CommandDefinition
                    .With(transaction)
                    .With(cancellationToken)
                    .AssignParameters(parameterSet);

                return await Runner.QueryAsync(CommandDefinition, func, splitOn).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default)
        {
            try
            {
                CommandDefinition
                    .With(transaction)
                    .With(cancellationToken)
                    .AssignParameters(parameterSet);

                return await Runner.QueryAsync(CommandDefinition, func, splitOn).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TFifth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default)
        {
            try
            {
                CommandDefinition
                    .With(transaction)
                    .With(cancellationToken)
                    .AssignParameters(parameterSet);

                return await Runner.QueryAsync(CommandDefinition, func, splitOn).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default)
        {
            try
            {
                CommandDefinition
                    .With(transaction)
                    .With(cancellationToken)
                    .AssignParameters(parameterSet);

                return await Runner.QueryAsync(CommandDefinition, func, splitOn).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default)
        {
            try
            {
                CommandDefinition
                    .With(transaction)
                    .With(cancellationToken)
                    .AssignParameters(parameterSet);

                return await Runner.QueryAsync(CommandDefinition, func, splitOn).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<IEnumerable<TReturn>> QueryAsync<TReturn>(
            Type[] types,
            Func<object[], TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default)
        {
            try
            {
                CommandDefinition
                    .With(transaction)
                    .With(cancellationToken)
                    .AssignParameters(parameterSet);

                return await Runner.QueryAsync(CommandDefinition, types, func, splitOn).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        #endregion Query

        #region QueryMultiple

        public IMultiResultReader QueryMultiple(object parameterSet = default, DbTransaction transaction = default)
        {
            try
            {
                CommandDefinition.With(transaction).AssignParameters(parameterSet);

                var gridReader = Runner.QueryMultiple(CommandDefinition);

                return new MultiResultReader(gridReader, SettingKey);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        public async Task<IMultiResultReader> QueryMultipleAsync(
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default)
        {
            try
            {
                CommandDefinition
                    .With(transaction)
                    .With(cancellationToken)
                    .AssignParameters(parameterSet);

                var gridReader = await Runner.QueryMultipleAsync(CommandDefinition).ConfigureAwait(false);

                return new MultiResultReader(gridReader, SettingKey);
            }
            catch (Exception ex)
            {
                throw ToObjectDbException(ex);
            }
        }

        #endregion QueryMultiple

        #region QueryEntity

        public TReturn QueryEntity<TReturn>(object parameterSet = default, DbTransaction transaction = default)
        {
            var result = Query<TReturn>(parameterSet, transaction);

            return result.FirstOrDefault();
        }

        public TReturn QueryEntity<TFirst, TSecond, TReturn>(
            Func<TFirst, TSecond, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default)
        {
            var result = Query(func, splitOn, parameterSet, transaction);

            return result.FirstOrDefault();
        }

        public TReturn QueryEntity<TFirst, TSecond, TThird, TReturn>(
            Func<TFirst, TSecond, TThird, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default)
        {
            var result = Query(func, splitOn, parameterSet, transaction);

            return result.FirstOrDefault();
        }

        public TReturn QueryEntity<TFirst, TSecond, TThird, TFourth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default)
        {
            var result = Query(func, splitOn, parameterSet, transaction);

            return result.FirstOrDefault();
        }

        public TReturn QueryEntity<TFirst, TSecond, TThird, TFourth, TFifth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default)
        {
            var result = Query(func, splitOn, parameterSet, transaction);

            return result.FirstOrDefault();
        }

        public TReturn QueryEntity<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default)
        {
            var result = Query(func, splitOn, parameterSet, transaction);

            return result.FirstOrDefault();
        }

        public TReturn QueryEntity<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default)
        {
            var result = Query(func, splitOn, parameterSet, transaction);

            return result.FirstOrDefault();
        }

        public async Task<TReturn> QueryEntityAsync<TReturn>(
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default)
        {
            var result = await QueryAsync<TReturn>(parameterSet, transaction, cancellationToken).ConfigureAwait(false);

            return result.FirstOrDefault();
        }

        public async Task<TReturn> QueryEntityAsync<TFirst, TSecond, TReturn>(
            Func<TFirst, TSecond, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default)
        {
            var result = await QueryAsync(func, splitOn, parameterSet, transaction, cancellationToken).ConfigureAwait(false);

            return result.FirstOrDefault();
        }

        public async Task<TReturn> QueryEntityAsync<TFirst, TSecond, TThird, TReturn>(
            Func<TFirst, TSecond, TThird, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default)
        {
            var result = await QueryAsync(func, splitOn, parameterSet, transaction, cancellationToken).ConfigureAwait(false);

            return result.FirstOrDefault();
        }

        public async Task<TReturn> QueryEntityAsync<TFirst, TSecond, TThird, TFourth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default)
        {
            var result = await QueryAsync(func, splitOn, parameterSet, transaction, cancellationToken).ConfigureAwait(false);

            return result.FirstOrDefault();
        }

        public async Task<TReturn> QueryEntityAsync<TFirst, TSecond, TThird, TFourth, TFifth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default)
        {
            var result = await QueryAsync(func, splitOn, parameterSet, transaction, cancellationToken).ConfigureAwait(false);

            return result.FirstOrDefault();
        }

        public async Task<TReturn> QueryEntityAsync<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default)
        {
            var result = await QueryAsync(func, splitOn, parameterSet, transaction, cancellationToken).ConfigureAwait(false);

            return result.FirstOrDefault();
        }

        public async Task<TReturn> QueryEntityAsync<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(
            Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn> func,
            string splitOn,
            object parameterSet = default,
            DbTransaction transaction = default,
            CancellationToken cancellationToken = default)
        {
            var result = await QueryAsync(func, splitOn, parameterSet, transaction, cancellationToken).ConfigureAwait(false);

            return result.FirstOrDefault();
        }

        #endregion QueryEntity

        #region Reset

        public IObjectDb Reset()
        {
            _commandDefinition = null;

            return this;
        }

        #endregion Reset

        #region Wrap Exception

        private ObjectDbException ToObjectDbException(Exception innerException)
            => new ObjectDbException(innerException, SettingKey, CommandDefinition);

        #endregion Wrap Exception

        #region Dispose

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Runner = null;
            }
        }

        #endregion Dispose
    }
}