namespace Fanex.Data.Tests.Extensions.AdoNet
{
    using System;
    using System.Data.Common;
    using System.Threading;
    using System.Threading.Tasks;
    using AutoFixture;
    using NSubstitute;
    using Xunit;

    public sealed class DataReaderWrapperTests : IDisposable
    {
        private readonly DbDataReader _innerReader;
        private readonly DbCommand _command;
        private readonly Action _onCompleted;
        private readonly DbCommandWrapper _wrappedCommand;
        private readonly DataReaderWrapper _wrappedReader;
        private readonly int _ordinal;

        public DataReaderWrapperTests()
        {
            _innerReader = Substitute.For<DbDataReader>();
            _command = Substitute.For<DbCommand>();
            _onCompleted = Substitute.For<Action>();
            _wrappedCommand = new DbCommandWrapper(_command, _onCompleted);
            _wrappedReader = new DataReaderWrapper(_innerReader, _wrappedCommand);
            _ordinal = Faker.ThingsFaker.Create<int>();
        }

        [Fact]
        public void InnerReader_Always_ReturnTheSameInstancePassedWhenCreatingDataReaderWrapper()
        {
            // Act.
            var inUseDataReader = _wrappedReader.InnerReader;

            // Assert.
            Assert.Same(_innerReader, inUseDataReader);
        }

        [Fact]
        public void Command_Always_ReturnTheSameInstancePassedWhenCreatingDataReaderWrapper()
        {
            // Act.
            var inUseCommand = _wrappedReader.Command;

            // Assert.
            Assert.Same(_wrappedCommand, inUseCommand);
        }

        [Fact]
        public void IsClosed_Always_ReturnInnerDataReaderIsClosed()
        {
            // Act.
            _ = _wrappedReader.IsClosed;

            // Assert.
            _ = _innerReader.Received().IsClosed;
        }

        [Fact]
        public void HasRows_Always_ReturnInnerDataReaderHasRows()
        {
            // Act.
            _ = _wrappedReader.HasRows;

            // Assert.
            _ = _innerReader.Received().HasRows;
        }

        [Fact]
        public void FieldCount_Always_ReturnInnerDataReaderFieldCount()
        {
            // Act.
            _ = _wrappedReader.FieldCount;

            // Assert.
            _ = _innerReader.Received().FieldCount;
        }

        [Fact]
        public void RecordsAffected_Always_ReturnInnerDataReaderRecordsAffected()
        {
            // Act.
            _ = _wrappedReader.RecordsAffected;

            // Assert.
            _ = _innerReader.Received().RecordsAffected;
        }

        [Fact]
        public void Depth_Always_ReturnInnerDataReaderDepth()
        {
            // Act.
            _ = _wrappedReader.Depth;

            // Assert.
            _ = _innerReader.Received().Depth;
        }

        [Fact]
        public void VisibleFieldCount_Always_ReturnInnerDataReaderVisibleFieldCount()
        {
            // Act.
            _ = _wrappedReader.VisibleFieldCount;

            // Assert.
            _ = _innerReader.Received().VisibleFieldCount;
        }

        [Fact]
        public void IndexWithColumnName_Always_ReturnInnerDataReaderIndexWithColumnName()
        {
            // Arrange.
            var columnName = Faker.ThingsFaker.Create<string>();

            // Act.
            _ = _wrappedReader[columnName];

            // Assert.
            _ = _innerReader.Received()[columnName];
        }

        [Fact]
        public void IndexWithColumnIndex_Always_ReturnInnerDataReaderIndexWithColumnIndex()
        {
            // Act.
            _ = _wrappedReader[_ordinal];

            // Assert.
            _ = _innerReader.Received()[_ordinal];
        }

        [Fact]
        public void Close_HasNotClosed_CloseInnerReader()
        {
            // Arrange.
            _innerReader.IsClosed.Returns(false);

            // Act.
            _wrappedReader.Close();

            // Assert.
            _innerReader.Received().Close();
        }

        [Fact]
        public void GetBoolean_Always_CallInnerReaderGetBoolean()
        {
            // Act.
            _wrappedReader.GetBoolean(_ordinal);

            // Assert.
            _innerReader.Received().GetBoolean(_ordinal);
        }

        [Fact]
        public void GetByte_Always_CallInnerReaderGetByte()
        {
            // Act.
            _wrappedReader.GetByte(_ordinal);

            // Assert.
            _innerReader.Received().GetByte(_ordinal);
        }

        [Fact]
        public void GetBytes_Always_CallInnerReaderGetBytes()
        {
            // Arrange.
            var fieldOffset = Faker.ThingsFaker.Create<long>();
            var bufferOffset = Faker.ThingsFaker.Create<int>();
            var length = Faker.ThingsFaker.Create<int>();
            var buffer = Faker.ThingsFaker.Create<byte[]>();

            // Act.
            _wrappedReader.GetBytes(_ordinal, fieldOffset, buffer, bufferOffset, length);

            // Assert.
            _innerReader.Received().GetBytes(_ordinal, fieldOffset, buffer, bufferOffset, length);
        }

