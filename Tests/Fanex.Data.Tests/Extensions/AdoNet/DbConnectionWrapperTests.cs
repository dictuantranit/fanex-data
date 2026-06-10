namespace Fanex.Data.Tests.Extensions.AdoNet
{
    using System;
    using System.Data.Common;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Transactions;
    using AutoFixture;
    using NSubstitute;
    using Xunit;

    using SDIsolationLevel = System.Data.IsolationLevel;

    public sealed class DbConnectionWrapperTests : IDisposable
    {
        private readonly DbProviderFactory _providerFactory;
        private readonly DbConnection _innerConnection;
        private readonly DbConnectionWrapper _wrappedConnection;

        public DbConnectionWrapperTests()
        {
            _providerFactory = Substitute.For<DbProviderFactory>();
            _innerConnection = Substitute.For<DbConnection>();
            _wrappedConnection = new DbConnectionWrapper(_providerFactory, _innerConnection);
        }

        [Fact]
        public void InnerConnection_Always_ReturnTheSameInstancePassedWhenCreatingDbConnectionWrapper()
        {
            // Act.
            var inUseConnection = _wrappedConnection.InnerConnection;

            // Assert.
            Assert.Same(_innerConnection, inUseConnection);
        }

        [Fact]
        public void ServerVersion_Always_ReturnInnerConnectionServerVersion()
        {
            // Act.
            _ = _wrappedConnection.ServerVersion;

            // Assert.
            _ = _innerConnection.Received().ServerVersion;
        }

        [Fact]
        public void DataSource_Always_ReturnInnerConnectionDataSource()
        {
            // Act.
            _ = _wrappedConnection.DataSource;

            // Assert.
            _ = _innerConnection.Received().DataSource;
        }

        [Fact]
        public void Database_Always_ReturnInnerConnectionDatabase()
        {
            // Act.
            _ = _wrappedConnection.Database;

            // Assert.
            _ = _innerConnection.Received().Database;
        }

        [Fact]
        public void ConnectionTimeout_Always_ReturnInnerConnectionConnectionTimeout()
        {
            // Act.
            _ = _wrappedConnection.ConnectionTimeout;

            // Assert.
            _ = _innerConnection.Received().ConnectionTimeout;
        }

        [Fact]
        public void GetConnectionString_Always_ReturnInnerConnectionConnectionString()
        {
            // Act.
            _ = _wrappedConnection.ConnectionString;

            // Assert.
            _ = _innerConnection.Received().ConnectionString;
        }

        [Fact]
        public void SetConnectionString_Always_SetValueToInnerConnectionConnectionString()
        {
            // Arrange.
            var connectionString = Faker.ThingsFaker.Create<string>();

            // Act.
            _wrappedConnection.ConnectionString = connectionString;

            // Assert.
            _innerConnection.Received().ConnectionString = connectionString;
        }

        [Fact]
        public void State_Always_ReturnInnerConnectionState()
        {
            // Act.
            _ = _wrappedConnection.State;

            // Assert.
            _ = _innerConnection.Received().State;
        }

        [Fact]
        public void DbProviderFactory_Always_ReturnTheSameInstancePassedWhenCreatingDbConnectionWrapper()
        {
            // Act.
            var inUseProviderFactory = _wrappedConnection.ProviderFactory;

            // Assert.
            Assert.Same(_providerFactory, inUseProviderFactory);
        }

        [Fact]
        public void ChangeDatabase_Always_CallInnerConnectionChangeDatabase()
        {
            // Arrange.
            var databaseName = Faker.ThingsFaker.Create<string>();

            // Act.
            _wrappedConnection.ChangeDatabase(databaseName);

            // Assert.
            _innerConnection.Received().ChangeDatabase(databaseName);
        }

        [Fact]
        public void Close_Always_CallInnerConnectionClose()
        {
            // Act.
            _wrappedConnection.Close();

            // Assert.
            _innerConnection.Received().Close();
        }

        [Fact]
        public void EnlistTransaction_Always_CallInnerConnectionEnlistTransaction()
        {
            // Arrange.
            var transaction = Faker.ThingsFaker.Create<Transaction>();

            // Act.
            _wrappedConnection.EnlistTransaction(transaction);

            // Assert.
            _innerConnection.Received().EnlistTransaction(transaction);
        }

        [Fact]
        public void GetSchema_Always_CallInnerConnectionGetSchema()
        {
            // Act.
            _wrappedConnection.GetSchema();

            // Assert.
            _innerConnection.Received().GetSchema();
        }

        [Fact]
        public void GetSchemaWithCollectionName_Always_CallInnerConnectionGetSchemaWithCollectionName()
        {
            // Arrange.
            var collectionName = Faker.ThingsFaker.Create<string>();

            // Act.
            _wrappedConnection.GetSchema(collectionName);

            // Assert.
            _innerConnection.Received().GetSchema(collectionName);
        }

        [Fact]
        public void GetSchemaWithCollectionNameAndRestrictionValues_Always_CallInnerConnectionGetSchemaWithCollectionNameAndRestrictionValues()
        {
            // Arrange.
            var collectionName = Faker.ThingsFaker.Create<string>();
            var restrictionValues = Faker.ThingsFaker.Create<string[]>();

            // Act.
            _wrappedConnection.GetSchema(collectionName, restrictionValues);

            // Assert.
            _innerConnection.Received().GetSchema(collectionName, restrictionValues);
        }

        [Fact]
        public void Open_Always_CallInnerConnectionOpen()
        {
            // Act.
            _wrappedConnection.Open();

            // Assert.
            _innerConnection.Received().Open();
        }

        [Fact]
        public async Task OpenAsync_Always_CallInnerConnectionOpenAsync()
        {
            // Arrange.
            var cancellationToken = Faker.ThingsFaker.Create<CancellationToken>();

            // Act.
            await _wrappedConnection.OpenAsync(cancellationToken);

            // Assert.
            await _innerConnection
                .Received()
                .OpenAsync(cancellationToken)
                ;
        }

        [Fact]
        public void BeginTransaction_Always_CallInnerConnectionBeginTransaction()
        {
            // Arrange.
            var isolationLevel = Faker.ThingsFaker.Create<SDIsolationLevel>();

            // Act.
            _wrappedConnection.BeginTransaction(isolationLevel);

            // Assert.
            _innerConnection.Received().BeginTransaction(isolationLevel);
        }

        [Fact]
        public void CreateCommand_Always_CallInnerConnectionCreateCommand()
        {
            // Act.
            _wrappedConnection.CreateCommand();

            // Assert.
            _innerConnection.Received().CreateCommand();
        }

        [Fact]
        public void CreateCommand_Always_ReturnDbCommandWrapper()
        {
            // Act.
            var command = _wrappedConnection.CreateCommand();

            // Assert.
            Assert.IsType<DbCommandWrapper>(command);
        }

        [Fact]
        public void Dispose_Always_DisposeInnerConnection()
        {
            // Act.
            _wrappedConnection.Dispose();

            // Assert.
            _innerConnection.Received().Dispose();
        }

        public void Dispose()
            => _wrappedConnection.Dispose();
    }
}