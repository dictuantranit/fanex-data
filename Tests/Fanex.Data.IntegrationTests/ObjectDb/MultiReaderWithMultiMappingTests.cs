namespace Fanex.Data.IntegrationTests.ObjectDb
{
    using System;
    using System.Collections.Generic;
    using Fanex.Data.SampleData;
    using Fanex.Data.SampleData.Models;
    using Xunit;

    [Collection(nameof(IntegrationSetupCollection))]
    public sealed class MultiReaderWithMultiMappingTests : IDisposable
    {
        private readonly IEnumerable<QuickOrder> _expectedResult;
        private readonly QuickOrder _firstExpectedResult;

        private IMultiResultReader _multiReader;

        public MultiReaderWithMultiMappingTests()
        {
            const string settingKey = "QuickOrderByID";
            const int testedOrderId = 10248;

            var objectDb = ObjectDbFactory.CreateInstance(settingKey);

            _firstExpectedResult = ExpectedData.GenerateSampleOfQuickOrder();
            _expectedResult = new List<QuickOrder> { _firstExpectedResult };
            _multiReader = objectDb.QueryMultiple(new { OrderId = testedOrderId });
        }

        [Fact]
        public void QueryWithMultiMapping2InputTypes()
        {
            // Act.
            const string splitOnSingleColumn = "CustomerID";

            var actualResult = _multiReader.Read<QuickOrder, Customer, QuickOrder>(
                (quickOrder, customer) =>
                {
                    quickOrder.Customer = customer;

                    return quickOrder;
                },
                splitOnSingleColumn);

            // Assert.
            _firstExpectedResult.Employee = null;
            _firstExpectedResult.OrderedProduct = null;
            _firstExpectedResult.Shipper = null;

            Assert.Equal(_expectedResult, actualResult);
        }

        [Fact]
        public void QueryWithMultiMapping3InputTypes()
        {
            // Act.
            const string splitOnTwoColumns = "CustomerID, EmployeeID";

            var actualResult = _multiReader.Read<QuickOrder, Customer, Employee, QuickOrder>(
                (quickOrder, customer, employee) =>
                {
                    quickOrder.Customer = customer;
                    quickOrder.Employee = employee;

                    return quickOrder;
                },
                splitOnTwoColumns);

            // Assert.
            _firstExpectedResult.OrderedProduct = null;
            _firstExpectedResult.Shipper = null;

            Assert.Equal(_expectedResult, actualResult);
        }

        [Fact]
        public void QueryWithMultiMapping4InputTypes()
        {
            // Act.
            const string splitOnThreeColumns = "CustomerID, EmployeeID, ShipperID";

            var actualResult = _multiReader.Read<QuickOrder, Customer, Employee, Shipper, QuickOrder>(
                (quickOrder, customer, employee, shipper) =>
                {
                    quickOrder.Customer = customer;
                    quickOrder.Employee = employee;
                    quickOrder.Shipper = shipper;

                    return quickOrder;
                },
                splitOnThreeColumns);

            // Assert.
            _firstExpectedResult.OrderedProduct = null;

            Assert.Equal(_expectedResult, actualResult);
        }

        [Fact]
        public void QueryWithMultiMapping5InputTypes()
        {
            // Act.
            const string splitOnFourColumns = "CustomerID, EmployeeID, ShipperID, UnitPrice";

            var actualResult = _multiReader.Read<QuickOrder, Customer, Employee, Shipper, OrderedProduct, QuickOrder>(
                (quickOrder, customer, employee, shipper, orderedProduct) =>
                {
                    quickOrder.OrderedProduct = orderedProduct;
                    quickOrder.Customer = customer;
                    quickOrder.Employee = employee;
                    quickOrder.Shipper = shipper;

                    return quickOrder;
                },
                splitOnFourColumns);

            // Assert.
            _firstExpectedResult.OrderedProduct.Product = null;

            Assert.Equal(_expectedResult, actualResult);
        }

        [Fact]
        public void QueryWithMultiMapping6InputTypes()
        {
            // Act.
            const string splitOnFiveColumns = "CustomerID, EmployeeID, ShipperID, UnitPrice, ProductID";

            var actualResult = _multiReader.Read<QuickOrder, Customer, Employee, Shipper, OrderedProduct, Product, QuickOrder>(
                (quickOrder, customer, employee, shipper, orderedProduct, product) =>
                {
                    quickOrder.OrderedProduct = orderedProduct;
                    quickOrder.Customer = customer;
                    quickOrder.Employee = employee;
                    quickOrder.Shipper = shipper;
                    orderedProduct.Product = product;

                    return quickOrder;
                },
                splitOnFiveColumns);

            // Assert.
            _firstExpectedResult.OrderedProduct.Product.Category = null;
            _firstExpectedResult.OrderedProduct.Product.Supplier = null;

            Assert.Equal(_expectedResult, actualResult);
        }

        [Fact]
        public void QueryWithMultiMapping7InputTypes()
        {
            // Act.
            const string splitOnSixColumns = "CustomerID, EmployeeID, ShipperID, UnitPrice, ProductID, SupplierID";

            var actualResult = _multiReader.Read<QuickOrder, Customer, Employee, Shipper, OrderedProduct, Product, Supplier, QuickOrder>(
                (quickOrder, customer, employee, shipper, orderedProduct, product, supplier) =>
                {
                    quickOrder.OrderedProduct = orderedProduct;
                    quickOrder.Customer = customer;
                    quickOrder.Employee = employee;
                    quickOrder.Shipper = shipper;
                    orderedProduct.Product = product;
                    orderedProduct.Product.Supplier = supplier;

                    return quickOrder;
                },
                splitOnSixColumns);

            // Assert.
            _firstExpectedResult.OrderedProduct.Product.Category = null;

            Assert.Equal(_expectedResult, actualResult);
        }

        [Fact]
        public void ReadWithMultiMappingNumberOfInputTypes()
        {
            // Arrange.
            const string splitOnSevenColumns = "CustomerID, EmployeeID, ShipperID, UnitPrice, ProductID, SupplierID, CategoryID";

            var mappingTypes = new[]
            {
                typeof(QuickOrder),
                typeof(Customer),
                typeof(Employee),
                typeof(Shipper),
                typeof(OrderedProduct),
                typeof(Product),
                typeof(Supplier),
                typeof(Category)
            };

            // Act.
            var actualResult = _multiReader.Read(
                mappingTypes,
                args =>
                {
                    var quickOrder = args[0] as QuickOrder;

                    quickOrder.Customer = args[1] as Customer;
                    quickOrder.Employee = args[2] as Employee;
                    quickOrder.Shipper = args[3] as Shipper;
                    quickOrder.OrderedProduct = args[4] as OrderedProduct;
                    quickOrder.OrderedProduct.Product = args[5] as Product;
                    quickOrder.OrderedProduct.Product.Supplier = args[6] as Supplier;
                    quickOrder.OrderedProduct.Product.Category = args[7] as Category;

                    return quickOrder;
                },
                splitOnSevenColumns);

            // Assert.
            Assert.Equal(_expectedResult, actualResult);
        }

        public void Dispose()
        {
            _multiReader.Dispose();
            _multiReader = null;
        }
    }
}