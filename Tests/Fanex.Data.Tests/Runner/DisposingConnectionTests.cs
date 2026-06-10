namespace Fanex.Data.Tests.Runner
{
    using System;
    using System.Data;
    using System.Data.Common;
    using System.Threading.Tasks;
    using Fanex.Data.Tests.Mocks;
    using NSubstitute;
    using Xunit;

    public sealed class DisposingConnectionTests : IDisposable
    {
        private readonly DbProviderFactory _providerFactory;
        private readonly DbConnection _connection;
        private readonly DbCommand _command;
        private readonly StoredProcedureRunner _runner;
        private readonly DbCommandDefinition _commandDefinition;
        private readonly DbTransaction _transaction;

        private DbDataReader _dataReader;

        public DisposingConnectionTests()
        {
            _providerFactory = Substitute.ForPartsOf<DbProviderFactory>();
            _connection = Faker.FakeConnection();
            _command = Substitute.ForPartsOf<DbCommandMock>();
            _runner = Substitute.ForPartsOf<StoredProcedureRunnerMock>(Faker.FakeConnectionAlias, Faker.FakeConnectionString, _providerFactory);
            _commandDefinition = Faker.FakeDbCommandDefinition(_runner);
            _transaction = Substitute.ForPartsOf<DbTransaction>();

            _providerFactory.CreateConnection().Returns(_connection);
            _providerFactory.CreateCommand().Returns(_command);

            _connection
                .CreateCommand()
                .Returns(_ =>
                {
                    _command.Connection = _connection;

                    return _command;
                });

            _transaction.Connection.Returns(_connection);
        }

        [Fact]
        public void ExecuteDataSet_FinishRunningWithoutTransaction_DisposeConnection()
        {
            // Arrange.
            FakeFillingDataSet();

            // Act.
            _runner.ExecuteDataSet(_commandDefinition);

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public void ExecuteDataSet_FinishRunningWithTransaction_DoNotDisposeConnection()
        {
            // Arrange.
            FakeFillingDataSet();
            _commandDefinition.With(_transaction);

            // Act.
            _runner.ExecuteDataSet(_commandDefinition);

            // Assert.
            _connection.DidNotReceive().Dispose();
        }

        [Fact]
        public void ExecuteDataSet_ThrowException_DisposeConnection()
        {
            // Arrange.
            ThrowExceptionWhenFillingDataSet();

            // Act.
            Record.Exception(() => _runner.ExecuteDataSet(_commandDefinition));

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public async Task ExecuteDataSetAsync_FinishRunningWithoutTransaction_DisposeConnection()
        {
            // Arrange.
            FakeFillingDataSet();

            // Act.
            await _runner.ExecuteDataSetAsync(_commandDefinition);

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public async Task ExecuteDataSetAsync_FinishRunningWithTransaction_DoNotDisposeConnection()
        {
            // Arrange.
            FakeFillingDataSet();
            _commandDefinition.With(_transaction);

            // Act.
            await _runner.ExecuteDataSetAsync(_commandDefinition);

            // Assert.
            _connection.DidNotReceive().Dispose();
        }

        [Fact]
        public async Task ExecuteDataSetAsync_ThrowException_DisposeConnection()
        {
            // Arrange.
            ThrowExceptionWhenFillingDataSet();

            // Act.
            await Record
                .ExceptionAsync(() => _runner.ExecuteDataSetAsync(_commandDefinition))
                ;

            // Assert.
            _connection.Received().Dispose();
        }

        private void FakeFillingDataSet()
        {
            var adapter = Substitute.ForPartsOf<DbDataAdapter>();

            adapter.Fill(Arg.Any<DataSet>()).Returns(default(int));
            _providerFactory.CreateDataAdapter().Returns(adapter);
        }

        private void ThrowExceptionWhenFillingDataSet()
        {
            var adapter = Substitute.ForPartsOf<DbDataAdapter>();

            _providerFactory.CreateDataAdapter().Returns(adapter);
            adapter
                .When(call => call.Fill(Arg.Any<DataSet>()))
                .Do(_ => throw Faker.FakeException());
        }

        [Fact]
        public void ExecuteNonQuery_FinishRunningWithoutTransaction_DisposeConnection()
        {
            // Act.
            _runner.ExecuteNonQuery(_commandDefinition);

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public void ExecuteNonQuery_FinishRunningWithTransaction_DoNotDisposeConnection()
        {
            // Arrange.
            _commandDefinition.With(_transaction);

            // Act.
            _runner.ExecuteNonQuery(_commandDefinition);

            // Assert.
            _connection.DidNotReceive().Dispose();
        }

        [Fact]
        public void ExecuteNonQuery_ThrowException_DisposeConnection()
        {
            // Arrange.
            _command
                .When(call => call.ExecuteNonQuery())
                .Do(_ => throw Faker.FakeException());

            // Act.
            Record.Exception(() => _runner.ExecuteNonQuery(_commandDefinition));

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public async Task ExecuteNonQueryAsync_FinishRunningWithoutTransaction_DisposeConnection()
        {
            // Act.
            await _runner.ExecuteNonQueryAsync(_commandDefinition);

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public async Task ExecuteNonQueryAsync_FinishRunningWithTransaction_DoNotDisposeConnection()
        {
            // Arrange.
            _commandDefinition.With(_transaction);

            // Act.
            await _runner.ExecuteNonQueryAsync(_commandDefinition);

            // Assert.
            _connection.DidNotReceive().Dispose();
        }

        [Fact]
        public async Task ExecuteNonQueryAsync_ThrowException_DisposeConnection()
        {
            // Arrange.
            _command
                .When(call => call.ExecuteNonQueryAsync())
                .Do(_ => throw Faker.FakeException());

            // Act.
            await Record
                .ExceptionAsync(() => _runner.ExecuteNonQueryAsync(_commandDefinition))
                ;

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public void ExecuteReader_FinishRunningWithoutTransaction_DisposeConnection()
        {
            // Arrange.
            FakeExecutingReader();

            // Act.
            using (_runner.ExecuteReader(_commandDefinition))
            {
                // Do nothing, just let it dispose the reader.
            }

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public void ExecuteReader_FinishRunningWithTransaction_DoNotDisposeConnection()
        {
            // Arrange.
            FakeExecutingReader();
            _commandDefinition.With(_transaction);

            // Act.
            using (_runner.ExecuteReader(_commandDefinition))
            {
                // Do nothing, just let it dispose the reader.
            }

            // Assert.
            _connection.DidNotReceive().Dispose();
        }

        [Fact]
        public void ExecuteReader_ThrowException_DisposeConnection()
        {
            // Arrange.
            ThrowExceptionWhenExecutingReader();

            // Act.
            Record.Exception(() => _runner.ExecuteReader(_commandDefinition));

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public async Task ExecuteReaderAsync_FinishRunningWithoutTransaction_DisposeConnection()
        {
            // Arrange.
            FakeExecutingReaderAsync();

            // Act.
            using (await _runner.ExecuteReaderAsync(_commandDefinition))
            {
                // Do nothing, just let it dispose the reader.
            }

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public async Task ExecuteReaderAsync_FinishRunningWithTransaction_DoNotDisposeConnection()
        {
            // Arrange.
            FakeExecutingReaderAsync();
            _commandDefinition.With(_transaction);

            // Act.
            using (await _runner.ExecuteReaderAsync(_commandDefinition))
            {
                // Do nothing, just let it dispose the reader.
            }

            // Assert.
            _connection.DidNotReceive().Dispose();
        }

        [Fact]
        public async Task ExecuteReaderAsync_ThrowException_DisposeConnection()
        {
            // Arrange.
            ThrowExceptionWhenExecutingReaderAsync();

            // Act.
            await Record
                .ExceptionAsync(() => _runner.ExecuteReaderAsync(_commandDefinition))
                ;

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public void ExecuteScalar_FinishRunningWithoutTransaction_DisposeConnection()
        {
            // Act.
            _runner.ExecuteScalar(_commandDefinition);

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public void ExecuteScalar_FinishRunningWithTransaction_DoNotDisposeConnection()
        {
            // Arrange.
            _commandDefinition.With(_transaction);

            // Act.
            _runner.ExecuteScalar(_commandDefinition);

            // Assert.
            _connection.DidNotReceive().Dispose();
        }

        [Fact]
        public void ExecuteScalar_ThrowException_DisposeConnection()
        {
            // Arrange.
            _command
                .When(call => call.ExecuteScalar())
                .Do(_ => throw Faker.FakeException());

            // Act.
            Record.Exception(() => _runner.ExecuteScalar(_commandDefinition));

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public async Task ExecuteScalarAsync_FinishRunningWithoutTransaction_DisposeConnection()
        {
            // Act.
            await _runner.ExecuteScalarAsync(_commandDefinition);

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public async Task ExecuteScalarAsync_FinishRunningWithTransaction_DoNotDisposeConnection()
        {
            // Arrange.
            _commandDefinition.With(_transaction);

            // Act.
            await _runner.ExecuteScalarAsync(_commandDefinition);

            // Assert.
            _connection.DidNotReceive().Dispose();
        }

        [Fact]
        public async Task ExecuteScalarAsync_ThrowException_DisposeConnection()
        {
            // Arrange.
            _command
                .When(call => call.ExecuteScalarAsync())
                .Do(_ => throw Faker.FakeException());

            // Act.
            await Record
                .ExceptionAsync(() => _runner.ExecuteScalarAsync(_commandDefinition))
                ;

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public void QueryMultiple_FinishRunningWithoutTransaction_DisposeConnection()
        {
            // Arrange.
            FakeExecutingReader();

            // Act.
            using (_runner.QueryMultiple(_commandDefinition))
            {
                // Do nothing, just let it dispose the grid reader.
            }

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public void QueryMultiple_FinishRunningWithTransaction_DoNotDisposeConnection()
        {
            // Arrange.
            FakeExecutingReader();
            _commandDefinition.With(_transaction);

            // Act.
            using (_runner.QueryMultiple(_commandDefinition))
            {
                // Do nothing, just let it dispose the grid reader.
            }

            // Assert.
            _connection.DidNotReceive().Dispose();
        }

        [Fact]
        public void QueryMultiple_ThrowException_DisposeConnection()
        {
            // Arrange.
            ThrowExceptionWhenExecutingReader();

            // Act.
            Record.Exception(() => _runner.QueryMultiple(_commandDefinition));

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public async Task QueryMultipleAsync_FinishRunningWithoutTransaction_DisposeConnection()
        {
            // Arrange.
            FakeExecutingReaderAsync();

            // Act.
            using (await _runner.QueryMultipleAsync(_commandDefinition))
            {
                // Do nothing, just let it dispose the grid reader.
            }

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public async Task QueryMultipleAsync_FinishRunningWithTransaction_DoNotDisposeConnection()
        {
            // Arrange.
            FakeExecutingReaderAsync();
            _commandDefinition.With(_transaction);

            // Act.
            using (await _runner.QueryMultipleAsync(_commandDefinition))
            {
                // Do nothing, just let it dispose the grid reader.
            }

            // Assert.
            _connection.DidNotReceive().Dispose();
        }

        [Fact]
        public async Task QueryMultipleAsync_ThrowException_DisposeConnection()
        {
            // Arrange.
            ThrowExceptionWhenExecutingReaderAsync();

            // Act.
            await Record
                .ExceptionAsync(() => _runner.QueryMultipleAsync(_commandDefinition))
                ;

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public void QueryWithoutMultiMapping_FinishRunningWithoutTransaction_DisposeConnection()
        {
            // Arrange.
            FakeExecutingReader();

            // Act.
            _runner.Query<object>(_commandDefinition);

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public void QueryWithoutMultiMapping_FinishRunningWithTransaction_DoNotDisposeConnection()
        {
            // Arrange.
            FakeExecutingReader();
            _commandDefinition.With(_transaction);

            // Act.
            _runner.Query<object>(_commandDefinition);

            // Assert.
            _connection.DidNotReceive().Dispose();
        }

        [Fact]
        public void QueryWithoutMultiMapping_ThrowException_DisposeConnection()
        {
            // Arrange.
            ThrowExceptionWhenExecutingReader();

            // Act.
            Record.Exception(() => _runner.Query<object>(_commandDefinition));

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public async Task QueryWithoutMultiMappingAsync_FinishRunningWithoutTransaction_DisposeConnection()
        {
            // Arrange.
            FakeExecutingReaderAsync();

            // Act.
            await _runner
                .QueryAsync<object>(_commandDefinition)
                ;

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public async Task QueryWithoutMultiMappingAsync_FinishRunningWithTransaction_DoNotDisposeConnection()
        {
            // Arrange.
            FakeExecutingReaderAsync();
            _commandDefinition.With(_transaction);

            // Act.
            await _runner
                .QueryAsync<object>(_commandDefinition)
                ;

            // Assert.
            _connection.DidNotReceive().Dispose();
        }

        [Fact]
        public async Task QueryWithoutMultiMappingAsync_ThrowException_DisposeConnection()
        {
            // Arrange.
            ThrowExceptionWhenExecutingReaderAsync();

            // Act.
            await Record
                .ExceptionAsync(() => _runner.QueryAsync<object>(_commandDefinition))
                ;

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public void QueryWithMultiMapping_FinishRunningWithoutTransaction_DisposeConnection()
        {
            // Arrange.
            const int numberOfExpectedColumns = 4;

            var mapFunc = Substitute.For<Func<object, object, object>>();
            var columnNames = FakeExecutingReader(numberOfExpectedColumns);
            var splitOnColumns = PickRandomSplitOnColumns(columnNames, 1);

            // Act.
            _runner.Query(_commandDefinition, mapFunc, splitOnColumns);

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public void QueryWithMultiMapping_FinishRunningWithTransaction_DoNotDisposeConnection()
        {
            // Arrange.
            const int numberOfExpectedColumns = 5;

            var mapFunc = Substitute.For<Func<object, object, object>>();
            var columnNames = FakeExecutingReader(numberOfExpectedColumns);
            var splitOnColumns = PickRandomSplitOnColumns(columnNames, 1);

            _commandDefinition.With(_transaction);

            // Act.
            _runner.Query(_commandDefinition, mapFunc, splitOnColumns);

            // Assert.
            _connection.DidNotReceive().Dispose();
        }

        [Fact]
        public void QueryWithMultiMapping_ThrowException_DisposeConnection()
        {
            // Arrange.
            var mapFunc = Substitute.For<Func<object, object, object>>();

            ThrowExceptionWhenExecutingReader();

            // Act.
            Record.Exception(() => _runner.Query(_commandDefinition, mapFunc, Faker.SplitOnColumn));

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public async Task QueryAsyncWithMultiMapping_FinishRunningWithoutTransaction_DisposeConnection()
        {
            // Arrange.
            const int numberOfExpectedColumns = 6;

            var mapFunc = Substitute.For<Func<object, object, object>>();
            var columnNames = FakeExecutingReaderAsync(numberOfExpectedColumns);
            var splitOnColumns = PickRandomSplitOnColumns(columnNames, 1);

            // Act.
            await _runner
                .QueryAsync(_commandDefinition, mapFunc, splitOnColumns)
                ;

            // Assert.
            _connection.Received().Dispose();
        }

        [Fact]
        public async Task QueryAsyncWithMultiMapping_FinishRunningWithTransaction_DoNotDisposeConnection()
        {
            // Arrange.
            const int numberOfExpectedColumns = 7;

            var mapFunc = Substitute.For<Func<object, object, object>>();
            var columnNames = FakeExecutingReaderAsync(numberOfExpectedColumns);
            var splitOnColumns = PickRandomSplitOnColumns(columnNames, 1);

            _commandDefinition.With(_transaction);

            // Act.
            await _runner
                .QueryAsync(_commandDefinition, mapFunc, splitOnColumns)
                ;

            // Assert.
            _connection.DidNotReceive().Dispose();
        }

        [Fact]
        public async Task QueryAsyncWithMultiMapping_ThrowException_DisposeConnection()
        {
            // Arrange.
            var mapFunc = Substitute.For<Func<object, object, object>>();

            ThrowExceptionWhenExecutingReaderAsync();

            // Act.
            await Record
                .ExceptionAsync(() => _runner.QueryAsync(_commandDefinition, mapFunc, Faker.SplitOnColumn))
                ;

            // Assert.
            _connection.Received().Dispose();
        }

        private void FakeExecutingReader()
        {
            var numberOfColumns = Faker.FakePositiveByte();

            FakeExecutingReader(numberOfColumns);
        }

        private string[] FakeExecutingReader(int numberOfColumns)
        {
            (_dataReader, var columnNames) = Faker.FakeDataReader(numberOfColumns);

            _command
                .ExecuteReader(Arg.Any<CommandBehavior>())
                .Returns(_dataReader);

            return columnNames;
        }

        private void FakeExecutingReaderAsync()
        {
            var numberOfColumns = Faker.FakePositiveByte();

            FakeExecutingReaderAsync(numberOfColumns);
        }

        private string[] FakeExecutingReaderAsync(int numberOfColumns)
        {
            (_dataReader, var columnNames) = Faker.FakeDataReader(numberOfColumns);

            _command
                .ExecuteReaderAsync(Arg.Any<CommandBehavior>())
                .Returns(_dataReader);

            return columnNames;
        }

        private static string PickRandomSplitOnColumns(string[] columnNames, int numberOfSplitPoints)
        {
            var splitOn = string.Empty;

            if (columnNames.Length > 0 && numberOfSplitPoints < columnNames.Length)
            {
                var lastIndex = columnNames.Length - 1;
                var lengthToSplit = lastIndex / (numberOfSplitPoints + 1);
                var nextSplit = 0;

                for (var split = 0; split < numberOfSplitPoints; split++)
                {
                    nextSplit = Math.Min(nextSplit + lengthToSplit, lastIndex);
                    splitOn += $"{columnNames[nextSplit]};";
                }
            }

            return splitOn.TrimEnd(';');
        }

        private void ThrowExceptionWhenExecutingReader()
            => _command
                .When(call => call.ExecuteReader(Arg.Any<CommandBehavior>()))
                .Do(_ => throw Faker.FakeException());

        private void ThrowExceptionWhenExecutingReaderAsync()
            => _command
                .When(call => call.ExecuteReaderAsync(Arg.Any<CommandBehavior>()))
                .Do(_ => throw Faker.FakeException());

        public void Dispose()
            => _transaction.Dispose();
    }
}