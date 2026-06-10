namespace Fanex.Data.IntegrationTests.ObjectDb
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Fanex.Data.SampleData;
    using Fanex.Data.SampleData.Models;
    using Xunit;

    [Collection(nameof(IntegrationSetupCollection))]
    public sealed class MultiReaderTests : IDisposable
    {
        private const int InvalidCategoryId = -1;

        private readonly Category _firstExpectedResult;
        private readonly IEnumerable<Category> _expectedResult;
        private readonly IObjectDb _objectDb;

        private IMultiResultReader _multiReader;

        public MultiReaderTests()
        {
            const string settingKey = "GetProductByCategoryID";
            const int testedCategoryId = 4;

            _firstExpectedResult = ExpectedData.ExpectedCategories.FirstOrDefault(category => category.Id == testedCategoryId);
            _expectedResult = new List<Category> { _firstExpectedResult };

            _objectDb = ObjectDbFactory.CreateInstance(settingKey);
            _multiReader = _objectDb.QueryMultiple(new { CategoryId = testedCategoryId });
        }

        [Fact]
        public void ReadDynamicObjects()
        {
            // Act.
            var actualResult = _multiReader.Read();

            // Assert.
            Assert.NotEmpty(actualResult);
        }

        [Fact]
        public void ReadDynamicObjectsReturnsEmptyListWhenStoredProcedureReturnsNothing()
        {
            // Arrange.
            _multiReader = _objectDb.Reset().QueryMultiple(new { CategoryId = InvalidCategoryId });

            // Act.
            var actualResult = _multiReader.Read();

            // Assert.
            Assert.Empty(actualResult);
        }

        [Fact]
        public void ReadDynamicObjectsReturnsEmptyListWhenNumberOfResultSetDoesNotMeetExpectation()
        {
            // Arrange.
            Assert.NotNull(_multiReader.ReadSingle<Category>());
            Assert.NotEmpty(_multiReader.Read<Product>());

            // Act.
            var actualResult = _multiReader.Read();

            // Assert.
            Assert.Empty(actualResult);
        }

        [Fact]
        public void ReadObjectsOfSpecificType()
        {
            // Act.
            var actualResult = _multiReader.Read(typeof(Category));

            // Assert.
            Assert.NotEmpty(actualResult);
        }

        [Fact]
        public void ReadObjectsOfSpecificTypeReturnsEmptyListWhenStoredProcedureReturnsNothing()
        {
            // Arrange.
            _multiReader = _objectDb.Reset().QueryMultiple(new { CategoryId = InvalidCategoryId });

            // Act.
            var actualResult = _multiReader.Read(typeof(QuickOrder));

            // Assert.
            Assert.Empty(actualResult);
        }

        [Fact]
        public void ReadObjectsOfSpecificTypeReturnsEmptyListWhenNumberOfResultSetDoesNotMeetExpectation()
        {
            // Arrange.
            Assert.NotNull(_multiReader.ReadSingle<Category>());
            Assert.NotEmpty(_multiReader.Read<Product>());

            // Act.
            var actualResult = _multiReader.Read(typeof(OrderedProduct));

            // Assert.
            Assert.Empty(actualResult);
        }

        [Fact]
        public void ReadGenericTypedObjects()
        {
            // Act.
            var actualResult = _multiReader.Read<Category>();

            // Assert.
            Assert.Equal(_expectedResult, actualResult);
        }

        [Fact]
        public void ReadGenericTypedObjectsReturnsEmptyListWhenStoredProcedureReturnsNothing()
        {
            // Arrange.
            _multiReader = _objectDb.Reset().QueryMultiple(new { CategoryId = InvalidCategoryId });

            // Act.
            var actualResult = _multiReader.Read<QuickOrder>();

            // Assert.
            Assert.Empty(actualResult);
        }

        [Fact]
        public void ReadGenericTypedObjectsReturnsEmptyListWhenNumberOfResultSetDoesNotMeetExpectation()
        {
            // Arrange.
            Assert.NotNull(_multiReader.ReadSingle<Category>());
            Assert.NotEmpty(_multiReader.Read<Product>());

            // Act.
            var actualResult = _multiReader.Read<OrderedProduct>();

            // Assert.
            Assert.Empty(actualResult);
        }

        [Fact]
        public async Task ReadAsyncDynamicObject()
        {
            // Act.
            var actualResult = await _multiReader.ReadAsync();

            // Assert.
            Assert.NotEmpty(actualResult);
        }

        [Fact]
        public async Task ReadAsyncDynamicObjectsReturnsEmptyListWhenStoredProcedureReturnsNothing()
        {
            // Arrange.
            _multiReader = await _objectDb.Reset().QueryMultipleAsync(new { CategoryId = InvalidCategoryId });

            // Act.
            var actualResult = await _multiReader.ReadAsync();

            // Assert.
            Assert.Empty(actualResult);
        }

        [Fact]
        public async Task ReadAsyncDynamicObjectsReturnsEmptyListWhenNumberOfResultSetDoesNotMeetExpectation()
        {
            // Arrange.
            Assert.NotNull(await _multiReader.ReadSingleAsync<Category>());
            Assert.NotEmpty(await _multiReader.ReadAsync<Product>());

            // Act.
            var actualResult = await _multiReader.ReadAsync();

            // Assert.
            Assert.Empty(actualResult);
        }

        [Fact]
        public async Task ReadAsyncObjectsOfSpecificType()
        {
            // Act.
            var actualResult = await _multiReader.ReadAsync(typeof(Category));

            // Assert.
            Assert.NotEmpty(actualResult);
        }

        [Fact]
        public async Task ReadAsyncObjectsOfSpecificTypeReturnsEmptyListWhenStoredProcedureReturnsNothing()
        {
            // Arrange.
            _multiReader = await _objectDb.Reset().QueryMultipleAsync(new { CategoryId = InvalidCategoryId });

            // Act.
            var actualResult = await _multiReader.ReadAsync(typeof(QuickOrder));

            // Assert.
            Assert.Empty(actualResult);
        }

        [Fact]
        public async Task ReadAsyncObjectsOfSpecificTypeReturnsEmptyListWhenNumberOfResultSetDoesNotMeetExpectation()
        {
            // Arrange.
            Assert.NotNull(await _multiReader.ReadSingleAsync<Category>());
            Assert.NotEmpty(await _multiReader.ReadAsync<Product>());

            // Act.
            var actualResult = await _multiReader.ReadAsync(typeof(OrderedProduct));

            // Assert.
            Assert.Empty(actualResult);
        }

        [Fact]
        public async Task ReadAsyncGenericTypedObjects()
        {
            // Act.
            var actualResult = await _multiReader.ReadAsync<Category>();

            // Assert.
            Assert.Equal(_expectedResult, actualResult);
        }

        [Fact]
        public async Task ReadAsyncGenericTypedObjectsReturnsEmptyListWhenStoredProcedureReturnsNothing()
        {
            // Arrange.
            _multiReader = await _objectDb.Reset().QueryMultipleAsync(new { CategoryId = InvalidCategoryId });

            // Act.
            var actualResult = await _multiReader.ReadAsync<QuickOrder>();

            // Assert.
            Assert.Empty(actualResult);
        }

        [Fact]
        public async Task ReadAsyncGenericTypedObjectsReturnsEmptyListWhenNumberOfResultSetDoesNotMeetExpectation()
        {
            // Arrange.
            Assert.NotNull(await _multiReader.ReadSingleAsync<Category>());
            Assert.NotEmpty(await _multiReader.ReadAsync<Product>());

            // Act.
            var actualResult = await _multiReader.ReadAsync<OrderedProduct>();

            // Assert.
            Assert.Empty(actualResult);
        }

        [Fact]
        public void ReadFirstDynamicObject()
        {
            // Act.
            var actualResult = _multiReader.ReadFirst();

            // Assert.
            Assert.NotNull(actualResult);
        }

        [Fact]
        public void ReadFirstObjectOfSpecificType()
        {
            // Act.
            var actualResult = _multiReader.ReadFirst(typeof(Category));

            // Assert.
            Assert.NotNull(actualResult);
        }

        [Fact]
        public void ReadFirstGenericTypedObject()
        {
            // Act.
            var actualResult = _multiReader.ReadFirst<Category>();

            // Assert.
            Assert.Equal(_firstExpectedResult, actualResult);
        }

        [Fact]
        public async Task ReadFirstAsyncDynamicObject()
        {
            // Act.
            var actualResult = await _multiReader.ReadFirstAsync();

            // Assert.
            Assert.NotNull(actualResult);
        }

        [Fact]
        public async Task ReadFirstAsyncObjectOfSpecificType()
        {
            // Act.
            var actualResult = await _multiReader.ReadFirstAsync(typeof(Category));

            // Assert.
            Assert.NotNull(actualResult);
        }

        [Fact]
        public async Task ReadFirstAsyncGenericTypedObject()
        {
            // Act.
            var actualResult = await _multiReader.ReadFirstAsync<Category>();

            // Assert.
            Assert.Equal(_firstExpectedResult, actualResult);
        }

        [Fact]
        public void ReadFirstOrDefaultDynamicObject()
        {
            // Act.
            var actualResult = _multiReader.ReadFirstOrDefault();

            // Assert.
            Assert.NotNull(actualResult);
        }

        [Fact]
        public void ReadFirstOrDefaultObjectOfSpecificType()
        {
            // Act.
            var actualResult = _multiReader.ReadFirstOrDefault(typeof(Category));

            // Assert.
            Assert.NotNull(actualResult);
        }

        [Fact]
        public void ReadFirstOrDefaultGenericTypedObject()
        {
            // Act.
            var actualResult = _multiReader.ReadFirstOrDefault<Category>();

            // Assert.
            Assert.Equal(_firstExpectedResult, actualResult);
        }

        [Fact]
        public async Task ReadFirstOrDefaultAsyncDynamicObject()
        {
            // Act.
            var actualResult = await _multiReader.ReadFirstOrDefaultAsync();

            // Assert.
            Assert.NotNull(actualResult);
        }

        [Fact]
        public async Task ReadFirstOrDefaultAsyncObjectOfSpecificType()
        {
            // Act.
            var actualResult = await _multiReader
                .ReadFirstOrDefaultAsync(typeof(Category));

            // Assert.
            Assert.NotNull(actualResult);
        }

        [Fact]
        public async Task ReadFirstOrDefaultAsyncGenericTypedObject()
        {
            // Act.
            var actualResult = await _multiReader
                .ReadFirstOrDefaultAsync<Category>();

            // Assert.
            Assert.Equal(_firstExpectedResult, actualResult);
        }

        [Fact]
        public void ReadSingleReturningDynamicObject()
        {
            // Act.
            var actualResult = _multiReader.ReadSingle();

            // Assert.
            Assert.NotNull(actualResult);
        }

        [Fact]
        public void ReadSingleObjectOfSpecificType()
        {
            // Act.
            var actualResult = _multiReader.ReadSingle(typeof(Category));

            // Assert.
            Assert.NotNull(actualResult);
        }

        [Fact]
        public void ReadSingleGenericTypedObject()
        {
            // Act.
            var actualResult = _multiReader.ReadSingle<Category>();

            // Assert.
            Assert.Equal(_firstExpectedResult, actualResult);
        }

        [Fact]
        public async Task ReadSingleAsyncReturningDynamicObject()
        {
            // Act.
            var actualResult = await _multiReader.ReadSingleAsync();

            // Assert.
            Assert.NotNull(actualResult);
        }

        [Fact]
        public async Task ReadSingleAsyncObjectOfSpecificType()
        {
            // Act.
            var actualResult = await _multiReader
                .ReadSingleAsync(typeof(Category));

            // Assert.
            Assert.NotNull(actualResult);
        }

        [Fact]
        public async Task ReadSingleAsyncGenericTypedObject()
        {
            // Act.
            var actualResult = await _multiReader
                .ReadSingleAsync<Category>();

            // Assert.
            Assert.Equal(_firstExpectedResult, actualResult);
        }

        [Fact]
        public void ReadSingleOrDefaultReturningDynamicObject()
        {
            // Act.
            var actualResult = _multiReader.ReadSingleOrDefault();

            // Assert.
            Assert.NotNull(actualResult);
        }

        [Fact]
        public void ReadSingleOrDefaultObjectOfSpecificType()
        {
            // Act.
            var actualResult = _multiReader.ReadSingleOrDefault(typeof(Category));

            // Assert.
            Assert.NotNull(actualResult);
        }

        [Fact]
        public void ReadSingleOrDefaultGenericTypedObject()
        {
            // Act.
            var actualResult = _multiReader.ReadSingleOrDefault<Category>();

            // Assert.
            Assert.Equal(_firstExpectedResult, actualResult);
        }

        [Fact]
        public async Task ReadSingleOrDefaultAsyncReturningDynamicObject()
        {
            // Act.
            var actualResult = await _multiReader.ReadSingleOrDefaultAsync();

            // Assert.
            Assert.NotNull(actualResult);
        }

        [Fact]
        public async Task ReadSingleOrDefaultAsyncObjectOfSpecificType()
        {
            // Act.
            var actualResult = await _multiReader
                .ReadSingleOrDefaultAsync(typeof(Category));

            // Assert.
            Assert.NotNull(actualResult);
        }

        [Fact]
        public async Task ReadSingleOrDefaultAsyncGenericTypedObject()
        {
            // Act.
            var actualResult = await _multiReader
                .ReadSingleOrDefaultAsync<Category>();

            // Assert.
            Assert.Equal(_firstExpectedResult, actualResult);
        }

        [Fact]
        public void ReadAllObjects()
        {
            // Act.
            var category = _multiReader.ReadSingle<Category>();
            var products= _multiReader.Read<Product>();

            // Assert.
            Assert.Equal(_firstExpectedResult, category);
            // Assert.
            Assert.NotEmpty(products);
        }


        public void Dispose()
        {
            _multiReader.Dispose();
            _multiReader = null;
        }
    }
}