namespace Fanex.Data
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Common;
    using System.Globalization;
    using System.Threading;
    using System.Threading.Tasks;

    public abstract partial class StoredProcedureRunner : IStoredProcedureRunner
    {
        #region Constructor and Properties

        protected StoredProcedureRunner(
            string connectionAlias,
            string connectionString,
            DbProviderFactory dbProviderFactory)
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new ArgumentException($"{nameof(connectionString)} is null or empty.", nameof(connectionString));
            }

            ProviderFactory = dbProviderFactory ?? throw new ArgumentNullException(nameof(dbProviderFactory));
            ConnectionAlias = connectionAlias;
            ConnectionString = connectionString;
        }

        public string ConnectionAlias { get; }

        public string ConnectionString { get; }

        public abstract int ParameterIndexShift { get; }

        public abstract bool OptionalParameterSupported { get; }

        protected DbProviderFactory ProviderFactory { get; }

        #endregion Constructor and Properties

        #region Connection

        public DbConnection CreateConnection()
        {
            var newConnection = ProviderFactory.CreateConnection();

            newConnection.ConnectionString = ConnectionString;

            return newConnection;
        }

        protected internal DbConnection OpenNewConnection()
        {
            DbConnection connection = null;

            try
            {
                connection = CreateConnection();
                connection.Open();
            }
            catch
            {
                connection?.Dispose();

                throw;
            }

            return connection;
        }

        protected internal async Task<DbConnection> OpenNewConnectionAsync(CancellationToken cancellationToken)
        {
            DbConnection connection = null;

            try
            {
                connection = CreateConnection();
                await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
            }
            catch
            {
                connection?.Dispose();

                throw;
            }

            return connection;
        }

        protected DbConnection ResolveConnection(DbCommandDefinition commandDefinition)
        {
            var connection = commandDefinition.Transaction == null
                ? OpenNewConnection()
                : commandDefinition.Transaction.Connection;

            return new DbConnectionWrapper(ProviderFactory, connection);
        }

        protected async Task<DbConnection> ResolveConnectionAsync(DbCommandDefinition commandDefinition)
        {
            var connection = commandDefinition.Transaction == null
                ? await OpenNewConnectionAsync(commandDefinition.CancellationToken)
                : commandDefinition.Transaction.Connection;

            return new DbConnectionWrapper(ProviderFactory, connection);
        }

        #endregion Connection

        #region Command

        public DbCommand GetStoredProcedureCommand(string storedProcedureName)
        {
            if (string.IsNullOrWhiteSpace(storedProcedureName))
            {
                throw new ArgumentException($"{nameof(storedProcedureName)} is null or emtpy.", nameof(storedProcedureName));
            }

            var command = ProviderFactory.CreateCommand();

            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = storedProcedureName;

            return command;
        }

        public DbCommandDefinition CreateDbCommandDefinition(
            string storedProcedureName,
            int commandTimeout,
            bool ignoreRedundantParameters)
            => new DbCommandDefinition(this, storedProcedureName, commandTimeout, ignoreRedundantParameters);

        public DbCommandDefinition CreateDbCommandDefinition(
            string storedProcedureName,
            int commandTimeout,
            bool ignoreRedundantParameters,
            IDictionary<string, string> columnMaps)
            => new DbCommandDefinition(this, storedProcedureName, commandTimeout, ignoreRedundantParameters, columnMaps);

        protected internal DbCommand CreateSingleUseCommand(DbCommand command)
            => new DbCommandWrapper(command)
            {
                Connection = OpenNewConnection()
            };

        protected internal DbCommand CreateSingleUseCommand(DbCommandDefinition commandDefinition)
        {
            var command = commandDefinition.ToDbCommand();
            var connection = commandDefinition.Transaction == null
                ? OpenNewConnection()
                : commandDefinition.Transaction.Connection;

            command.Connection = connection;

            return command;
        }

        protected internal async Task<DbCommand> CreateSingleUseCommandAsync(DbCommandDefinition commandDefinition)
        {
            var command = commandDefinition.ToDbCommand();
            var connection = commandDefinition.Transaction == null
                ? await OpenNewConnectionAsync(commandDefinition.CancellationToken)
                : commandDefinition.Transaction.Connection;

            command.Connection = connection;

            return command;
        }

        #endregion Command

        #region Parameter

        public DbParameter CreateParameter()
            => ProviderFactory.CreateParameter();

        #endregion Parameter

        #region Derive Parameter Definitions

        public abstract Dictionary<string, DbParameterDefinition> DeriveParameterDefinitions(string storedProcedureName);

        #endregion Derive Parameter Definitions

        #region Execute DataSet

        public DataSet ExecuteDataSet(DbCommandDefinition commandDefinition, string[] tableNames)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            using var command = CreateSingleUseCommand(commandDefinition);
            var dataSet = new DataSet();

            dataSet.Locale = CultureInfo.InvariantCulture;
            DoLoadDataSet(command, dataSet, tableNames);

            return dataSet;
        }

        public DataSet ExecuteDataSet(DbCommandDefinition commandDefinition)
            => ExecuteDataSet(commandDefinition, null);

        protected void DoLoadDataSet(DbCommand command, DataSet dataSet, string[] tableNames)
        {
            const string systemCreatedTableNameRoot = "Table";

            var mappingTableNames = tableNames;

            if (mappingTableNames == null || mappingTableNames.Length == 0)
            {
                mappingTableNames = new[] { systemCreatedTableNameRoot };
            }

            using var adapter = ProviderFactory.CreateDataAdapter();

            adapter.SelectCommand = (command as DbCommandWrapper).InnerCommand;

            for (var index = 0; index < mappingTableNames.Length; index++)
            {
                var systemCreatedTableName = index == 0 ? systemCreatedTableNameRoot : systemCreatedTableNameRoot + index;

                adapter.TableMappings.Add(systemCreatedTableName, mappingTableNames[index]);
            }

            adapter.Fill(dataSet);
        }

        public async Task<DataSet> ExecuteDataSetAsync(DbCommandDefinition commandDefinition, string[] tableNames)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            using var command = await CreateSingleUseCommandAsync(commandDefinition).ConfigureAwait(false);
            var dataSet = new DataSet();

            dataSet.Locale = CultureInfo.InvariantCulture;
            await DoLoadDataSetAsync(command, dataSet, tableNames).ConfigureAwait(false);

            return dataSet;
        }

        public Task<DataSet> ExecuteDataSetAsync(DbCommandDefinition commandDefinition)
            => ExecuteDataSetAsync(commandDefinition, null);

        protected Task DoLoadDataSetAsync(DbCommand command, DataSet dataSet, string[] tableNames)
            => Task.Run(() => DoLoadDataSet(command, dataSet, tableNames));

        #endregion Execute DataSet

        #region Execute NonQuery

        public int ExecuteNonQuery(DbCommandDefinition commandDefinition)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            using var command = CreateSingleUseCommand(commandDefinition);

            return command.ExecuteNonQuery();
        }

        public async Task<int> ExecuteNonQueryAsync(DbCommandDefinition commandDefinition)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            using var command = await CreateSingleUseCommandAsync(commandDefinition).ConfigureAwait(false);

            return await command.ExecuteNonQueryAsync(commandDefinition.CancellationToken).ConfigureAwait(false);
        }

        #endregion Execute NonQuery

        #region Execute Reader

        public IDataReader ExecuteReader(DbCommandDefinition commandDefinition)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            var command = CreateSingleUseCommand(commandDefinition);

            try
            {
                return command.ExecuteReader();
            }
            catch
            {
                command.Dispose();
                throw;
            }
        }

        public async Task<IDataReader> ExecuteReaderAsync(DbCommandDefinition commandDefinition)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            var command = await CreateSingleUseCommandAsync(commandDefinition).ConfigureAwait(false);

            try
            {
                return await command.ExecuteReaderAsync(commandDefinition.CancellationToken).ConfigureAwait(false);
            }
            catch
            {
                command.Dispose();
                throw;
            }
        }

        #endregion Execute Reader

        #region Execute Scalar

        public object ExecuteScalar(DbCommandDefinition commandDefinition)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            using var command = CreateSingleUseCommand(commandDefinition);

            return command.ExecuteScalar();
        }

        public async Task<object> ExecuteScalarAsync(DbCommandDefinition commandDefinition)
        {
            if (commandDefinition == null)
            {
                throw new ArgumentNullException(nameof(commandDefinition));
            }

            using var command = await CreateSingleUseCommandAsync(commandDefinition).ConfigureAwait(false);

            return await command.ExecuteScalarAsync(commandDefinition.CancellationToken).ConfigureAwait(false);
        }

        #endregion Execute Scalar
    }
}