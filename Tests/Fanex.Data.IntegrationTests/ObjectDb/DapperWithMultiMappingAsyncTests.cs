namespace Fanex.Data.IntegrationTests.ObjectDb
{
    using System.Threading.Tasks;
    using Fanex.Data.SampleData.Models;
    using Xunit;

    public partial class DapperWithMultiMappingTests
    {
        [Fact]
        public async Task QueryAsyncWithMultiMapping2InputTypes()
        {
            // Act.
            var actualResult = await _objectDb
                .QueryAsync<QuickOrder, Customer, QuickOrder>(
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
        public async Task QueryAsyncWithMultiMapping3InputTypes()
        {
            // Act.
            var actualResult = await _objectDb
                .QueryAsync<QuickOrder, Customer, Employee, QuickOrder>(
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
        public async Task QueryAsyncWithMultiMapping4InputTypes()
        {
            // Act.
            var actualResult = await _objectDb
                .QueryAsync<QuickOrder, Customer, Employee, Shipper, QuickOrder>(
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
        public async Task QueryAsyncWithMultiMapping5InputTypes()
        {
            // Act.
            var actualResult = await _objectDb
                .QueryAsync<QuickOrder, Customer, Employee, Shipper, OrderedProduct, QuickOrder>(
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
        public async Task QueryAsyncWithMultiMapping6InputTypes()
        {
            // Act.
            var actualResult = await _objectDb
                .QueryAsync<QuickOrder, Customer, Employee, Shipper, OrderedProduct, Product, QuickOrder>(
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
        public async Task QueryAsyncWithMultiMapping7InputTypes()
        {
            // Act.
            var actualResult = await _objectDb
                .QueryAsync<QuickOrder, Customer, Employee, Shipper, OrderedProduct, Product, Supplier, QuickOrder>(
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
        public async Task QueryAsyncWithMultiMappingNumberOfInputTypes()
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
            var actualResult = await _objectDb
                .QueryAsync(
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
        public async Task QueryEntityAsyncWithMultiMapping2InputTypes()
        {
            // Act.
            var actualResult = await _objectDb
                .QueryEntityAsync<QuickOrder, Customer, QuickOrder>(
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
        public async Task QueryEntityAsyncWithMultiMapping3InputTypes()
        {
            // Act.
            var actualResult = await _objectDb
                .QueryEntityAsync<QuickOrder, Customer, Employee, QuickOrder>(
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
        public async Task QueryEntityAsyncWithMultiMapping4InputTypes()
        {
            // Act.
            var actualResult = await _objectDb
                .QueryEntityAsync<QuickOrder, Customer, Employee, Shipper, QuickOrder>(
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
        public async Task QueryEntityAsyncWithMultiMapping5InputTypes()
        {
            // Act.
            var actualResult = await _objectDb
                .QueryEntityAsync<QuickOrder, Customer, Employee, Shipper, OrderedProduct, QuickOrder>(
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
        public async Task QueryEntityAsyncWithMultiMapping6InputTypes()
        {
            // Act.
            var actualResult = await _objectDb
                .QueryEntityAsync<QuickOrder, Customer, Employee, Shipper, OrderedProduct, Product, QuickOrder>(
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
        public async Task QueryEntityAsyncWithMultiMapping7InputTypes()
        {
            // Act.
            var actualResult = await _objectDb
                .QueryEntityAsync<QuickOrder, Customer, Employee, Shipper, OrderedProduct, Product, Supplier, QuickOrder>(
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