        [Fact]
        public void GetChar_Always_CallInnerReaderGetChar()
        {
            // Act.
            _wrappedReader.GetChar(_ordinal);

            // Assert.
            _innerReader.Received().GetChar(_ordinal);
        }

        [Fact]
        public void GetChars_Always_CallInnerReaderGetChars()
        {
            // Arrange.
            var fieldOffset = Faker.ThingsFaker.Create<long>();
            var bufferOffset = Faker.ThingsFaker.Create<int>();
            var length = Faker.ThingsFaker.Create<int>();
            var buffer = Faker.ThingsFaker.Create<char[]>();

            // Act.
            _wrappedReader.GetChars(_ordinal, fieldOffset, buffer, bufferOffset, length);

            // Assert.
            _innerReader.Received().GetChars(_ordinal, fieldOffset, buffer, bufferOffset, length);
        }

        [Fact]
        public void GetDataTypeName_Always_CallInnerReaderGetDataTypeName()
        {
            // Act.
            _wrappedReader.GetDataTypeName(_ordinal);

            // Assert.
            _innerReader.Received().GetDataTypeName(_ordinal);
        }

        [Fact]
        public void GetDateTime_Always_CallInnerReaderGetDateTime()
        {
            // Act.
            _wrappedReader.GetDateTime(_ordinal);

            // Assert.
            _innerReader.Received().GetDateTime(_ordinal);
        }

        [Fact]
        public void GetDecimal_Always_CallInnerReaderGetDecimal()
        {
            // Act.
            _wrappedReader.GetDecimal(_ordinal);

            // Assert.
            _innerReader.Received().GetDecimal(_ordinal);
        }

        [Fact]
        public void GetDouble_Always_CallInnerReaderGetDouble()
        {
            // Act.
            _wrappedReader.GetDouble(_ordinal);

            // Assert.
            _innerReader.Received().GetDouble(_ordinal);
        }

        [Fact]
        public void GetFieldType_Always_CallInnerReaderGetFieldType()
        {
            // Act.
            _wrappedReader.GetFieldType(_ordinal);

            // Assert.
            _innerReader.Received().GetFieldType(_ordinal);
        }

        [Fact]
        public void GetFieldValue_Always_CallInnerReaderGetFieldValue()
        {
            // Act.
            _wrappedReader.GetFieldValue<object>(_ordinal);

            // Assert.
            _innerReader.Received().GetFieldValue<object>(_ordinal);
        }

        [Fact]
        public async Task GetFieldValueAsync_Always_CallInnerReaderGetFieldValueAsync()
        {
            // Act.
            await _wrappedReader.GetFieldValueAsync<object>(_ordinal);

            // Assert.
            await _innerReader
                .Received()
                .GetFieldValueAsync<object>(_ordinal)
                ;
        }

        [Fact]
        public void GetFloat_Always_CallInnerReaderGetFloat()
        {
            // Act.
            _wrappedReader.GetFloat(_ordinal);

            // Assert.
            _innerReader.Received().GetFloat(_ordinal);
        }

        [Fact]
        public void GetGuid_Always_CallInnerReaderGetGuid()
        {
            // Act.
            _wrappedReader.GetGuid(_ordinal);

            // Assert.
            _innerReader.Received().GetGuid(_ordinal);
        }

        [Fact]
        public void GetInt16_Always_CallInnerReaderGetInt16()
        {
            // Act.
            _wrappedReader.GetInt16(_ordinal);

            // Assert.
            _innerReader.Received().GetInt16(_ordinal);
        }

        [Fact]
        public void GetInt32_Always_CallInnerReaderGetInt32()
        {
            // Act.
            _wrappedReader.GetInt32(_ordinal);

            // Assert.
            _innerReader.Received().GetInt32(_ordinal);
        }

        [Fact]
        public void GetInt64_Always_CallInnerReaderGetInt64()
        {
            // Act.
            _wrappedReader.GetInt64(_ordinal);

            // Assert.
            _innerReader.Received().GetInt64(_ordinal);
        }

        [Fact]
        public void GetName_Always_CallInnerReaderGetName()
        {
            // Act.
            _wrappedReader.GetName(_ordinal);

            // Assert.
            _innerReader.Received().GetName(_ordinal);
        }

        [Fact]
        public void GetOrdinal_Always_CallInnerReaderGetOrdinal()
        {
            // Arrange.
            var columnName = string.Empty;

            // Act.
            _wrappedReader.GetOrdinal(columnName);

            // Assert.
            _innerReader.Received().GetOrdinal(columnName);
        }

        [Fact]
        public void GetProviderSpecificFieldType_Always_CallInnerReaderGetProviderSpecificFieldType()
        {
            // Act.
            _wrappedReader.GetProviderSpecificFieldType(_ordinal);

            // Assert.
            _innerReader.Received().GetProviderSpecificFieldType(_ordinal);
        }

        [Fact]
        public void GetProviderSpecificValue_Always_CallInnerReaderGetProviderSpecificValue()
        {
            // Act.
            _wrappedReader.GetProviderSpecificValue(_ordinal);

            // Assert.
            _innerReader.Received().GetProviderSpecificValue(_ordinal);
        }

