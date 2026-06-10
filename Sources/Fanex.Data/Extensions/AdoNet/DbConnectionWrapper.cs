namespace Fanex.Data
{
    using System.Data;
    using System.Data.Common;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Transactions;

    using SDIsolationLevel = System.Data.IsolationLevel;

    internal sealed class DbConnectionWrapper : DbConnection
    {
        private bool _disposed;

        public DbConnectionWrapper(DbProviderFactory providerFactory, DbConnection innerConnection)
        {
            DbProviderFactory = providerFactory;
            InnerConnection = innerConnection;
        }

        public DbConnection InnerConnection { get; private set; }

        public override string ServerVersion => InnerConnection.ServerVersion;

        public override string DataSource => InnerConnection.DataSource;

        public override string Database => InnerConnection.Database;

        public override int ConnectionTimeout => InnerConnection.ConnectionTimeout;

        public override string ConnectionString
        {
            get => InnerConnection.ConnectionString;
            set => InnerConnection.ConnectionString = value;
        }

        public override ConnectionState State => InnerConnection.State;

        public DbProviderFactory ProviderFactory => DbProviderFactory;

        protected override DbProviderFactory DbProviderFactory { get; }

        public override void ChangeDatabase(string databaseName)
            => InnerConnection.ChangeDatabase(databaseName);

        public override void Close()
            => InnerConnection.Close();

        public override void EnlistTransaction(Transaction transaction)
            => InnerConnection.EnlistTransaction(transaction);

        public override DataTable GetSchema()
            => InnerConnection.GetSchema();

        public override DataTable GetSchema(string collectionName)
            => InnerConnection.GetSchema(collectionName);

        public override DataTable GetSchema(string collectionName, string[] restrictionValues)
            => InnerConnection.GetSchema(collectionName, restrictionValues);

        public override void Open()
            => InnerConnection.Open();

        public override Task OpenAsync(CancellationToken cancellationToken)
            => InnerConnection.OpenAsync(cancellationToken);

        protected override DbTransaction BeginDbTransaction(SDIsolationLevel isolationLevel)
            => InnerConnection.BeginTransaction(isolationLevel);

        protected override DbCommand CreateDbCommand()
        {
            var innerCommand = InnerConnection.CreateCommand();

            return new DbCommandWrapper(innerCommand);
        }

        protected override void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    InnerConnection.Dispose();
                }

                InnerConnection = null;
                _disposed = true;
            }

            base.Dispose(disposing);
        }
    }
}