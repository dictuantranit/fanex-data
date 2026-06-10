namespace Fanex.Data.IntegrationTests.ObjectDb
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Threading.Tasks;
    using Fanex.Data.IntegrationTests.ParameterSets;
    using Fanex.Data.SampleData.Models;
    using Xunit;

    public partial class DataReaderTests
    {
        [Fact]
        public async Task ReadAsyncOneRowWithParameterSetBeingAnAnonymousObject()
        {
            // Arrange.
            var parameterSet = new
            {
                OrderId = TestedOrderId
            };

            // Act.
            var actualResult = await GetOrderAsync(parameterSet);

            // Assert.
            Assert.Equal(_expectedFirstOrder, actualResult);
        }

        [Fact]
        public async Task ReadAsyncOneRowWithParameterSetBeingAHashtable()
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [OrderIdParameterName] = TestedOrderId
            };

            // Act.
            var actualResult = await GetOrderAsync(parameterSet);

            // Assert.
            Assert.Equal(_expectedFirstOrder, actualResult);
        }

        [Fact]
        public async Task ReadAsyncOneRowWithParameterSetBeingAStronglyTypedObject()
        {
            // Arrange.
            var parameterSet = new OrderByIdQuery
            {
                OrderId = TestedOrderId
            };

            // Act.
            var actualResult = await GetOrderAsync(parameterSet);

            // Assert.
            Assert.Equal(_expectedFirstOrder, actualResult);
        }

        private static async Task<Order> GetOrderAsync(object parameterSet)
        {
            var objectDb = ObjectDbFactory.CreateInstance(GettingOrderByIdSettingKey);
            using var reader = await objectDb.ExecuteReaderAsync(parameterSet);

            reader.Read();

            return ReadOrder(reader);
        }

        [Fact]
        public async Task ReadAsyncMultipleRowsWithParameterSetBeingAnAnonymousObject()
        {
            // Arrange.
            var parameterSet = new
            {
                CustomerId = TestedCustomerId
            };

            // Act.
            var actualResult = await GetOrdersByCustomerIdAsync(parameterSet);

            // Assert.
            Assert.Equal(_expectedOrders, actualResult);
        }

        [Fact]
        public async Task ReadAsyncMultipleRowsWithParameterSetBeingAHashtable()
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [CustomerIdParameterName] = TestedCustomerId
            };

            // Act.
            var actualResult = await GetOrdersByCustomerIdAsync(parameterSet);

            // Assert.
            Assert.Equal(_expectedOrders, actualResult);
        }

        [Fact]
        public async Task ReadAsyncMultipleRowsWithParameterSetBeingAStronglyTypedObject()
        {
            // Arrange.
            var parameterSet = new OrdersByCustomerIdQuery
            {
                CustomerId = TestedCustomerId
            };

            // Act.
            var actualResult = await GetOrdersByCustomerIdAsync(parameterSet);

            // Assert.
            Assert.Equal(_expectedOrders, actualResult);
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
                [CustomerIdParameterName] = TestedCustomerId
            };

            // Act.
            await GetOrdersByCustomerIdAsync(parameterSet);

            // Assert.
            var actualNumberOfOrders = Convert.ToInt32(parameterSet[NumberOfOrdersParameterName], CultureInfo.InvariantCulture);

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
            var orders = new List<Order>();

            using var reader = await objectDb.ExecuteReaderAsync(parameterSet);

            while (reader.Read())
            {
                var order = ReadOrder(reader);

                orders.Add(order);
            }

            return orders;
        }

        [Fact]
        public async Task ReadMultipleRowsAsyncWithParametersBeingAddedManually()
        {
            // Act.
            var (actualResult, _) = await GetOrdersByCustomerIdAsync(TestedCustomerId);

            // Assert.
            Assert.Equal(_expectedOrders, actualResult);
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

            objectDb.SetParameterValue(CustomerIdParameterName, customerId);

            using (var reader = await objectDb.ExecuteReaderAsync())
            {
                while (reader.Read())
                {
                    var order = ReadOrder(reader);

                    orders.Add(order);
                }
            }

            var count = Convert.ToInt32(objectDb.GetParameterValue(NumberOfOrdersParameterName), CultureInfo.InvariantCulture);

            return (orders, count);
        }

        [Fact]
        public async Task ReadMultipleTablesAsyncWithParameterSetBeingAnAnonymousObject()
        {
            // Arrange.
            var parameterSet = new
            {
                OrderId = TestedOrderId
            };

            // Act.
            var actualResult = await GetOrderDetailsAsync(parameterSet);

            // Assert.
            Assert.Equal(_expectedOrderDetails, actualResult);
        }

        [Fact]
        public async Task ReadMultipleTablesAsyncWithParameterSetBeingAHashtable()
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [OrderIdParameterName] = TestedOrderId
            };

            // Act.
            var actualResult = await GetOrderDetailsAsync(parameterSet);

            // Assert.
            Assert.Equal(_expectedOrderDetails, actualResult);
        }

        [Fact]
        public async Task ReadMultipleTablesAsyncWithParameterSetBeingAStronglyTypedObject()
        {
            // Arrange.
            var parameterSet = new OrderByIdQuery
            {
                OrderId = TestedOrderId
            };

            // Act.
            var actualResult = await GetOrderDetailsAsync(parameterSet);

            // Assert.
            Assert.Equal(_expectedOrderDetails, actualResult);
        }

        private static async Task<OrderDetails> GetOrderDetailsAsync(object parameterSet)
        {
            var objectDb = ObjectDbFactory.CreateInstance(GettingOrderDetailsSettingKey);
            var orderDetail = new OrderDetails();

            using var reader = await objectDb.ExecuteReaderAsync(parameterSet);

            while (reader.Read())
            {
                orderDetail.Order = ReadOrder(reader);
            }

            if (reader.NextResult())
            {
                var orderedProducts = new List<OrderedProduct>();

                while (reader.Read())
                {
                    var orderedProduct = ReadOrderedProduct(reader);

                    orderedProducts.Add(orderedProduct);
                }

                orderDetail.OrderedProducts = orderedProducts;
            }

            return orderDetail;
        }
    }
}