namespace Fanex.Data.Tests.WrappingException
{
    using System;
    using System.Threading.Tasks;
    using AutoFixture;
    using NSubstitute;
    using Xunit;

    public sealed class MultiResultReaderTests : WrappingExceptionFixture, IDisposable
    {
        private readonly CustomMapGridReader _fakeInnerGridReader;
        private readonly IMultiResultReader _testedMultiResultReader;

        public MultiResultReaderTests()
        {
            _fakeInnerGridReader = Substitute.For<CustomMapGridReader>(FakeCommandDefinition);
            _testedMultiResultReader = new MultiResultReader(_fakeInnerGridReader, SettingKey);

            _fakeInnerGridReader.IsEmptyOrClosed.Returns(false);
        }

        [Fact]
        public void ReadFirstOrDefaultReturningDynamicObject_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadFirstOrDefault())
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedMultiResultReader.ReadFirstOrDefault());

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void ReadFirstOrDefaultWithSpecificTypeAsArgument_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadFirstOrDefault(Arg.Any<Type>()))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var observingType = typeof(object);
            var exception = Record.Exception(() => _testedMultiResultReader.ReadFirstOrDefault(observingType));

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void ReadFirstOrDefaultOfGenericType_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadFirstOrDefault<object>())
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedMultiResultReader.ReadFirstOrDefault<object>());

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task ReadFirstOrDefaultAsyncReturningDynamicObject_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadFirstOrDefaultAsync())
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedMultiResultReader.ReadFirstOrDefaultAsync())
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task ReadFirstOrDefaultAsyncWithSpecificTypeAsArgument_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadFirstOrDefaultAsync(Arg.Any<Type>()))
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var observingType = typeof(object);
            var exception = await Record
                .ExceptionAsync(() => _testedMultiResultReader.ReadFirstOrDefaultAsync(observingType))
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task ReadFirstOrDefaultAsyncOfGenericType_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadFirstOrDefaultAsync<object>())
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedMultiResultReader.ReadFirstOrDefaultAsync<object>())
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void ReadFirstReturningDynamicObject_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadFirst())
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedMultiResultReader.ReadFirst());

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void ReadFirstWithSpecificTypeAsArgument_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadFirst(Arg.Any<Type>()))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var observingType = typeof(object);
            var exception = Record.Exception(() => _testedMultiResultReader.ReadFirst(observingType));

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void ReadFirstOfGenericType_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadFirst<object>())
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedMultiResultReader.ReadFirst<object>());

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task ReadFirstAsyncReturningDynamicObject_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadFirstAsync())
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedMultiResultReader.ReadFirstAsync())
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task ReadFirstAsyncWithSpecificTypeAsArgument_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadFirstAsync(Arg.Any<Type>()))
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var observingType = typeof(object);
            var exception = await Record
                .ExceptionAsync(() => _testedMultiResultReader.ReadFirstAsync(observingType))
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task ReadFirstAsyncOfGenericType_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadFirstAsync<object>())
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedMultiResultReader.ReadFirstAsync<object>())
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void ReadSingleOrDefaultReturningDynamicObject_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadSingleOrDefault())
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedMultiResultReader.ReadSingleOrDefault());

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void ReadSingleOrDefaultWithSpecificTypeAsArgument_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadSingleOrDefault(Arg.Any<Type>()))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var observingType = typeof(object);
            var exception = Record.Exception(() => _testedMultiResultReader.ReadSingleOrDefault(observingType));

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void ReadSingleOrDefaultOfGenericType_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadSingleOrDefault<object>())
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedMultiResultReader.ReadSingleOrDefault<object>());

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task ReadSingleOrDefaultAsyncReturningDynamicObject_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadSingleOrDefaultAsync())
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedMultiResultReader.ReadSingleOrDefaultAsync())
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task ReadSingleOrDefaultAsyncWithSpecificTypeAsArgument_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadSingleOrDefaultAsync(Arg.Any<Type>()))
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var observingType = typeof(object);
            var exception = await Record
                .ExceptionAsync(() => _testedMultiResultReader.ReadSingleOrDefaultAsync(observingType))
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task ReadSingleOrDefaultAsyncOfGenericType_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadSingleOrDefaultAsync<object>())
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedMultiResultReader.ReadSingleOrDefaultAsync<object>())
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void ReadSingleReturningDynamicObject_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadSingle())
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedMultiResultReader.ReadSingle());

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void ReadSingleWithSpecificTypeAsArgument_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadSingle(Arg.Any<Type>()))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var observingType = typeof(object);
            var exception = Record.Exception(() => _testedMultiResultReader.ReadSingle(observingType));

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void ReadSingleOfGenericType_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadSingle<object>())
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedMultiResultReader.ReadSingle<object>());

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task ReadSingleAsyncReturningDynamicObject_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadSingleAsync())
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedMultiResultReader.ReadSingleAsync())
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task ReadSingleAsyncWithSpecificTypeAsArgument_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadSingleAsync(Arg.Any<Type>()))
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var observingType = typeof(object);
            var exception = await Record
                .ExceptionAsync(() => _testedMultiResultReader.ReadSingleAsync(observingType))
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task ReadSingleAsyncOfGenericType_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadSingleAsync<object>())
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedMultiResultReader.ReadSingleAsync<object>())
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public void ReadDynamicObjects_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.Read())
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedMultiResultReader.Read());

            // Assert.
            Assert.IsType<ObjectDbException>(exception);
        }

        [Fact]
        public void ReadSpecificTypedObjects_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.Read(typeof(object)))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedMultiResultReader.Read(typeof(object)));

            // Assert.
            Assert.IsType<ObjectDbException>(exception);
        }

        [Fact]
        public void ReadGenericTypedObjects_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.Read<object>())
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedMultiResultReader.Read<object>());

            // Assert.
            Assert.IsType<ObjectDbException>(exception);
        }

        [Fact]
        public void ReadWithMultiMapping2InputTypes_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var func = Faker.ThingsFaker.Create<Func<object, object, object>>();

            _fakeInnerGridReader
                .When(fake => fake.Read(func, SplitOnColumn))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedMultiResultReader.Read(func, SplitOnColumn));

            // Assert.
            Assert.IsType<ObjectDbException>(exception);
        }

        [Fact]
        public void ReadWithMultiMapping3InputTypes_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var func = Faker.ThingsFaker.Create<Func<object, object, object, object>>();

            _fakeInnerGridReader
                .When(fake => fake.Read(func, SplitOnColumn))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedMultiResultReader.Read(func, SplitOnColumn));

            // Assert.
            Assert.IsType<ObjectDbException>(exception);
        }

        [Fact]
        public void ReadWithMultiMapping4InputTypes_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var func = Faker.ThingsFaker.Create<Func<object, object, object, object, object>>();

            _fakeInnerGridReader
                .When(fake => fake.Read(func, SplitOnColumn))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedMultiResultReader.Read(func, SplitOnColumn));

            // Assert.
            Assert.IsType<ObjectDbException>(exception);
        }

        [Fact]
        public void ReadWithMultiMapping5InputTypes_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var func = Faker.ThingsFaker.Create<Func<object, object, object, object, object, object>>();

            _fakeInnerGridReader
                .When(fake => fake.Read(func, SplitOnColumn))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedMultiResultReader.Read(func, SplitOnColumn));

            // Assert.
            Assert.IsType<ObjectDbException>(exception);
        }

        [Fact]
        public void ReadWithMultiMapping6InputTypes_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var func = Faker.ThingsFaker.Create<Func<object, object, object, object, object, object, object>>();

            _fakeInnerGridReader
                .When(fake => fake.Read(func, SplitOnColumn))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedMultiResultReader.Read(func, SplitOnColumn));

            // Assert.
            Assert.IsType<ObjectDbException>(exception);
        }

        [Fact]
        public void ReadWithMultiMapping7InputTypes_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var func = Faker.ThingsFaker.Create<Func<object, object, object, object, object, object, object, object>>();

            _fakeInnerGridReader
                .When(fake => fake.Read(func, SplitOnColumn))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedMultiResultReader.Read(func, SplitOnColumn));

            // Assert.
            Assert.IsType<ObjectDbException>(exception);
        }

        [Fact]
        public void ReadWithMultiMappingNumberOfInputTypes_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            var types = new[]
            {
                typeof(object),
                typeof(object),
                typeof(object),
                typeof(object),
                typeof(object),
                typeof(object),
                typeof(object),
                typeof(object)
            };
            var func = Faker.ThingsFaker.Create<Func<object[], object>>();

            _fakeInnerGridReader
                .When(fake => fake.Read(types, func, SplitOnColumn))
                .Do(callInfo => ThrowFakeException(callInfo));

            // Act.
            var exception = Record.Exception(() => _testedMultiResultReader.Read(types, func, SplitOnColumn));

            // Assert.
            Assert.IsType<ObjectDbException>(exception);
        }

        [Fact]
        public async Task ReadDynamicObjectsAsync_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadAsync())
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedMultiResultReader.ReadAsync())
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task ReadSpecificTypedObjectsAsync_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadAsync(typeof(object)))
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedMultiResultReader.ReadAsync(typeof(object)))
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        [Fact]
        public async Task ReadGenericTypedObjectsAsync_ExceptionOccurs_ThrowObjectDbException()
        {
            // Arrange.
            _fakeInnerGridReader
                .When(fake => fake.ReadAsync<object>())
                .Do(callInfo => ThrowFakeExceptionAsync(callInfo));

            // Act.
            var exception = await Record
                .ExceptionAsync(() => _testedMultiResultReader.ReadAsync<object>())
                ;

            // Assert.
            AssertObjectDbException(exception);
        }

        public void Dispose()
        {
            _fakeInnerGridReader.Dispose();
            _testedMultiResultReader.Dispose();
        }
    }
}