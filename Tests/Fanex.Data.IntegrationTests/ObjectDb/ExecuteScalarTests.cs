namespace Fanex.Data.IntegrationTests.ObjectDb
{
    using System;
    using System.Collections;
    using System.Globalization;
    using System.Threading.Tasks;
    using Fanex.Data.IntegrationTests.ParameterSets;
    using Xunit;

    [Collection(nameof(IntegrationSetupCollection))]
    public class ExecuteScalarTests
    {
        private const string CountingProductsSettingKey = "OrderCountByProduct";
        private const string InputParameterName = "ProductId";
        private const string OutputParameterName = "ProductName";
        private const int TestedProductId = 1;
        private const string ExpectedProductName = "Chai";
        private const int ExpectedOrderCount = 38;

        [Fact]
        public void ExecuteScalarWithParameterSetBeingAnAnonymousObject()
        {
            // Arrange.
            var parameterSet = new
            {
                ProductId = TestedProductId
            };

            // Act.
            var actualResult = GetOrderCountByProductId(parameterSet);

            // Assert.
            Assert.Equal(ExpectedOrderCount, actualResult);
        }

        [Fact]
        public void ExecuteScalarWithParameterSetBeingAHashtable()
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [InputParameterName] = TestedProductId
            };

            // Act.
            var actualResult = GetOrderCountByProductId(parameterSet);

            // Assert.
            Assert.Equal(ExpectedOrderCount, actualResult);
        }

        [Fact]
        public void ExecuteScalarWithParameterSetBeingAStronglyTypedObject()
        {
            // Arrange.
            var parameterSet = new OrderCountByProductIdQuery
            {
                ProductId = TestedProductId
            };

            // Act.
            var actualResult = GetOrderCountByProductId(parameterSet);

            // Assert.
            Assert.Equal(ExpectedOrderCount, actualResult);
        }

        [Fact]
        public void ObserveOutputsWithParameterSetBeingAnAnonymousObject()
        {
            // Arrange.
            var parameterSet = new
            {
                ProductId = TestedProductId,
                ProductName = string.Empty
            };

            // Act.
            GetOrderCountByProductId(parameterSet);

            // Assert.
            Assert.Equal(ExpectedProductName, parameterSet.ProductName);
        }

        [Fact]
        public void ObserveOutputsWithParameterSetBeingAHashtable()
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [InputParameterName] = TestedProductId
            };

            // Act.
            GetOrderCountByProductId(parameterSet);

            // Assert.
            Assert.Equal(ExpectedProductName, parameterSet[OutputParameterName] as string);
        }

        [Fact]
        public void ObserveOutputsWithParameterSetBeingAStronglyTypedObject()
        {
            // Arrange.
            var parameterSet = new OrderCountByProductIdQuery
            {
                ProductId = TestedProductId
            };

            // Act.
            GetOrderCountByProductId(parameterSet);

            // Assert.
            Assert.Equal(ExpectedProductName, parameterSet.ProductName);
        }

        private static int GetOrderCountByProductId(object parameterSet)
        {
            var objectDb = ObjectDbFactory.CreateInstance(CountingProductsSettingKey);

            return Convert.ToInt32(objectDb.ExecuteScalar(parameterSet), CultureInfo.InvariantCulture);
        }

        [Fact]
        public void ExecuteScalarWithParametersBeingAddedManually()
        {
            // Act.
            var actualResult = GetOrderCountByProductId(TestedProductId, out _);

            // Assert.
            Assert.Equal(ExpectedOrderCount, actualResult);
        }

        [Fact]
        public void ObserveOutputsWithParametersBeingAddedManually()
        {
            // Act.
            GetOrderCountByProductId(TestedProductId, out var productName);

            // Assert.
            Assert.Equal(ExpectedProductName, productName);
        }

        private static int GetOrderCountByProductId(int productId, out string productName)
        {
            var objectDb = ObjectDbFactory.CreateInstance(CountingProductsSettingKey);

            objectDb.SetParameterValue(InputParameterName, productId);

            var count = Convert.ToInt32(objectDb.ExecuteScalar(), CultureInfo.InvariantCulture);

            productName = objectDb.GetParameterValue(OutputParameterName).ToString();

            return count;
        }

        [Fact]
        public async Task ExecuteScalarAsyncWithParameterSetBeingAnAnonymousObject()
        {
            // Arrange.
            var parameterSet = new
            {
                ProductId = TestedProductId
            };

            // Act.
            var actualResult = await GetOrderCountByProductIdAsync(parameterSet);

            // Assert.
            Assert.Equal(ExpectedOrderCount, actualResult);
        }

        [Fact]
        public async Task ExecuteScalarAsyncWithParameterSetBeingAHashtable()
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [InputParameterName] = TestedProductId
            };

            // Act.
            var actualResult = await GetOrderCountByProductIdAsync(parameterSet);

            // Assert.
            Assert.Equal(ExpectedOrderCount, actualResult);
        }

        [Fact]
        public async Task ExecuteScalarAsyncWithParameterSetBeingAStronglyTypedObject()
        {
            // Arrange.
            var parameterSet = new OrderCountByProductIdQuery
            {
                ProductId = TestedProductId
            };

            // Act.
            var actualResult = await GetOrderCountByProductIdAsync(parameterSet);

            // Assert.
            Assert.Equal(ExpectedOrderCount, actualResult);
        }

        [Fact]
        public async Task ObserveOutputsAsyncWithParameterSetBeingAnAnonymousObject()
        {
            // Arrange.
            var parameterSet = new
            {
                ProductId = TestedProductId,
                ProductName = string.Empty
            };

            // Act.
            await GetOrderCountByProductIdAsync(parameterSet);

            // Assert.
            Assert.Equal(ExpectedProductName, parameterSet.ProductName);
        }

        [Fact]
        public async Task ObserveOutputsAsyncWithParameterSetBeingAHashtable()
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [InputParameterName] = TestedProductId
            };

            // Act.
            await GetOrderCountByProductIdAsync(parameterSet);

            // Assert.
            Assert.Equal(ExpectedProductName, parameterSet[OutputParameterName] as string);
        }

        [Fact]
        public async Task ObserveOutputsAsyncWithParameterSetBeingAStronglyTypedObject()
        {
            // Arrange.
            var parameterSet = new OrderCountByProductIdQuery
            {
                ProductId = TestedProductId
            };

            // Act.
            await GetOrderCountByProductIdAsync(parameterSet);

            // Assert.
            Assert.Equal(ExpectedProductName, parameterSet.ProductName);
        }

        private static async Task<int> GetOrderCountByProductIdAsync(object parameterSet)
        {
            var objectDb = ObjectDbFactory.CreateInstance(CountingProductsSettingKey);
            var result = await objectDb.ExecuteScalarAsync(parameterSet);

            return Convert.ToInt32(result, CultureInfo.InvariantCulture);
        }

        [Fact]
        public async Task ExecuteScalarAsyncWithParameterBeingAddedManually()
        {
            // Act.
            var (actualCount, _) = await GetOrderCountByProductIdAsync(TestedProductId);

            // Assert.
            Assert.Equal(ExpectedOrderCount, actualCount);
        }

        [Fact]
        public async Task ObserveOutputsAsyncWithParametersBeingAddedManually()
        {
            // Act.
            var (_, actualProductName) = await GetOrderCountByProductIdAsync(TestedProductId);

            // Assert.
            Assert.Equal(ExpectedProductName, actualProductName);
        }

        private static async Task<(int NumberOfOrders, string ProductName)> GetOrderCountByProductIdAsync(int productId)
        {
            var objectDb = ObjectDbFactory.CreateInstance(CountingProductsSettingKey);

            objectDb.SetParameterValue(InputParameterName, productId);

            var count = Convert.ToInt32(
                await objectDb.ExecuteScalarAsync(),
                CultureInfo.InvariantCulture);
            var productName = objectDb.GetParameterValue(OutputParameterName).ToString();

            return (count, productName);
        }
    }
}