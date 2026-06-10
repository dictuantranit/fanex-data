namespace Fanex.Data.Tests.WrappingException
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using AutoFixture;
    using Fanex.Data.Tests.Mocks;
    using NSubstitute;
    using Xunit;

    public sealed class ObjectDbTests : WrappingExceptionFixture, IDisposable
    {
        private readonly IObjectDb _testedObjectDb;

        public ObjectDbTests()
            => _testedObjectDb = new ObjectDbMock(FakeRunner, SettingKey, FakeCommandDefinition);

        [Fact]
        public void ExecuteDataSet_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            FakeRunner
                .When(fake => fake.ExecuteDataSet(FakeCommandDefinition))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedObjectDb.ExecuteDataSet());

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task ExecuteDataSetAsync_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            FakeRunner
                .When(fake => fake.ExecuteDataSetAsync(FakeCommandDefinition))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedObjectDb.ExecuteDataSetAsync())
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void ExecuteNonQuery_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            FakeRunner
                .When(fake => fake.ExecuteNonQuery(FakeCommandDefinition))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedObjectDb.ExecuteNonQuery());

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task ExecuteNonQueryAsync_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            FakeRunner
                .When(fake => fake.ExecuteNonQueryAsync(FakeCommandDefinition))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedObjectDb.ExecuteNonQueryAsync())
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void ExecuteReader_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            FakeRunner
                .When(fake => fake.ExecuteReader(FakeCommandDefinition))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedObjectDb.ExecuteReader());

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task ExecuteReaderAsync_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            FakeRunner
                .When(fake => fake.ExecuteReaderAsync(FakeCommandDefinition))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedObjectDb.ExecuteReaderAsync())
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void ExecuteScalar_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            FakeRunner
                .When(fake => fake.ExecuteScalar(FakeCommandDefinition))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedObjectDb.ExecuteScalar());

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task ExecuteScalarAsync_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            FakeRunner
                .When(fake => fake.ExecuteScalarAsync(FakeCommandDefinition))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedObjectDb.ExecuteScalarAsync())
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void AssignParamValues_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var parameterSet = Faker.ThingsFaker.Create<Dictionary<string, string>>();

            // Act.
            var exception = Record.Exception(() => _testedObjectDb.AssignParamValues(parameterSet));

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void SetParameterValue_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var doesNotExistParameterName = Faker.ThingsFaker.Create<string>();
            var anyParameterValue = Faker.ThingsFaker.Create<object>();

            // Act.
            var exception = Record.Exception(() => _testedObjectDb.SetParameterValue(doesNotExistParameterName, anyParameterValue));

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void SetParameterValues_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var unexpectedParameterValues = Faker.ThingsFaker.Create<object[]>();

            // Act.
            var exception = Record.Exception(() => _testedObjectDb.SetParameterValues(unexpectedParameterValues));

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void QueryFlatObjects_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            FakeRunner
                .When(fake => fake.Query<object>(FakeCommandDefinition))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedObjectDb.Query<object>());

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void QueryWithMultiMapping2InputTypes_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var func = Faker.ThingsFaker.Create<Func<object, object, object>>();

            FakeRunner
                .When(fake => fake.Query(FakeCommandDefinition, func, SplitOnColumn))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedObjectDb.Query(func, SplitOnColumn));

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void QueryWithMultiMapping3InputTypes_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var func = Faker.ThingsFaker.Create<Func<object, object, object, object>>();

            FakeRunner
                .When(fake => fake.Query(FakeCommandDefinition, func, SplitOnColumn))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedObjectDb.Query(func, SplitOnColumn));

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void QueryWithMultiMapping4InputTypes_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var func = Faker.ThingsFaker.Create<Func<object, object, object, object, object>>();

            FakeRunner
                .When(fake => fake.Query(FakeCommandDefinition, func, SplitOnColumn))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedObjectDb.Query(func, SplitOnColumn));

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void QueryWithMultiMapping5InputTypes_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var func = Faker.ThingsFaker.Create<Func<object, object, object, object, object, object>>();

            FakeRunner
                .When(fake => fake.Query(FakeCommandDefinition, func, SplitOnColumn))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedObjectDb.Query(func, SplitOnColumn));

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void QueryWithMultiMapping6InputTypes_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var func = Faker.ThingsFaker.Create<Func<object, object, object, object, object, object, object>>();

            FakeRunner
                .When(fake => fake.Query(FakeCommandDefinition, func, SplitOnColumn))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedObjectDb.Query(func, SplitOnColumn));

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void QueryWithMultiMapping7InputTypes_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var func = Faker.ThingsFaker.Create<Func<object, object, object, object, object, object, object, object>>();

            FakeRunner
                .When(fake => fake.Query(FakeCommandDefinition, func, SplitOnColumn))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedObjectDb.Query(func, SplitOnColumn));

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void QueryWithMultiMappingNumberOfInputTypes_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var types = new[] { typeof(object), typeof(object), typeof(object) };
            var func = Faker.ThingsFaker.Create<Func<object[], object>>();

            FakeRunner
                .When(fake => fake.Query(FakeCommandDefinition, types, func, SplitOnColumn))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedObjectDb.Query(types, func, SplitOnColumn));

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task QueryAsyncFlatObjects_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            FakeRunner
                .When(fake => fake.QueryAsync<object>(FakeCommandDefinition))
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedObjectDb.QueryAsync<object>())
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task QueryAsyncWithMultiMapping2InputTypes_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var func = Faker.ThingsFaker.Create<Func<object, object, object>>();

            FakeRunner
                .When(fake => fake.QueryAsync(FakeCommandDefinition, func, SplitOnColumn))
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedObjectDb.QueryAsync(func, SplitOnColumn))
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task QueryAsyncWithMultiMapping3InputTypes_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var func = Faker.ThingsFaker.Create<Func<object, object, object, object>>();

            FakeRunner
                .When(fake => fake.QueryAsync(FakeCommandDefinition, func, SplitOnColumn))
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedObjectDb.QueryAsync(func, SplitOnColumn))
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task QueryAsyncWithMultiMapping4InputTypes_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var func = Faker.ThingsFaker.Create<Func<object, object, object, object, object>>();

            FakeRunner
                .When(fake => fake.QueryAsync(FakeCommandDefinition, func, SplitOnColumn))
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedObjectDb.QueryAsync(func, SplitOnColumn))
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task QueryAsyncWithMultiMapping5InputTypes_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var func = Faker.ThingsFaker.Create<Func<object, object, object, object, object, object>>();

            FakeRunner
                .When(fake => fake.QueryAsync(FakeCommandDefinition, func, SplitOnColumn))
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedObjectDb.QueryAsync(func, SplitOnColumn))
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task QueryAsyncWithMultiMapping6InputTypes_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var func = Faker.ThingsFaker.Create<Func<object, object, object, object, object, object, object>>();

            FakeRunner
                .When(fake => fake.QueryAsync(FakeCommandDefinition, func, SplitOnColumn))
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedObjectDb.QueryAsync(func, SplitOnColumn))
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task QueryAsyncWithMultiMapping7InputTypes_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var func = Faker.ThingsFaker.Create<Func<object, object, object, object, object, object, object, object>>();

            FakeRunner
                .When(fake => fake.QueryAsync(FakeCommandDefinition, func, SplitOnColumn))
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedObjectDb.QueryAsync(func, SplitOnColumn))
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task QueryAsyncWithMultiMappingNumberOfInputTypes_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var types = new[] { typeof(object), typeof(object), typeof(object) };
            var func = Faker.ThingsFaker.Create<Func<object[], object>>();

            FakeRunner
                .When(fake => fake.QueryAsync(FakeCommandDefinition, types, func, SplitOnColumn))
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedObjectDb.QueryAsync(types, func, SplitOnColumn))
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void QueryMultiple_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            FakeRunner
                .When(fake => fake.QueryMultiple(FakeCommandDefinition))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedObjectDb.QueryMultiple());

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task QueryMultipleAsync_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            FakeRunner
                .When(fake => fake.QueryMultipleAsync(FakeCommandDefinition))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedObjectDb.QueryMultipleAsync())
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        public void Dispose()
            => _testedObjectDb.Dispose();
    }
}