namespace Fanex.Data.IntegrationTests.ObjectDb
{
    using System.Collections.Generic;
    using Fanex.Data.SampleData;
    using Fanex.Data.SampleData.Models;
    using Xunit;

    [Collection(nameof(IntegrationSetupCollection))]
    public partial class DapperWithMultiMappingTests
    {
        private const string SplitOnSingleColumn = "CustomerID";
        private const string SplitOnTwoColumns = "CustomerID, EmployeeID";
        private const string SplitOnThreeColumns = "CustomerID, EmployeeID, ShipperID";
        private const string SplitOnFourColumns = "CustomerID, EmployeeID, ShipperID, UnitPrice";
        private const string SplitOnFiveColumns = "CustomerID, EmployeeID, ShipperID, UnitPrice, ProductID";
        private const string SplitOnSixColumns = "CustomerID, EmployeeID, ShipperID, UnitPrice, ProductID, SupplierID";
        private const string SplitOnSevenColumns = "CustomerID, EmployeeID, ShipperID, UnitPrice, ProductID, SupplierID, CategoryID";

        private readonly object _parameterSet;
        private readonly IEnumerable<QuickOrder> _expectedResult;
        private readonly QuickOrder _firstExpectedResult;
        private readonly IObjectDb _objectDb;

        public DapperWithMultiMappingTests()
        {
            const string multiMappingSettingKey = "QuickOrderByID";
            const int testedOrderId = 10248;

            _parameterSet = new
            {
                OrderId = testedOrderId
            };
            _firstExpectedResult = ExpectedData.GenerateSampleOfQuickOrder();
            _expectedResult = new List<QuickOrder> { _firstExpectedResult };

            _objectDb = ObjectDbFactory.CreateInstance(multiMappingSettingKey);
        }

        [Fact]
        public void QueryWithMultiMapping2InputTypes()
        {
            // Act.
            var actualResult = _objectDb.Query<QuickOrder, Customer, QuickOrder>(
                (quickOrder, customer) =>
                {
                    quickOrder.Customer = customer;

                    return quickOrder;
                },
                SplitOnSingleColumn,
                _parameterSet);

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
            var actualResult = _objectDb.Query<QuickOrder, Customer, Employee, QuickOrder>(
                (quickOrder, customer, employee) =>
                {
                    quickOrder.Customer = customer;
                    quickOrder.Employee = employee;

                    return quickOrder;
                },
                SplitOnTwoColumns,
                _parameterSet);

            // Assert.
            _firstExpectedResult.OrderedProduct = null;
            _firstExpectedResult.Shipper = null;

            Assert.Equal(_expectedResult, actualResult);
        }

        [Fact]
        public void QueryWithMultiMapping4InputTypes()
        {
            // Act.
            var actualResult = _objectDb.Query<QuickOrder, Customer, Employee, Shipper, QuickOrder>(
                (quickOrder, customer, employee, shipper) =>
                {
                    quickOrder.Customer = customer;
                    quickOrder.Employee = employee;
                    quickOrder.Shipper = shipper;

                    return quickOrder;
                },
                SplitOnThreeColumns,
                _parameterSet);

            // Assert.
            _firstExpectedResult.OrderedProduct = null;

            Assert.Equal(_expectedResult, actualResult);
        }

        [Fact]
        public void QueryWithMultiMapping5InputTypes()
        {
            // Act.
            var actualResult = _objectDb.Query<QuickOrder, Customer, Employee, Shipper, OrderedProduct, QuickOrder>(
                (quickOrder, customer, employee, shipper, orderedProduct) =>
                {
                    quickOrder.OrderedProduct = orderedProduct;
                    quickOrder.Customer = customer;
                    quickOrder.Employee = employee;
                    quickOrder.Shipper = shipper;

                    return quickOrder;
                },
                SplitOnFourColumns,
                _parameterSet);

            // Assert.
            _firstExpectedResult.OrderedProduct.Product = null;

            Assert.Equal(_expectedResult, actualResult);
        }

        [Fact]
        public void QueryWithMultiMapping6InputTypes()
        {
            // Act.
            var actualResult = _objectDb.Query<QuickOrder, Customer, Employee, Shipper, OrderedProduct, Product, QuickOrder>(
                (quickOrder, customer, employee, shipper, orderedProduct, product) =>
                {
                    quickOrder.OrderedProduct = orderedProduct;
                    quickOrder.Customer = customer;
                    quickOrder.Employee = employee;
                    quickOrder.Shipper = shipper;
                    orderedProduct.Product = product;

                    return quickOrder;
                },
                SplitOnFiveColumns,
                _parameterSet);

            // Assert.
            _firstExpectedResult.OrderedProduct.Product.Category = null;
            _firstExpectedResult.OrderedProduct.Product.Supplier = null;

            Assert.Equal(_expectedResult, actualResult);
        }

