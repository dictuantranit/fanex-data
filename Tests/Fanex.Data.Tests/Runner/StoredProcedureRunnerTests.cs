namespace Fanex.Data.Tests.Runner
{
    using System;
    using System.Collections.Generic;
    using System.Data.Common;
    using System.Threading.Tasks;
    using AutoFixture;
    using Fanex.Data.Extensions;
    using Fanex.Data.Tests.Mocks;
    using NSubstitute;
    using Xunit;

    [Collection(nameof(DbSettingProviderCollection))]
    public class StoredProcedureRunnerTests
    {
        private const string ConnectionAlias = "FanexDataUnitTests";

        private readonly DbProviderFactory _providerFactory;
        private readonly StoredProcedureRunner _runner;
        private readonly int _commandTimeout;
        private readonly bool _ignoreRedundantParameters;
        private readonly DbCommandDefinition _nullCommandDefinition;

        public StoredProcedureRunnerTests()
        {
            var connectionStringProvider = DbSettingProviderManager.GetCurrentConnectionStringProvider();
            var connectionString = connectionStringProvider.GetConnectionString(ConnectionAlias);

            _providerFactory = Substitute.ForPartsOf<DbProviderFactory>();
            _runner = Substitute.ForPartsOf<StoredProcedureRunnerMock>(ConnectionAlias, connectionString, _providerFactory);
            _commandTimeout = Faker.FakeCommandTimeout;
            _ignoreRedundantParameters = Faker.FakeIgnoreRedundantParameters;
            _nullCommandDefinition = default;
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void NewStoredProcedureRunner_ConnectionStringIsNullOrEmpty_ThrowArgumentException(string connectionString)
        {
            // Arrange.
            var dbProviderFactory = Substitute.ForPartsOf<DbProviderFactory>();

            // Act.
            var exception = Record.Exception(() => new StoredProcedureRunnerMock(ConnectionAlias, connectionString, dbProviderFactory));

            // Assert.
            Assert.IsType<ArgumentException>(exception);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void GetStoredProcedureCommand_StoredProcedureNameIsNullOrWhitespace_ThrowArgumentException(string storedProcedureName)
        {
            // Act.
            var exception = Record.Exception(() => _runner.GetStoredProcedureCommand(storedProcedureName));

            // Assert.
            Assert.IsType<ArgumentException>(exception);
        }

        [Fact]
        public void OpenNewConnection_ExceptionIsThrownWhenOpeningConnection_TryToDisposeConnection()
        {
            // Arrange.
            var fakeConnection = Faker.FakeConnection();

            _providerFactory.CreateConnection().Returns(fakeConnection);
            fakeConnection
                .When(fake => fake.Open())
                .Do(_ => throw Faker.FakeException());

            // Act.
            Record.Exception(_runner.OpenNewConnection);

            // Assert.
            fakeConnection.Received().Dispose();
        }

        [Fact]
        public void OpenNewConnection_ExceptionIsThrownWhenOpeningConnection_RethrowException()
        {
            // Arrange.
            var fakeConnection = Faker.FakeConnection();

            _providerFactory.CreateConnection().Returns(fakeConnection);
            fakeConnection
                .When(fake => fake.Open())
                .Do(_ => throw Faker.FakeException());

            // Act.
            var exception = Record.Exception(_runner.OpenNewConnection);

            // Assert.
            Assert.NotNull(exception);
        }

        [Fact]
        public async Task OpenNewConnectionAsync_ExceptionIsThrownWhenOpeningConnection_TryToDisposeConnection()
        {
            // Arrange.
            var fakeConnection = Faker.FakeConnection();

            _providerFactory.CreateConnection().Returns(fakeConnection);
            fakeConnection
                .When(async fake => await fake.OpenAsync())
                .Do(_ => throw Faker.FakeException());

            // Act.
            await Record.ExceptionAsync(() => _runner.OpenNewConnectionAsync(default));

            // Assert.
            fakeConnection.Received().Dispose();
        }

        [Fact]
        public async Task OpenNewConnectionAsync_ExceptionIsThrownWhenOpeningConnection_RethrowException()
        {
            // Arrange.
            var fakeConnection = Faker.FakeConnection();

            _providerFactory.CreateConnection().Returns(fakeConnection);
            fakeConnection
                .When(async fake => await fake.OpenAsync())
                .Do(_ => throw Faker.FakeException());

            // Act.
            var exception = await Record.ExceptionAsync(() => _runner.OpenNewConnectionAsync(default));

            // Assert.
            Assert.NotNull(exception);
        }

        [Fact]
        public void CreateDbCommandDefinition_Always_SetRunnerToReferenceRunnerInCommandDefinition()
        {
            // Arrange.
            var storedProcedureName = Faker.ThingsFaker.Create<string>();
            var commandTimeout = Faker.ThingsFaker.Create<int>();
            var ignoreRedundantParameters = Faker.ThingsFaker.Create<bool>();

            // Act.
            var commandDefinition = _runner.CreateDbCommandDefinition(storedProcedureName, commandTimeout, ignoreRedundantParameters);

            // Assert.
            Assert.Same(_runner, commandDefinition.ReferenceRunner);
        }

        [Fact]
        public void CreateDbCommandDefinitionWithColumnMaps_Always_AssignColumnMapsToCommandDefinition()
        {
            // Arrange.
            var storedProcedureName = Faker.ThingsFaker.Create<string>();
            var commandTimeout = Faker.ThingsFaker.Create<int>();
            var ignoreRedundantParameters = Faker.ThingsFaker.Create<bool>();
            var columnMaps = Faker.ThingsFaker.Create<Dictionary<string, string>>();

            // Act.
            var commandDefinition = _runner.CreateDbCommandDefinition(
                storedProcedureName,
                commandTimeout,
                ignoreRedundantParameters,
                columnMaps);

            // Assert.
            Assert.Same(columnMaps, commandDefinition.ColumnMaps);
        }

        [Fact]
        public void CreateDbCommandDefinition_ExceptionIsThrownWhenDerivingParameterDefinitions_ThrowObjectDbException()
        {
            // Arrange.
            var settingKey = Faker.ThingsFaker.Create<string>();
            var storedProcedureName = Faker.ThingsFaker.Create<string>();
            var dbSetting = Faker.FakeDbSetting(
                settingKey,
                _runner.ConnectionAlias,
                _runner.ConnectionString,
                storedProcedureName,
                _commandTimeout);

            _runner
                .When(runner => runner.DeriveParameterDefinitions(Arg.Is(storedProcedureName)))
                .Do(_ => throw new InvalidOperationException());

            // Act.
            var exception = Record.Exception(() => _runner.CreateDbCommandDefinition(dbSetting, _commandTimeout, _ignoreRedundantParameters));

            // Assert.
            Assert.IsType<ObjectDbException>(exception);
        }

        [Fact]
        public void ExecuteDataSet_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Act.
            var exception = Record.Exception(() => _runner.ExecuteDataSet(_nullCommandDefinition));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public async Task ExecuteDataSetAsync_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Act.
            var exception = await Record
                .ExceptionAsync(() => _runner.ExecuteDataSetAsync(_nullCommandDefinition))
                ;

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public void ExecuteNonQuery_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Act.
            var exception = Record.Exception(() => _runner.ExecuteNonQuery(_nullCommandDefinition));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public async Task ExecuteNonQueryAsync_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Act.
            var exception = await Record
                .ExceptionAsync(() => _runner.ExecuteNonQueryAsync(_nullCommandDefinition))
                ;

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public void ExecuteReader_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Act.
            var exception = Record.Exception(() => _runner.ExecuteReader(_nullCommandDefinition));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public async Task ExecuteReaderAsync_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Act.
            var exception = await Record
                .ExceptionAsync(() => _runner.ExecuteReaderAsync(_nullCommandDefinition))
                ;

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public void ExecuteScalar_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Act.
            var exception = Record.Exception(() => _runner.ExecuteScalar(_nullCommandDefinition));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public async Task ExecuteScalarAsync_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Act.
            var exception = await Record
                .ExceptionAsync(() => _runner.ExecuteScalarAsync(_nullCommandDefinition))
                ;

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public void QueryMultiple_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Act.
            var exception = Record.Exception(() => _runner.QueryMultiple(_nullCommandDefinition));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public async Task QueryMultipleAsync_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Act.
            var exception = await Record
                .ExceptionAsync(() => _runner.QueryMultipleAsync(_nullCommandDefinition))
                ;

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public void Query_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Act.
            var exception = Record.Exception(() => _runner.Query<object>(_nullCommandDefinition));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public void QueryWithMultiMapping2InputTypes_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Arrange.
            var mapFunc = default(Func<object, object, object>);
            const string splitOn = default;

            // Act.
            var exception = Record.Exception(() => _runner.Query(_nullCommandDefinition, mapFunc, splitOn));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public void QueryWithMultiMapping3InputTypes_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Arrange.
            var mapFunc = default(Func<object, object, object, object>);
            const string splitOn = default;

            // Act.
            var exception = Record.Exception(() => _runner.Query(_nullCommandDefinition, mapFunc, splitOn));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public void QueryWithMultiMapping4InputTypes_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Arrange.
            var mapFunc = default(Func<object, object, object, object, object>);
            const string splitOn = default;

            // Act.
            var exception = Record.Exception(() => _runner.Query(_nullCommandDefinition, mapFunc, splitOn));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public void QueryWithMultiMapping5InputTypes_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Arrange.
            var mapFunc = default(Func<object, object, object, object, object, object>);
            const string splitOn = default;

            // Act.
            var exception = Record.Exception(() => _runner.Query(_nullCommandDefinition, mapFunc, splitOn));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public void QueryWithMultiMapping6InputTypes_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Arrange.
            var mapFunc = default(Func<object, object, object, object, object, object, object>);
            const string splitOn = default;

            // Act.
            var exception = Record.Exception(() => _runner.Query(_nullCommandDefinition, mapFunc, splitOn));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public void QueryWithMultiMapping7InputTypes_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Arrange.
            var mapFunc = default(Func<object, object, object, object, object, object, object, object>);
            const string splitOn = default;

            // Act.
            var exception = Record.Exception(() => _runner.Query(_nullCommandDefinition, mapFunc, splitOn));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public void QueryWithMultiMappingNumberOfInputTypes_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Arrange.
            var types = default(Type[]);
            var mapFunc = default(Func<object[], object>);
            const string splitOn = default;

            // Act.
            var exception = Record.Exception(() => _runner.Query(
                _nullCommandDefinition,
                types,
                mapFunc,
                splitOn));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public async Task QueryAsync_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Act.
            var exception = await Record
                .ExceptionAsync(() => _runner.QueryAsync<object>(_nullCommandDefinition))
                ;

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public async Task QueryAsyncWithMultiMapping2InputTypes_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Arrange.
            var mapFunc = default(Func<object, object, object>);
            const string splitOn = default;

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _runner.QueryAsync(_nullCommandDefinition, mapFunc, splitOn))
                ;

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public async Task QueryAsyncWithMultiMapping3InputTypes_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Arrange.
            var mapFunc = default(Func<object, object, object, object>);
            const string splitOn = default;

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _runner.QueryAsync(_nullCommandDefinition, mapFunc, splitOn))
                ;

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public async Task QueryAsyncWithMultiMapping4InputTypes_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Arrange.
            var mapFunc = default(Func<object, object, object, object, object>);
            const string splitOn = default;

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _runner.QueryAsync(_nullCommandDefinition, mapFunc, splitOn))
                ;

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public async Task QueryAsyncWithMultiMapping5InputTypes_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Arrange.
            var mapFunc = default(Func<object, object, object, object, object, object>);
            const string splitOn = default;

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _runner.QueryAsync(_nullCommandDefinition, mapFunc, splitOn))
                ;

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public async Task QueryAsyncWithMultiMapping6InputTypes_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Arrange.
            var mapFunc = default(Func<object, object, object, object, object, object, object>);
            const string splitOn = default;

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _runner.QueryAsync(_nullCommandDefinition, mapFunc, splitOn))
                ;

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public async Task QueryAsyncWithMultiMapping7InputTypes_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Arrange.
            var mapFunc = default(Func<object, object, object, object, object, object, object, object>);
            const string splitOn = default;

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _runner.QueryAsync(_nullCommandDefinition, mapFunc, splitOn))
                ;

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public async Task QueryAsyncWithMultiMappingNumberOfInputTypes_DbCommandDefinitionIsNull_ThrowArgumentNullException()
        {
            // Arrange.
            var types = default(Type[]);
            var mapFunc = default(Func<object[], object>);
            const string splitOn = default;

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _runner.QueryAsync(
                    _nullCommandDefinition,
                    types,
                    mapFunc,
                    splitOn))
                ;

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }
    }
}