        [Fact]
        public void GetProviderSpecificValues_Always_CallInnerReaderGetProviderSpecificValues()
        {
            // Arrange.
            var columnValues = Faker.ThingsFaker.Create<object[]>();

            // Act.
            _wrappedReader.GetProviderSpecificValues(columnValues);

            // Assert.
            _innerReader.Received().GetProviderSpecificValues(columnValues);
        }

        [Fact]
        public void GetSchemaTable_Always_CallInnerReaderGetSchemaTable()
        {
            // Act.
            _wrappedReader.GetSchemaTable();

            // Assert.
            _innerReader.Received().GetSchemaTable();
        }

        [Fact]
        public void GetStream_Always_CallInnerReaderGetStream()
        {
            // Act.
            _wrappedReader.GetStream(_ordinal);

            // Assert.
            _innerReader.Received().GetStream(_ordinal);
        }

        [Fact]
        public void GetString_Always_CallInnerReaderGetString()
        {
            // Act.
            _wrappedReader.GetString(_ordinal);

            // Assert.
            _innerReader.Received().GetString(_ordinal);
        }

        [Fact]
        public void GetTextReader_Always_CallInnerReaderGetTextReader()
        {
            // Act.
            _wrappedReader.GetTextReader(_ordinal);

            // Assert.
            _innerReader.Received().GetTextReader(_ordinal);
        }

        [Fact]
        public void GetValue_Always_CallInnerReaderGetValue()
        {
            // Act.
            _wrappedReader.GetValue(_ordinal);

            // Assert.
            _innerReader.Received().GetValue(_ordinal);
        }

        [Fact]
        public void GetValues_Always_CallInnerReaderGetValues()
        {
            // Arrange.
            var columnValues = Faker.ThingsFaker.Create<object[]>();

            // Act.
            _wrappedReader.GetValues(columnValues);

            // Assert.
            _innerReader.Received().GetValues(columnValues);
        }

        [Fact]
        public void IsDBNull_Always_CallInnerReaderIsDBNull()
        {
            // Act.
            _wrappedReader.IsDBNull(_ordinal);

            // Assert.
            _innerReader.Received().IsDBNull(_ordinal);
        }

        [Fact]
        public async Task IsDBNullAsync_Always_CallInnerReaderIsDBNullAsync()
        {
            // Arrange.
            var cancellationToken = Faker.ThingsFaker.Create<CancellationToken>();

            // Act.
            await _wrappedReader.IsDBNullAsync(_ordinal, cancellationToken);

            // Assert.
            await _innerReader
                .Received()
                .IsDBNullAsync(_ordinal, cancellationToken)
                ;
        }

        [Fact]
        public void NextResult_Always_CallInnerReaderNextResult()
        {
            // Act.
            _wrappedReader.NextResult();

            // Assert.
            _innerReader.Received().NextResult();
        }

        [Fact]
        public async Task NextResultAsync_Always_CallInnerReaderNextResultAsync()
        {
            // Arrange.
            var cancellationToken = Faker.ThingsFaker.Create<CancellationToken>();

            // Act.
            await _wrappedReader.NextResultAsync(cancellationToken);

            // Assert.
            await _innerReader
                .Received()
                .NextResultAsync(cancellationToken)
                ;
        }

        [Fact]
        public void Read_Always_CallInnerReaderRead()
        {
            // Act.
            _wrappedReader.Read();

            // Assert.
            _innerReader.Received().Read();
        }

        [Fact]
        public async Task ReadAsync_Always_CallInnerReaderReadAsync()
        {
            // Arrange.
            var cancellationToken = Faker.ThingsFaker.Create<CancellationToken>();

            // Act.
            await _wrappedReader.ReadAsync(cancellationToken);

            // Assert.
            await _innerReader
                .Received()
                .ReadAsync(cancellationToken)
                ;
        }

        [Fact]
        public void GetEnumerator_Always_CallInnerReaderGetEnumerator()
        {
            // Act.
            _wrappedReader.GetEnumerator();

            // Assert.
            _innerReader.Received().GetEnumerator();
        }

        [Fact]
        public void GetData_Always_CallInnerReaderGetData()
        {
            // Act.
            _wrappedReader.GetData(_ordinal);

            // Assert.
            _innerReader.Received().GetData(_ordinal);
        }

        [Fact]
        public void Dispose_HasNotClosed_CloseInnerReader()
        {
            // Arrange.
            _innerReader.IsClosed.Returns(false);

            // Act.
            _wrappedReader.Dispose();

            // Assert.
            _innerReader.Received().Close();
        }

        [Fact]
        public void Dispose_Always_DisposeCommand()
        {
            // Act.
            _wrappedReader.Dispose();

            // Assert.
            _command.Received().Dispose();
        }

        [Fact]
        public void Dispose_Always_CallOnCompleted()
        {
            // Act.
            _wrappedReader.Dispose();

            // Assert.
            _onCompleted.Received().Invoke();
        }

        public void Dispose()
        {
            _innerReader.Dispose();
            _wrappedReader.Dispose();
            _wrappedCommand.Dispose();
        }
    }
}