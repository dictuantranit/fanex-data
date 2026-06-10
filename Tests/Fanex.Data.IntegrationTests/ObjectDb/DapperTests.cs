namespace Fanex.Data.IntegrationTests.ObjectDb
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using Fanex.Data.IntegrationTests.ParameterSets;
    using Fanex.Data.SampleData;
    using Fanex.Data.SampleData.Models;
    using Xunit;

    [Collection(nameof(IntegrationSetupCollection))]
    public partial class DapperTests
    {
        private const string QueryingExpensiveProductsSettingKey = "TenMostExpensiveProducts";

        private const string QueryingOrderByIdSettingKey = "OrderById";
        private const string OrderIdParameterName = "OrderId";
        private const int TestedOrderId = 10248;

        private const string QueryingOrdersByCustomerIdSettingKey = "OrdersByCustomerId";
        private const string CustomerIdParameterName = "CustomerId";
        private const string TestedCustomerId = "VINET";
        private const string NumberOfOrdersParameterName = "NumberOfRows";
        private const int ExpectedNumberOfOrders = 5;

        private const string QueryingOrderDetailByIdSettingKey = "OrderDetailsByOrderId";
        private const string OrderSplitOnColumns = "CustomerId, EmployeeId, ShipperId";
        private const string OrderedProductSplitOnColumns = "ProductID, SupplierID, CategoryID";

        private const string QueryingEmployeesByBirthYearSettingKey = "EmployeesByBirthYear";

        [Fact]
        public void QueryEntityWithSingleTypeMapping()
        {
            // Act.
            var objectDb = ObjectDbFactory.CreateInstance(QueryingExpensiveProductsSettingKey);
            var actualResult = objectDb.QueryEntity<MostExpensiveProduct>();

            // Assert.
            var expectedResult = ExpectedData.ExpectedMostExpensiveProducts.FirstOrDefault();

            Assert.Equal(expectedResult, actualResult);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(TestedOrderId)]
        [InlineData(10274)]
        [InlineData(10295)]
        public void QueryEntityWithParameterSetBeingAnAnonymousObject(int orderId)
        {
            // Arrange.
            var parameterSet = new
            {
                OrderId = orderId
            };

            // Act.
            var actualResult = GetOrder(parameterSet);

            // Assert.
            var expectedResult = ExpectedData.ExpectedOrders.FirstOrDefault(order => order.Id == orderId);

            Assert.Equal(expectedResult, actualResult);
        }

        [Fact]
        public void QueryEntityReturnsNullWhenUsingAnonymousObjectToPassInvalidParameters()
        {
            // Arrange.
            var parameterSet = new
            {
                OrderId = -1
            };

            // Act.
            var actualResult = GetOrder(parameterSet);

            // Assert.
            Assert.Null(actualResult);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(TestedOrderId)]
        [InlineData(10274)]
        [InlineData(10295)]
        public void QueryEntityWithParameterSetBeingAHashtable(int orderId)
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [OrderIdParameterName] = orderId
            };

            // Act.
            var actualResult = GetOrder(parameterSet);

            // Assert.
            var expectedResult = ExpectedData.ExpectedOrders.FirstOrDefault(order => order.Id == orderId);

            Assert.Equal(expectedResult, actualResult);
        }

        [Fact]
        public void QueryEntityReturnsNullWhenUsingHashtableToPassInvalidParameters()
        {
            // Arrange.
            const int invalidOrderId = -1;

            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [OrderIdParameterName] = invalidOrderId
            };

            // Act.
            var actualResult = GetOrder(parameterSet);

            // Assert.
            Assert.Null(actualResult);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(TestedOrderId)]
        [InlineData(10274)]
        [InlineData(10295)]
        public void QueryEntityWithParameterSetBeingAStronglyTypedObject(int orderId)
        {
            // Arrange.
            var parameterSet = new OrderByIdQuery
            {
                OrderId = orderId
            };

            // Act.
            var actualResult = GetOrder(parameterSet);

            // Assert.
            var expectedResult = ExpectedData.ExpectedOrders.FirstOrDefault(order => order.Id == orderId);

            Assert.Equal(expectedResult, actualResult);
        }

        [Fact]
        public void QueryEntityReturnsNullWhenUsingStronglyTypedObjectToPassInvalidParameters()
        {
            // Arrange.
            const int invalidOrderId = -1;

            var parameterSet = new OrderByIdQuery
            {
                OrderId = invalidOrderId
            };

            // Act.
            var actualResult = GetOrder(parameterSet);

            // Assert.
            Assert.Null(actualResult);
        }

        private static Order GetOrder(object parameterSet)
            => ObjectDbFactory
                .CreateInstance(QueryingOrderByIdSettingKey)
                .QueryEntity<Order, Customer, Employee, Shipper, Order>(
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
        public void QueryFlatObjects()
        {
            // Act.
            var objectDb = ObjectDbFactory.CreateInstance(QueryingExpensiveProductsSettingKey);
            var actualResult = objectDb.Query<MostExpensiveProduct>();

            // Assert.
            Assert.Equal(ExpectedData.ExpectedMostExpensiveProducts, actualResult);
        }

        [Fact]
        public void QueryWithParameterSetBeingAnAnonymousObject()
        {
            // Arrange.
            var parameterSet = new
            {
                CustomerId = TestedCustomerId
            };

            // Act.
            var actualResult = GetOrdersByCustomerId(parameterSet);

            // Assert.
            Assert.Equal(ExpectedData.ExpectedOrders, actualResult);
        }

        [Fact]
        public void QueryReturnsEmptyListWhenUsingAnonymousObjectToPassInvalidParameters()
        {
            // Arrange.
            var parameterSet = new
            {
                CustomerId = string.Empty
            };

            // Act.
            var actualResult = GetOrdersByCustomerId(parameterSet);

            // Assert.
            Assert.Empty(actualResult);
        }

        [Fact]
        public void QueryWithParameterSetBeingAHashtable()
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [CustomerIdParameterName] = TestedCustomerId
            };

            // Act.
            var actualResult = GetOrdersByCustomerId(parameterSet);

            // Assert.
            Assert.Equal(ExpectedData.ExpectedOrders, actualResult);
        }

        [Fact]
        public void QueryReturnsEmptyListWhenUsingHashtableToPassInvalidParameters()
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [CustomerIdParameterName] = string.Empty
            };

            // Act.
            var actualResult = GetOrdersByCustomerId(parameterSet);

            // Assert.
            Assert.Empty(actualResult);
        }

        [Fact]
        public void QueryWithParameterSetBeingAStronglyTypedObject()
        {
            // Arrange.
            var parameterSet = new OrdersByCustomerIdQuery
            {
                CustomerId = TestedCustomerId
            };

            // Act.
            var actualResult = GetOrdersByCustomerId(parameterSet);

            // Assert.
            Assert.Equal(ExpectedData.ExpectedOrders, actualResult);
        }

        [Fact]
        public void QueryReturnsEmptyListWhenUsingStronglyTypedObjectToPassInvalidParameters()
        {
            // Arrange.
            var parameterSet = new OrdersByCustomerIdQuery
            {
                CustomerId = string.Empty
            };

            // Act.
            var actualResult = GetOrdersByCustomerId(parameterSet);

            // Assert.
            Assert.Empty(actualResult);
        }

        [Fact]
        public void ObserveOutputsWithParameterSetBeingAnAnonymousObject()
        {
            // Arrange.
            var parameterSet = new
            {
                CustomerId = TestedCustomerId,
                NumberOfRows = 0
            };

            // Act.
            GetOrdersByCustomerId(parameterSet);

            // Assert.
            Assert.Equal(ExpectedNumberOfOrders, parameterSet.NumberOfRows);
        }

        [Fact]
        public void ObserveOutputsWithParameterSetBeingAHashtable()
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [CustomerIdParameterName] = TestedCustomerId
            };

            // Act.
            GetOrdersByCustomerId(parameterSet);

            // Assert.
            var actualNumberOfOrders = Convert.ToInt32(parameterSet[NumberOfOrdersParameterName], CultureInfo.InvariantCulture);

            Assert.Equal(ExpectedNumberOfOrders, actualNumberOfOrders);
        }

        [Fact]
        public void ObserveOutputsWithParameterSetBeingAStronglyTypedObject()
        {
            // Arrange.
            var parameterSet = new OrdersByCustomerIdQuery
            {
                CustomerId = TestedCustomerId
            };

            // Act.
            GetOrdersByCustomerId(parameterSet);

            // Assert.
            Assert.Equal(ExpectedNumberOfOrders, parameterSet.Count);
        }

        private static IEnumerable<Order> GetOrdersByCustomerId(object parameterSet)
            => ObjectDbFactory
                .CreateInstance(QueryingOrdersByCustomerIdSettingKey)
                .Query<Order, Customer, Employee, Shipper, Order>(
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
        public void QueryMultipleWithParameterSetBeingAnAnonymousObject()
        {
            // Arrange.
            var parameterSet = new
            {
                OrderId = TestedOrderId
            };

            // Act.
            var actualResult = GetOrderDetails(parameterSet);

            // Assert.
            Assert.Equal(ExpectedData.ExpectedOrderDetails, actualResult);
        }

        [Fact]
        public void QueryMultipleWithParameterSetBeingAHashtable()
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [OrderIdParameterName] = TestedOrderId
            };

            // Act.
            var actualResult = GetOrderDetails(parameterSet);

            // Assert.
            Assert.Equal(ExpectedData.ExpectedOrderDetails, actualResult);
        }

        [Fact]
        public void QueryMultipleWithParameterSetBeingAStronglyTypedObject()
        {
            // Arrange.
            var parameterSet = new OrderByIdQuery
            {
                OrderId = TestedOrderId
            };

            // Act.
            var actualResult = GetOrderDetails(parameterSet);

            // Assert.
            Assert.Equal(ExpectedData.ExpectedOrderDetails, actualResult);
        }

        private static OrderDetails GetOrderDetails(object parameterSet)
        {
            var objectDb = ObjectDbFactory.CreateInstance(QueryingOrderDetailByIdSettingKey);
            var orderDetail = new OrderDetails();

            using var multiResultReader = objectDb.QueryMultiple(parameterSet);

            orderDetail.Order = multiResultReader
                .Read<Order, Customer, Employee, Shipper, Order>(
                    (order, customer, employee, shipper) =>
                    {
                        order.Customer = customer;
                        order.Employee = employee;
                        order.Shipper = shipper;

                        return order;
                    },
                    OrderSplitOnColumns)
                .FirstOrDefault();

            orderDetail.OrderedProducts = multiResultReader
                .Read<OrderedProduct, Product, Supplier, Category, OrderedProduct>(
                    (orderProduct, product, supplier, category) =>
                    {
                        product.Supplier = supplier;
                        product.Category = category;
                        orderProduct.Product = product;

                        return orderProduct;
                    },
                    OrderedProductSplitOnColumns)
                .ToList();

            return orderDetail;
        }

        [Fact]
        public void StoredProcedureReceivesCorrectTimeValuePassedInAnonymousObjectTypedParameterSet()
        {
            // Arrange.
            var testedTime = new TimeSpan(10, 10, 10);
            var parameterSet = new
            {
                BirthYear = default(int),
                InTime = testedTime,
                OutTime = default(TimeSpan)
            };

            // Act.
            GetEmployeesByBirthYear(parameterSet);

            // Assert.
            Assert.Equal(testedTime, parameterSet.OutTime);
        }

        [Fact]
        public void StoredProcedureReceivesCorrectTimeValuePassedInHashtableTypedParameterSet()
        {
            // Arrange.
            var testedTime = new TimeSpan(20, 20, 20);
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                ["BirthYear"] = default(int),
                ["InTime"] = testedTime
            };

            // Act.
            GetEmployeesByBirthYear(parameterSet);

            // Assert.
            Assert.Equal(testedTime, parameterSet["OutTime"]);
        }

        private static void GetEmployeesByBirthYear(object parameterSet)
            => ObjectDbFactory
                .CreateInstance(QueryingEmployeesByBirthYearSettingKey)
                .Query<Employee>(parameterSet);
    }
}