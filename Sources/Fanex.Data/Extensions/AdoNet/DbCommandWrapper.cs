namespace Fanex.Data
{
    using System;
    using System.Data;
    using System.Data.Common;
    using System.Threading;
    using System.Threading.Tasks;

    internal sealed class DbCommandWrapper : DbCommand
    {
        private Action _onCompleted;
        private bool _disposed;
     
        public DbCommandWrapper(DbCommand innerCommand)
            => InnerCommand = innerCommand;

        public DbCommandWrapper(DbCommand innerCommand, Action onCompleted)
        {
            InnerCommand = innerCommand;
            _onCompleted = onCompleted;
        }

        public DbCommand InnerCommand { get; }

        public override string CommandText
        {
            get => InnerCommand.CommandText;
            set => InnerCommand.CommandText = value;
        }

        public override int CommandTimeout
        {
            get => InnerCommand.CommandTimeout;
            set => InnerCommand.CommandTimeout = value;
        }

        public override CommandType CommandType
        {
            get => InnerCommand.CommandType;
            set => InnerCommand.CommandType = value;
        }

        public override bool DesignTimeVisible
        {
            get => InnerCommand.DesignTimeVisible;
            set => InnerCommand.DesignTimeVisible = value;
        }

        public override UpdateRowSource UpdatedRowSource
        {
            get => InnerCommand.UpdatedRowSource;
            set => InnerCommand.UpdatedRowSource = value;
        }

        protected override DbConnection DbConnection
        {
            get => InnerCommand.Connection;
            set => InnerCommand.Connection = value;
        }

        protected override DbParameterCollection DbParameterCollection => InnerCommand.Parameters;

        protected override DbTransaction DbTransaction
        {
            get => InnerCommand.Transaction;
            set => InnerCommand.Transaction = value;
        }

        public void RegisterOnCompleted(Action onCompleted)
            => _onCompleted = onCompleted;

        public override void Cancel()
            => InnerCommand.Cancel();

        public override int ExecuteNonQuery()
            => InnerCommand.ExecuteNonQuery();

        public override object ExecuteScalar()
            => InnerCommand.ExecuteScalar();

        public override Task<object> ExecuteScalarAsync(CancellationToken cancellationToken)
            => InnerCommand.ExecuteScalarAsync(cancellationToken);

        public override Task<int> ExecuteNonQueryAsync(CancellationToken cancellationToken)
            => InnerCommand.ExecuteNonQueryAsync(cancellationToken);

        public override void Prepare()
            => InnerCommand.Prepare();

        protected override DbParameter CreateDbParameter()
            => InnerCommand.CreateParameter();

        protected override DbDataReader ExecuteDbDataReader(CommandBehavior behavior)
        {
            var innerReader = InnerCommand.ExecuteReader(behavior);

            return new DataReaderWrapper(innerReader, this);
        }

        protected override async Task<DbDataReader> ExecuteDbDataReaderAsync(CommandBehavior behavior, CancellationToken cancellationToken)
        {
            var innerReader = await InnerCommand
                .ExecuteReaderAsync(behavior, cancellationToken)
                .ConfigureAwait(false);

            return new DataReaderWrapper(innerReader, this);
        }

        protected override void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    var autoDisposeConnection = Transaction == null || Transaction.Connection != Connection;

                    InnerCommand.Dispose();
                    _onCompleted?.Invoke();

                    if (autoDisposeConnection && Connection != null)
                    {
                        Connection.Dispose();
                    }
                }
                
                _disposed = true;
            }

            base.Dispose(disposing);
        }
    }
}