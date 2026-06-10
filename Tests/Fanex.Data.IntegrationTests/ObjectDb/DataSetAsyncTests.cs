namespace Fanex.Data.IntegrationTests.ObjectDb
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;
    using Fanex.Data.IntegrationTests.ParameterSets;
    using Fanex.Data.SampleData;
    using Fanex.Data.SampleData.Models;
    using Xunit;

    public partial class DataSetTests
    {
        [Fact]
        public async Task ReadDataSetAsyncWithParameterSetBeingAnAnonymousObject()
        {
            // Arrange.
            var parameterSet = new
            {
                CustomerId = TestedCustomerId
            };

            // Act.
            var actualResult = await GetOrdersByCustomerIdAsync(parameterSet);

            // Assert.
            Assert.Equal(ExpectedData.ExpectedOrders, actualResult);
        }

        [Fact]
        public async Task ReadDataSetAsyncWithParameterSetBeingAHashtable()
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [InputParameterName] = TestedCustomerId
            };

            // Act.
            var actualResult = await GetOrdersByCustomerIdAsync(parameterSet);

            // Assert.
            Assert.Equal(ExpectedData.ExpectedOrders, actualResult);
        }

        [Fact]
        public async Task ReadDataSetAsyncWithParameterSetBeingAStronglyTypedObject()
        {
            // Arrange.
            var parameterSet = new OrdersByCustomerIdQuery
            {
                CustomerId = TestedCustomerId
            };

            // Act.
            var actualResult = await GetOrdersByCustomerIdAsync(parameterSet);

            // Assert.
            Assert.Equal(ExpectedData.ExpectedOrders, actualResult);
        }

        [Fact]
        public async Task ObserveOutputsAsyncWithParameterSetBeingAnAnonymousObject()
        {
            // Arrange.
            var parameterSet = new
            {
                CustomerId = TestedCustomerId,
                NumberOfRows = 0
            };

            // Act.
            await GetOrdersByCustomerIdAsync(parameterSet);

            // Assert.
            Assert.Equal(ExpectedNumberOfOrders, parameterSet.NumberOfRows);
        }

        [Fact]
        public async Task ObserveOutputsAsyncWithParameterSetBeingAHashtable()
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [InputParameterName] = TestedCustomerId
            };

            // Act.
            await GetOrdersByCustomerIdAsync(parameterSet);

            // Assert.
            var actualNumberOfOrders = Convert.ToInt32(parameterSet[OutputParameterName], CultureInfo.InvariantCulture);

            Assert.Equal(ExpectedNumberOfOrders, actualNumberOfOrders);
        }

        [Fact]
        public async Task ObserveOutputsAsyncWithParameterSetBeingAStronglyTypedObject()
        {
            // Arrange.
            var parameterSet = new OrdersByCustomerIdQuery
            {
                CustomerId = TestedCustomerId
            };

            // Act.
            await GetOrdersByCustomerIdAsync(parameterSet);

            // Assert.
            Assert.Equal(ExpectedNumberOfOrders, parameterSet.Count);
        }

        private static async Task<IEnumerable<Order>> GetOrdersByCustomerIdAsync(object parameterSet)
        {
            var objectDb = ObjectDbFactory.CreateInstance(QueryingOrdersByCustomerIdSettingKey);

            using var dataSet = await objectDb.ExecuteDataSetAsync(parameterSet);

            var dataTable = dataSet.Tables[0];

            return (from DataRow dataRow in dataTable.Rows select ReadOrder(dataRow)).ToList();
        }

        [Fact]
        public async Task ReadDataSetAsyncWithParametersBeingAddedManually()
        {
            // Act.
            var (actualOrders, _) = await GetOrdersByCustomerIdAsync(TestedCustomerId);

            // Assert.
            Assert.Equal(ExpectedData.ExpectedOrders, actualOrders);
        }

        [Fact]
        public async Task ObserveOutputsAsyncWithParametersBeingAddedManually()
        {
            // Act.
            var (_, actualOutput) = await GetOrdersByCustomerIdAsync(TestedCustomerId);

            // Assert.
            Assert.Equal(ExpectedNumberOfOrders, actualOutput);
        }

        private static async Task<(IEnumerable<Order> Orders, int NumberOfOrders)> GetOrdersByCustomerIdAsync(string customerId)
        {
            var objectDb = ObjectDbFactory.CreateInstance(QueryingOrdersByCustomerIdSettingKey);
            var orders = new List<Order>();

            objectDb.SetParameterValue(InputParameterName, customerId);

            using (var dataSet = await objectDb.ExecuteDataSetAsync())
            {
                var dataTable = dataSet.Tables[0];

                orders.AddRange(from DataRow dataRow in dataTable.Rows select ReadOrder(dataRow));
            }

            var count = Convert.ToInt32(objectDb.GetParameterValue(OutputParameterName), CultureInfo.InvariantCulture);

            return (orders, count);
        }

        [Fact]
        public async Task ReadMultipleDataSetsAsyncWithParameterSetBeingAnAnonymousObject()
        {
            // Arrange.
            var parameterSet = new
            {
                OrderId = TestedOrderId
            };

            // Act.
            var actualResult = await GetOrderDetailsAsync(parameterSet);

            // Assert.
            Assert.Equal(ExpectedData.ExpectedOrderDetails, actualResult);
        }

        [Fact]
        public async Task ReadMultipleDataSetsAsyncWithParameterSetBeingAHashtable()
        {
            // Arrange.
            const string inputParameterName = "orderId";

            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [inputParameterName] = TestedOrderId
            };

            // Act.
            var actualResult = await GetOrderDetailsAsync(parameterSet);

            // Assert.
            Assert.Equal(ExpectedData.ExpectedOrderDetails, actualResult);
        }

        [Fact]
        public async Task ReadMultipleDataSetsAsyncWithParameterSetBeingAStronglyTypedObject()
        {
            // Arrange.
            var parameterSet = new OrderByIdQuery
            {
                OrderId = TestedOrderId
            };

            // Act.
            var actualResult = await GetOrderDetailsAsync(parameterSet);

            // Assert.
            Assert.Equal(ExpectedData.ExpectedOrderDetails, actualResult);
        }

        private static async Task<OrderDetails> GetOrderDetailsAsync(object parameterSet)
        {
            var objectDb = ObjectDbFactory.CreateInstance(GettingOrderDetailsSettingKey);

            using var dataSet = await objectDb.ExecuteDataSetAsync(parameterSet);

            var dataTable = dataSet.Tables[0];
            var dataRow = dataTable.Rows[0];
            var orderDetail = new OrderDetails
            {
                Order = ReadOrder(dataRow)
            };

            dataTable = dataSet.Tables[1];

            var orderedProducts = (from DataRow row in dataTable.Rows select ReadOrderedProduct(row)).ToList();

            orderDetail.OrderedProducts = orderedProducts;

            return orderDetail;
        }
    }
}