        [Fact]
        public void QueryWithMultiMapping7InputTypes()
        {
            // Act.
            var actualResult = _objectDb.Query<QuickOrder, Customer, Employee, Shipper, OrderedProduct, Product, Supplier, QuickOrder>(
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
                SplitOnSixColumns,
                _parameterSet);

            // Assert.
            _firstExpectedResult.OrderedProduct.Product.Category = null;

            Assert.Equal(_expectedResult, actualResult);
        }

        [Fact]
        public void QueryWithMultiMappingNumberOfInputTypes()
        {
            // Arrange.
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
            var actualResult = _objectDb.Query(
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
                SplitOnSevenColumns,
                _parameterSet);

            // Assert.
            Assert.Equal(_expectedResult, actualResult);
        }

        [Fact]
        public void QueryEntityWithMultiMapping2InputTypes()
        {
            // Act.
            var actualResult = _objectDb.QueryEntity<QuickOrder, Customer, QuickOrder>(
                (quickOrder, customer) =>
                {
                    quickOrder.Customer = customer;

                    return quickOrder;
                },
                SplitOnSingleColumn,
                _parameterSet);

            // Assert.
            _firstExpectedResult.Employee = null;
            _firstExpectedResult.OrderedProduct = null;
            _firstExpectedResult.Shipper = null;

            Assert.Equal(_firstExpectedResult, actualResult);
        }

        [Fact]
        public void QueryEntityWithMultiMapping3InputTypes()
        {
            // Act.
            var actualResult = _objectDb.QueryEntity<QuickOrder, Customer, Employee, QuickOrder>(
                (quickOrder, customer, employee) =>
                {
                    quickOrder.Customer = customer;
                    quickOrder.Employee = employee;

                    return quickOrder;
                },
                SplitOnTwoColumns,
                _parameterSet);

            // Assert.
            _firstExpectedResult.OrderedProduct = null;
            _firstExpectedResult.Shipper = null;

            Assert.Equal(_firstExpectedResult, actualResult);
        }

        [Fact]
        public void QueryEntityWithMultiMapping4InputTypes()
        {
            // Act.
            var actualResult = _objectDb.QueryEntity<QuickOrder, Customer, Employee, Shipper, QuickOrder>(
                (quickOrder, customer, employee, shipper) =>
                {
                    quickOrder.Customer = customer;
                    quickOrder.Employee = employee;
                    quickOrder.Shipper = shipper;

                    return quickOrder;
                },
                SplitOnThreeColumns,
                _parameterSet);

            // Assert.
            _firstExpectedResult.OrderedProduct = null;

            Assert.Equal(_firstExpectedResult, actualResult);
        }

        [Fact]
        public void QueryEntityWithMultiMapping5InputTypes()
        {
            // Act.
            var actualResult = _objectDb.QueryEntity<QuickOrder, Customer, Employee, Shipper, OrderedProduct, QuickOrder>(
                (quickOrder, customer, employee, shipper, orderedProduct) =>
                {
                    quickOrder.OrderedProduct = orderedProduct;
                    quickOrder.Customer = customer;
                    quickOrder.Employee = employee;
                    quickOrder.Shipper = shipper;

                    return quickOrder;
                },
                SplitOnFourColumns,
                _parameterSet);

            // Assert.
            _firstExpectedResult.OrderedProduct.Product = null;

            Assert.Equal(_firstExpectedResult, actualResult);
        }

        [Fact]
        public void QueryEntityWithMultiMapping6InputTypes()
        {
            // Act.
            var actualResult = _objectDb.QueryEntity<QuickOrder, Customer, Employee, Shipper, OrderedProduct, Product, QuickOrder>(
                (quickOrder, customer, employee, shipper, orderedProduct, product) =>
                {
                    quickOrder.OrderedProduct = orderedProduct;
                    quickOrder.Customer = customer;
                    quickOrder.Employee = employee;
                    quickOrder.Shipper = shipper;
                    orderedProduct.Product = product;

                    return quickOrder;
                },
                SplitOnFiveColumns,
                _parameterSet);

            // Assert.
            _firstExpectedResult.OrderedProduct.Product.Category = null;
            _firstExpectedResult.OrderedProduct.Product.Supplier = null;

            Assert.Equal(_firstExpectedResult, actualResult);
        }

        [Fact]
        public void QueryEntityWithMultiMapping7InputTypes()
        {
            // Act.
            var actualResult = _objectDb.QueryEntity<QuickOrder, Customer, Employee, Shipper, OrderedProduct, Product, Supplier, QuickOrder>(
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
                SplitOnSixColumns,
                _parameterSet);

            // Assert.
            _firstExpectedResult.OrderedProduct.Product.Category = null;

            Assert.Equal(_firstExpectedResult, actualResult);
        }
    }
}