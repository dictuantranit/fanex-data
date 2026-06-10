namespace Fanex.Data.Tests.Extensions.AdoNet
{
    using System;
    using System.Data;
    using System.Data.Common;
    using System.Threading;
    using System.Threading.Tasks;
    using AutoFixture;
    using NSubstitute;
    using Xunit;

    public sealed class DbCommandWrapperTests : IDisposable
    {
        private readonly DbCommand _innerCommand;
        private readonly Action _onCompleted;
        private readonly DbCommandWrapper _wrappedCommand;

        public DbCommandWrapperTests()
        {
            _innerCommand = Substitute.For<DbCommand>();
            _onCompleted = Substitute.For<Action>();
            _wrappedCommand = new DbCommandWrapper(_innerCommand, _onCompleted);
        }

        [Fact]
        public void InnerCommand_Always_ReturnTheSameInstancePassedWhenCreatingDbCommandWrapper()
        {
            // Act.
            var inUseCommand = _wrappedCommand.InnerCommand;

            // Assert.
            Assert.Same(_innerCommand, inUseCommand);
        }

        [Fact]
        public void GetCommandText_Always_ReturnInnerCommandCommandText()
        {
            // Act.
            _ = _wrappedCommand.CommandText;

            // Assert.
            _ = _innerCommand.Received().CommandText;
        }

        [Fact]
        public void SetCommandText_Always_SetValueIntoInnerCommandCommandText()
        {
            // Arrange.
            var commandText = Faker.ThingsFaker.Create<string>();

            // Act.
            _wrappedCommand.CommandText = commandText;

            // Assert.
            _innerCommand.Received().CommandText = commandText;
        }

        [Fact]
        public void GetCommandTimeout_Always_ReturnInnerCommandCommandTimeout()
        {
            // Act.
            _ = _wrappedCommand.CommandTimeout;

            // Assert.
            _ = _innerCommand.Received().CommandTimeout;
        }

        [Fact]
        public void SetCommandTimeout_Always_SetValueIntoInnerCommandCommandTimeout()
        {
            // Arrange.
            var commandTimeout = Faker.ThingsFaker.Create<int>();

            // Act.
            _wrappedCommand.CommandTimeout = commandTimeout;

            // Assert.
            _innerCommand.Received().CommandTimeout = commandTimeout;
        }

        [Fact]
        public void GetCommandType_Always_ReturnInnerCommandCommandType()
        {
            // Act.
            _ = _wrappedCommand.CommandType;

            // Assert.
            _ = _innerCommand.Received().CommandType;
        }

        [Fact]
        public void SetCommandType_Always_SetValueIntoInnerCommandCommandType()
        {
            // Arrange.
            var commandType = Faker.ThingsFaker.Create<CommandType>();

            // Act.
            _wrappedCommand.CommandType = commandType;

            // Assert.
            _innerCommand.Received().CommandType = commandType;
        }

        [Fact]
        public void GetDesignTimeVisible_Always_ReturnInnerCommandDesignTimeVisible()
        {
            // Act.
            _ = _wrappedCommand.DesignTimeVisible;

            // Assert.
            _ = _innerCommand.Received().DesignTimeVisible;
        }

        [Fact]
        public void SetDesignTimeVisible_Always_SetValueIntoInnerCommandDesignTimeVisible()
        {
            // Arrange.
            var designTimeVisible = Faker.ThingsFaker.Create<bool>();

            // Act.
            _wrappedCommand.DesignTimeVisible = designTimeVisible;

            // Assert.
            _innerCommand.Received().DesignTimeVisible = designTimeVisible;
        }

        [Fact]
        public void GetUpdatedRowSource_Always_ReturnInnerCommandUpdatedRowSource()
        {
            // Act.
            _ = _wrappedCommand.UpdatedRowSource;

            // Assert.
            _ = _innerCommand.Received().UpdatedRowSource;
        }

        [Fact]
        public void SetUpdatedRowSource_Always_SetValueIntoInnerCommandUpdatedRowSource()
        {
            // Arrange.
            var updatedRowSource = Faker.ThingsFaker.Create<UpdateRowSource>();

            // Act.
            _wrappedCommand.UpdatedRowSource = updatedRowSource;

            // Assert.
            _innerCommand.Received().UpdatedRowSource = updatedRowSource;
        }

        [Fact]
        public void GetConnection_Always_ReturnInnerCommandConnection()
        {
            // Act.
            _ = _wrappedCommand.Connection;

            // Assert.
            _ = _innerCommand.Received().Connection;
        }

        [Fact]
        public void SetConnection_Always_SetValueIntoInnerCommandConnection()
        {
            // Arrange.
            var connection = Substitute.ForPartsOf<DbConnection>();

            // Act.
            _wrappedCommand.Connection = connection;

            // Assert.
            _innerCommand.Received().Connection = connection;
        }

        [Fact]
        public void Parameters_Always_ReturnInnerCommandParameters()
        {
            // Act.
            _ = _wrappedCommand.Parameters;

            // Assert.
            _ = _innerCommand.Received().Parameters;
        }

        [Fact]
        public void GetTransaction_Always_ReturnInnerCommandTransaction()
        {
            // Act.
            _ = _wrappedCommand.Transaction;

            // Assert.
            _ = _innerCommand.Received().Transaction;
        }

        [Fact]
        public void SetTransaction_Always_SetValueIntoInnerCommandTransaction()
        {
            // Arrange.
            var transaction = Substitute.ForPartsOf<DbTransaction>();

            // Act.
            _wrappedCommand.Transaction = transaction;

            // Assert.
            _innerCommand.Received().Transaction = transaction;
        }

        [Fact]
        public void Cancel_Always_CallInnerCommandCancel()
        {
            // Act.
            _wrappedCommand.Cancel();

            // Assert.
            _innerCommand.Received().Cancel();
        }

        [Fact]
        public void ExecuteNonQuery_Always_CallInnerCommandExecuteNonQuery()
        {
            // Act.
            _wrappedCommand.ExecuteNonQuery();

            // Assert.
            _innerCommand.Received().ExecuteNonQuery();
        }

        [Fact]
        public void ExecuteScalar_Always_CallInnerCommandExecuteScalar()
        {
            // Act.
            _wrappedCommand.ExecuteScalar();

            // Assert.
            _innerCommand.Received().ExecuteScalar();
        }

        [Fact]
        public async Task ExecuteScalarAsync_Always_CallInnerCommandExecuteScalarAsync()
        {
            // Arrange.
            var cancellationToken = Faker.ThingsFaker.Create<CancellationToken>();

            // Act.
            await _wrappedCommand.ExecuteScalarAsync(cancellationToken);

            // Assert.
            await _innerCommand
                .Received()
                .ExecuteScalarAsync(cancellationToken)
                ;
        }

        [Fact]
        public async Task ExecuteNonQueryAsync_Always_CallInnerCommandExecuteNonQueryAsync()
        {
            // Arrange.
            var cancellationToken = Faker.ThingsFaker.Create<CancellationToken>();

            // Act.
            await _wrappedCommand.ExecuteNonQueryAsync(cancellationToken);

            // Assert.
            await _innerCommand
                .Received()
                .ExecuteNonQueryAsync(cancellationToken)
                ;
        }

        [Fact]
        public void Prepare_Always_CallInnerCommandPrepare()
        {
            // Act.
            _wrappedCommand.Prepare();

            // Assert.
            _innerCommand.Received().Prepare();
        }

        [Fact]
        public void CreateParameter_Always_CallInnerCommandCreateParameter()
        {
            // Act.
            _wrappedCommand.CreateParameter();

            // Assert.
            _innerCommand.Received().CreateParameter();
        }

        [Fact]
        public void ExecuteReader_Always_CallInnerCommandExecuteReader()
        {
            // Arrange.
            var behavior = Faker.ThingsFaker.Create<CommandBehavior>();

            // Act.
            _wrappedCommand.ExecuteReader(behavior);

            // Assert.
            _innerCommand.Received().ExecuteReader(behavior);
        }

        [Fact]
        public void ExecuteReader_Always_ReturnDataReaderWrapper()
        {
            // Arrange.
            var behavior = Faker.ThingsFaker.Create<CommandBehavior>();

            // Act.
            var reader = _wrappedCommand.ExecuteReader(behavior);

            // Assert.
            Assert.IsType<DataReaderWrapper>(reader);
        }

        [Fact]
        public async Task ExecuteReaderAsync_Always_CallInnerCommandExecuteReaderAsync()
        {
            // Arrange.
            var behavior = Faker.ThingsFaker.Create<CommandBehavior>();
            var cancellationToken = Faker.ThingsFaker.Create<CancellationToken>();

            // Act.
            await _wrappedCommand.ExecuteReaderAsync(behavior, cancellationToken);

            // Assert.
            await _innerCommand
                .Received()
                .ExecuteReaderAsync(behavior, cancellationToken)
                ;
        }

        [Fact]
        public async Task ExecuteReaderAsync_Always_ReturnDataReaderWrapper()
        {
            // Arrange.
            var behavior = Faker.ThingsFaker.Create<CommandBehavior>();
            var cancellationToken = Faker.ThingsFaker.Create<CancellationToken>();

            // Act.
            var reader = await _wrappedCommand.ExecuteReaderAsync(behavior, cancellationToken);

            // Assert.
            Assert.IsType<DataReaderWrapper>(reader);
        }

        [Fact]
        public void Dispose_Always_DisposeInnerCommand()
        {
            // Act.
            _wrappedCommand.Dispose();

            // Assert.
            _innerCommand.Received().Dispose();
        }

        [Fact]
        public void Dispose_Always_CallOnCompletedCallback()
        {
            // Act.
            _wrappedCommand.Dispose();

            // Assert.
            _onCompleted.Received().Invoke();
        }

        public void Dispose()
            => _wrappedCommand.Dispose();
    }
}