namespace Fanex.Data.IntegrationTests.ObjectDb
{
    using System.Collections.Generic;
    using System.Linq;
    using Fanex.Data.SampleData;
    using Fanex.Data.SampleData.Models;
    using Xunit;

    [Collection(nameof(IntegrationSetupCollection))]
    public class DapperWithUnbufferedTests
    {
        [Fact]
        public void QueryUnbuffered()
        {
            // Arrange.
            const string testedCustomerId = "vinet";

            var parameterSet = new
            {
                CustomerId = testedCustomerId
            };

            // Act.
            var actualResult = GetOrdersUnbuffered(parameterSet);

            // Assert.
            var expectedResult = ExpectedData.ExpectedOrders;

            Assert.Equal(expectedResult, actualResult);
        }

        [Fact]
        public void QueryWithInvalidParameterSetUnbufferedReturnsEmptyList()
        {
            // Arrange.
            var parameterSet = new
            {
                CustomerId = string.Empty
            };

            // Act.
            var actualResult = GetOrdersUnbuffered(parameterSet);

            // Assert.
            Assert.Empty(actualResult);
        }

        [Fact]
        public void ObserveOutputsWhenQueryUnbuffered()
        {
            // Arrange.
            const string testedCustomerId = "VINET";

            var parameterSet = new
            {
                CustomerId = testedCustomerId,
                NumberOfRows = 0
            };

            // Act.
            var actualResult = GetOrdersUnbuffered(parameterSet).ToList();

            // Assert.
            const int expectedOutput = 5;

            Assert.NotEmpty(actualResult);
            Assert.Equal(expectedOutput, parameterSet.NumberOfRows);
        }

        private static IEnumerable<Order> GetOrdersUnbuffered(object parameterSet)
        {
            const string settingKey = "OrdersByCustomerId";
            const string orderSplitOnColumns = "CustomerId,EmployeeId,ShipperId";

            return ObjectDbFactory
                .CreateInstance(settingKey)
                .UseStream()
                .Query<Order, Customer, Employee, Shipper, Order>(
                    (order, customer, employee, shipper) =>
                    {
                        order.Customer = customer;
                        order.Employee = employee;
                        order.Shipper = shipper;

                        return order;
                    },
                    orderSplitOnColumns,
                    parameterSet);
        }

        [Fact]
        public void QueryMultipleUnbuffered()
        {
            // Arrange.
            const int testedOrderId = 10248;

            var parameterSet = new
            {
                OrderId = testedOrderId
            };

            // Act.
            var actualResult = GetOrderDetailsUnbuffered(parameterSet);

            // Assert.
            var expectedResult = ExpectedData.ExpectedOrderDetails;

            Assert.Equal(expectedResult, actualResult);
        }

        private static OrderDetails GetOrderDetailsUnbuffered(object parameterSet)
        {
            const string settingKey = "OrderDetailsByOrderId";
            const string orderSplitOnColumns = "CustomerID, EmployeeID, ShipperID";
            const string orderedProductSplitOnColumns = "ProductID, SupplierID, CategoryID";

            var objectDb = ObjectDbFactory.CreateInstance(settingKey).UseStream();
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
                    orderSplitOnColumns)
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
                    orderedProductSplitOnColumns)
                .ToList();

            return orderDetail;
        }
    }
}