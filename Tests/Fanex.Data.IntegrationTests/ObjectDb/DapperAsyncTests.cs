namespace Fanex.Data.IntegrationTests.ObjectDb
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;
    using Fanex.Data.IntegrationTests.ParameterSets;
    using Fanex.Data.SampleData;
    using Fanex.Data.SampleData.Models;
    using Xunit;

    public partial class DapperTests
    {
        [Fact]
        public async Task QueryEntityAsyncWithSingleTypeMapping()
        {
            // Act.
            var objectDb = ObjectDbFactory.CreateInstance(QueryingExpensiveProductsSettingKey);
            var actualResult = await objectDb.QueryEntityAsync<MostExpensiveProduct>();

            // Assert.
            var expectedResult = ExpectedData.ExpectedMostExpensiveProducts.FirstOrDefault();

            Assert.Equal(expectedResult, actualResult);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(TestedOrderId)]
        [InlineData(10274)]
        [InlineData(10295)]
        public async Task QueryEntityAsyncWithParameterSetBeingAnAnonymousObject(int orderId)
        {
            // Arrange.
            var parameterSet = new
            {
                OrderId = orderId
            };

            // Act.
            var actualResult = await GetOrderAsync(parameterSet);

            // Assert.
            var expectedResult = ExpectedData.ExpectedOrders.FirstOrDefault(order => order.Id == orderId);

            Assert.Equal(expectedResult, actualResult);
        }

        [Fact]
        public async Task QueryEntityAsyncReturnsNullWhenUsingAnonymousObjectToPassInvalidParameters()
        {
            // Arrange.
            const int invalidOrderId = -1;

            var parameterSet = new
            {
                OrderId = invalidOrderId
            };

            // Act.
            var actualResult = await GetOrderAsync(parameterSet);

            // Assert.
            Assert.Null(actualResult);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(TestedOrderId)]
        [InlineData(10274)]
        [InlineData(10295)]
        public async Task QueryEntityAsyncWithParameterSetBeingAHashtable(int orderId)
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [OrderIdParameterName] = orderId
            };

            // Act.
            var actualResult = await GetOrderAsync(parameterSet);

            // Assert.
            var expectedResult = ExpectedData.ExpectedOrders.FirstOrDefault(order => order.Id == orderId);

            Assert.Equal(expectedResult, actualResult);
        }

        [Fact]
        public async Task QueryEntityAsyncReturnsNullWhenUsingHashtableToPassInvalidParameters()
        {
            // Arrange.
            const int invalidOrderId = -1;

            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [OrderIdParameterName] = invalidOrderId
            };

            // Act.
            var actualResult = await GetOrderAsync(parameterSet);

            // Assert.
            Assert.Null(actualResult);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(TestedOrderId)]
        [InlineData(10274)]
        [InlineData(10295)]
        public async Task QueryEntityAsyncWithParameterSetBeingAStronglyTypedObject(int orderId)
        {
            // Arrange.
            var parameterSet = new OrderByIdQuery
            {
                OrderId = orderId
            };

            // Act.
            var actualResult = await GetOrderAsync(parameterSet);

            // Assert.
            var expectedResult = ExpectedData.ExpectedOrders.FirstOrDefault(order => order.Id == orderId);

            Assert.Equal(expectedResult, actualResult);
        }

        [Fact]
        public async Task QueryEntityAsyncReturnsNullWhenUsingStronglyTypedObjectToPassInvalidParameters()
        {
            // Arrange.
            const int invalidOrderId = -1;

            var parameterSet = new OrderByIdQuery
            {
                OrderId = invalidOrderId
            };

            // Act.
            var actualResult = await GetOrderAsync(parameterSet);

            // Assert.
            Assert.Null(actualResult);
        }

        private static Task<Order> GetOrderAsync(object parameterSet)
            => ObjectDbFactory
                .CreateInstance(QueryingOrderByIdSettingKey)
                .QueryEntityAsync<Order, Customer, Employee, Shipper, Order>(
                    (order, customer, employee, shipper) =>
                    {
                        order.Customer = customer;
                        order.Employee = employee;
                        order.Shipper = shipper;

                        return order;
                    },
                    OrderSplitOnColumns,
                    parameterSet);

        [Fact]
        public async Task QueryAsyncFlatObjects()
        {
            // Act.
            var objectDb = ObjectDbFactory.CreateInstance(QueryingExpensiveProductsSettingKey);
            var actualResult = await objectDb.QueryAsync<MostExpensiveProduct>();

            // Assert.
            Assert.Equal(ExpectedData.ExpectedMostExpensiveProducts, actualResult);
        }

        [Fact]
        public async Task QueryAsyncWithParameterSetBeingAnAnonymousObject()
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
        public async Task QueryAsyncReturnsEmptyListWhenUsingAnonymousObjectToPassInvalidParameters()
        {
            // Arrange.
            var parameterSet = new
            {
                CustomerId = string.Empty
            };

            // Act.
            var actualResult = await GetOrdersByCustomerIdAsync(parameterSet);

            // Assert.
            Assert.Empty(actualResult);
        }

        [Fact]
        public async Task QueryAsyncWithParameterSetBeingAHashtable()
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [CustomerIdParameterName] = TestedCustomerId
            };

            // Act.
            var actualResult = await GetOrdersByCustomerIdAsync(parameterSet);

            // Assert.
            Assert.Equal(ExpectedData.ExpectedOrders, actualResult);
        }

        [Fact]
        public async Task QueryAsyncReturnsEmptyListWhenUsingHashtableToPassInvalidParameters()
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [CustomerIdParameterName] = string.Empty
            };

            // Act.
            var actualResult = await GetOrdersByCustomerIdAsync(parameterSet);

            // Assert.
            Assert.Empty(actualResult);
        }

        [Fact]
        public async Task QueryAsyncWithParameterSetBeingAStronglyTypedObject()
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
        public async Task QueryAsyncReturnsEmptyListWithParameterSetBeingAStronglyTypedObject()
        {
            // Arrange.
            var parameterSet = new OrdersByCustomerIdQuery
            {
                CustomerId = string.Empty
            };

            // Act.
            var actualResult = await GetOrdersByCustomerIdAsync(parameterSet);

            // Assert.
            Assert.Empty(actualResult);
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

        private static Task<IEnumerable<Order>> GetOrdersByCustomerIdAsync(object parameterSet)
            => ObjectDbFactory
                .CreateInstance(QueryingOrdersByCustomerIdSettingKey)
                .QueryAsync<Order, Customer, Employee, Shipper, Order>(
                    (order, customer, employee, shipper) =>
                    {
                        order.Customer = customer;
                        order.Employee = employee;
                        order.Shipper = shipper;

                        return order;
                    },
                    OrderSplitOnColumns,
                    parameterSet);

        [Fact]
        public async Task QueryMultipleAsyncWithParameterSetBeingAnAnonymousObject()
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
        public async Task QueryMultipleAsyncWithParameterSetBeingAHashtable()
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [OrderIdParameterName] = TestedOrderId
            };

            // Act.
            var actualResult = await GetOrderDetailsAsync(parameterSet);

            // Assert.
            Assert.Equal(ExpectedData.ExpectedOrderDetails, actualResult);
        }

        [Fact]
        public async Task QueryMultipleAsyncWithParameterSetBeingAStronglyTypedObject()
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
            var objectDb = ObjectDbFactory.CreateInstance(QueryingOrderDetailByIdSettingKey);
            var orderDetail = new OrderDetails();

            using var multiResultReader = await objectDb.QueryMultipleAsync(parameterSet);

            orderDetail.Order = multiResultReader.Read<Order, Customer, Employee, Shipper, Order>(
            (order, customer, employee, shipper) =>
            {
                order.Customer = customer;
                order.Employee = employee;
                order.Shipper = shipper;

                return order;
            },
            OrderSplitOnColumns).FirstOrDefault();

            orderDetail.OrderedProducts = multiResultReader.Read<OrderedProduct, Product, Supplier, Category, OrderedProduct>(
                (orderProduct, product, supplier, category) =>
                {
                    product.Supplier = supplier;
                    product.Category = category;
                    orderProduct.Product = product;

                    return orderProduct;
                },
                OrderedProductSplitOnColumns).ToList();

            return orderDetail;
        }
    }
}