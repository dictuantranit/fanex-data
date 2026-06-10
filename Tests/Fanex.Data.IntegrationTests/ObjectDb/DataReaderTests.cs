namespace Fanex.Data.IntegrationTests.ObjectDb
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Data;
    using System.Globalization;
    using System.Linq;
    using Fanex.Data.IntegrationTests.ParameterSets;
    using Fanex.Data.SampleData;
    using Fanex.Data.SampleData.Models;
    using Xunit;

    [Collection(nameof(IntegrationSetupCollection))]
    public partial class DataReaderTests
    {
        private const string GettingOrderByIdSettingKey = "OrderByID";
        private const string OrderIdParameterName = "OrderId";
        private const int TestedOrderId = 10248;

        private const string QueryingOrdersByCustomerIdSettingKey = "OrdersByCustomerId";
        private const string CustomerIdParameterName = "CustomerId";
        private const string TestedCustomerId = "VINET";
        private const string NumberOfOrdersParameterName = "NumberOfRows";
        private const int ExpectedNumberOfOrders = 5;

        private const string GettingOrderDetailsSettingKey = "OrderDetailsByOrderId";

        private readonly IEnumerable<Order> _expectedOrders;
        private readonly Order _expectedFirstOrder;
        private readonly OrderDetails _expectedOrderDetails;

        public DataReaderTests()
        {
            _expectedOrders = ExpectedData.ExpectedOrders;
            _expectedFirstOrder = _expectedOrders.FirstOrDefault(order => order.Id == TestedOrderId);
            _expectedOrderDetails = ExpectedData.ExpectedOrderDetails;
        }

        [Fact]
        public void ReadOneRowWithParameterSetBeingAnAnonymousObject()
        {
            // Arrange.
            var parameterSet = new
            {
                OrderId = TestedOrderId
            };

            // Act.
            var actualResult = GetOrder(parameterSet);

            // Assert.
            Assert.Equal(_expectedFirstOrder, actualResult);
        }

        [Fact]
        public void ReadOneRowWithParameterSetBeingAHashtable()
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [OrderIdParameterName] = TestedOrderId
            };

            // Act.
            var actualResult = GetOrder(parameterSet);

            // Assert.
            Assert.Equal(_expectedFirstOrder, actualResult);
        }

        [Fact]
        public void ReadOneRowWithParameterSetBeingAStronglyTypedObject()
        {
            // Arrange.
            var parameterSet = new OrderByIdQuery
            {
                OrderId = TestedOrderId
            };

            // Act.
            var actualResult = GetOrder(parameterSet);

            // Assert.
            Assert.Equal(_expectedFirstOrder, actualResult);
        }

        private static Order GetOrder(object parameterSet)
        {
            var objectDb = ObjectDbFactory.CreateInstance(GettingOrderByIdSettingKey);
            using var reader = objectDb.ExecuteReader(parameterSet);

            reader.Read();

            return ReadOrder(reader);
        }

        [Fact]
        public void ReadMultipleRowsWithParameterSetBeingAnAnonymousObject()
        {
            // Arrange.
            var parameterSet = new
            {
                CustomerId = TestedCustomerId
            };

            // Act.
            var actualResult = GetOrdersByCustomerId(parameterSet);

            // Assert.
            Assert.Equal(_expectedOrders, actualResult);
        }

        [Fact]
        public void ReadMultipleRowsWithParameterSetBeingAHashtable()
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [CustomerIdParameterName] = TestedCustomerId
            };

            // Act.
            var actualResult = GetOrdersByCustomerId(parameterSet);

            // Assert.
            Assert.Equal(_expectedOrders, actualResult);
        }

        [Fact]
        public void ReadMultipleRowsWithParameterSetBeingAStronglyTypedObject()
        {
            // Arrange.
            var parameterSet = new OrdersByCustomerIdQuery
            {
                CustomerId = TestedCustomerId
            };

            // Act.
            var actualResult = GetOrdersByCustomerId(parameterSet);

            // Assert.
            Assert.Equal(_expectedOrders, actualResult);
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
        {
            var objectDb = ObjectDbFactory.CreateInstance(QueryingOrdersByCustomerIdSettingKey);
            var orders = new List<Order>();

            using var reader = objectDb.ExecuteReader(parameterSet);

            while (reader.Read())
            {
                var order = ReadOrder(reader);

                orders.Add(order);
            }

            return orders;
        }

        [Fact]
        public void ReadMultipleRowsWithParametersBeingAddedManually()
        {
            // Act.
            var actualResult = GetAndCountOrdersByCustomerId(TestedCustomerId, out _);

            // Assert.
            Assert.Equal(_expectedOrders, actualResult);
        }

        [Fact]
        public void ObserveOutputsWithParametersBeingAddedManually()
        {
            // Act.
            GetAndCountOrdersByCustomerId(TestedCustomerId, out var count);

            // Assert.
            Assert.Equal(ExpectedNumberOfOrders, count);
        }

        private static IEnumerable<Order> GetAndCountOrdersByCustomerId(string customerId, out int count)
        {
            var objectDb = ObjectDbFactory.CreateInstance(QueryingOrdersByCustomerIdSettingKey);
            var orders = new List<Order>();

            objectDb.SetParameterValue(CustomerIdParameterName, customerId);

            using (var reader = objectDb.ExecuteReader())
            {
                while (reader.Read())
                {
                    var order = ReadOrder(reader);

                    orders.Add(order);
                }
            }

            count = Convert.ToInt32(objectDb.GetParameterValue(NumberOfOrdersParameterName), CultureInfo.InvariantCulture);

            return orders;
        }

        [Fact]
        public void ReadMultipleRowsWithParametersBeingAddedFromManySources()
        {
            // Act.
            var actualResult = GetAndCountOrdersByCustomerIdWithParametersAddedFromManySources(TestedCustomerId, out _);

            // Assert.
            Assert.Equal(_expectedOrders, actualResult);
        }

        [Fact]
        public void ObserveOutputsWithParametersBeingAddedFromManySources()
        {
            // Act.
            GetAndCountOrdersByCustomerIdWithParametersAddedFromManySources(TestedCustomerId, out var count);

            // Assert.
            Assert.Equal(ExpectedNumberOfOrders, count);
        }

        private static IEnumerable<Order> GetAndCountOrdersByCustomerIdWithParametersAddedFromManySources(string customerId, out int count)
        {
            var objectDb = ObjectDbFactory.CreateInstance(QueryingOrdersByCustomerIdSettingKey);
            var orders = new List<Order>();

            using (var reader = objectDb.ExecuteReader(new { CustomerId = customerId }))
            {
                while (reader.Read())
                {
                    var order = ReadOrder(reader);

                    orders.Add(order);
                }
            }

            count = Convert.ToInt32(objectDb.GetParameterValue(NumberOfOrdersParameterName), CultureInfo.InvariantCulture);

            return orders;
        }

        [Fact]
        public void ReadMultipleTablesWithParameterSetBeingAnAnonymousObject()
        {
            // Arrange.
            var parameterSet = new
            {
                OrderId = TestedOrderId
            };

            // Act.
            var actualResult = GetOrderDetails(parameterSet);

            // Assert.
            Assert.Equal(_expectedOrderDetails, actualResult);
        }

        [Fact]
        public void ReadMultipleTablesWithParameterSetBeingAHashtable()
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [OrderIdParameterName] = TestedOrderId
            };

            // Act.
            var actualResult = GetOrderDetails(parameterSet);

            // Assert.
            Assert.Equal(_expectedOrderDetails, actualResult);
        }

        [Fact]
        public void ReadMultipleTablesWithParameterSetBeingAStronglyTypedObject()
        {
            // Arrange.
            var parameterSet = new OrderByIdQuery
            {
                OrderId = TestedOrderId
            };

            // Act.
            var actualResult = GetOrderDetails(parameterSet);

            // Assert.
            Assert.Equal(_expectedOrderDetails, actualResult);
        }

        private static OrderDetails GetOrderDetails(object parameterSet)
        {
            var objectDb = ObjectDbFactory.CreateInstance(GettingOrderDetailsSettingKey);
            var orderDetail = new OrderDetails();

            using var reader = objectDb.ExecuteReader(parameterSet);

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

        private static Order ReadOrder(IDataReader reader)
            => new Order
            {
                Id = ReadInt(reader, "OrderId"),
                OrderDate = ReadDateTime(reader, "OrderDate"),
                RequiredDate = ReadDateTime(reader, "RequiredDate"),
                ShippedDate = ReadDateTime(reader, "ShippedDate"),
                Freight = ReadDecimal(reader, "Freight"),
                ShipName = ReadString(reader, "ShipName"),
                ShipAddress = ReadString(reader, "ShipAddress"),
                ShipCity = ReadString(reader, "ShipCity"),
                ShipRegion = ReadString(reader, "ShipRegion"),
                ShipPostalCode = ReadString(reader, "ShipPostalCode"),
                ShipCountry = ReadString(reader, "ShipCountry"),
                Customer = ReadCustomerData(reader),
                Employee = ReadEmployee(reader),
                Shipper = ReadShipper(reader)
            };

        private static Customer ReadCustomerData(IDataReader reader)
            => new Customer
            {
                Id = ReadString(reader, "CustomerID"),
                CompanyName = ReadString(reader, "CompanyName"),
                ContactName = ReadString(reader, "ContactName"),
                ContactTitle = ReadString(reader, "ContactTitle"),
                Address = ReadString(reader, "CustomerAddress"),
                City = ReadString(reader, "CustomerCity"),
                Region = ReadString(reader, "CustomerRegion"),
                PostalCode = ReadString(reader, "CustomerPostalCode"),
                Country = ReadString(reader, "CustomerCountry"),
                Phone = ReadString(reader, "CustomerPhone"),
                Fax = ReadString(reader, "CustomerFax")
            };

        private static Employee ReadEmployee(IDataReader reader)
            => new Employee
            {
                Id = ReadInt(reader, "EmployeeId"),
                LastName = ReadString(reader, "LastName"),
                FirstName = ReadString(reader, "FirstName"),
                Title = ReadString(reader, "Title"),
                TitleOfCourtesy = ReadString(reader, "TitleOfCourtesy"),
                BirthDate = ReadDateTime(reader, "BirthDate"),
                HireDate = ReadDateTime(reader, "HireDate"),
                Address = ReadString(reader, "EmployeeAddress"),
                City = ReadString(reader, "EmployeeCity"),
                Region = ReadString(reader, "EmployeeRegion"),
                PostalCode = ReadString(reader, "EmployeePostalCode"),
                Country = ReadString(reader, "EmployeeCountry"),
                HomePhone = ReadString(reader, "EmployeePhone"),
                Extension = ReadString(reader, "Extension"),
                Notes = ReadString(reader, "Notes"),
                PhotoPath = ReadString(reader, "PhotoPath")
            };

        private static Shipper ReadShipper(IDataReader reader)
            => new Shipper
            {
                Id = ReadInt(reader, "ShipperID"),
                CompanyName = ReadString(reader, "ShipperCompany"),
                Phone = ReadString(reader, "ShipperPhone")
            };

        private static OrderedProduct ReadOrderedProduct(IDataReader reader)
            => new OrderedProduct
            {
                UnitPrice = ReadDecimal(reader, "UnitPrice"),
                Quantity = ReadByte(reader, "Quantity"),
                Discount = ReadDecimal(reader, "Discount"),
                Product = ReadProduct(reader)
            };

        private static Product ReadProduct(IDataReader reader)
            => new Product
            {
                Id = ReadInt(reader, "ProductID"),
                ProductName = ReadString(reader, "ProductName"),
                QuantityPerUnit = ReadString(reader, "QuantityPerUnit"),
                UnitPrice = ReadDecimal(reader, "OriginalUnitPrice"),
                UnitsInStock = ReadByte(reader, "UnitsInStock"),
                UnitsOnOrder = ReadByte(reader, "UnitsOnOrder"),
                ReorderLevel = ReadByte(reader, "ReorderLevel"),
                Discontinued = ReadBoolean(reader, "Discontinued"),
                Supplier = ReadSupplier(reader),
                Category = ReadCategory(reader)
            };

        private static Supplier ReadSupplier(IDataReader reader)
            => new Supplier
            {
                Id = ReadInt(reader, "SupplierID"),
                CompanyName = ReadString(reader, "CompanyName"),
                ContactName = ReadString(reader, "ContactName"),
                ContactTitle = ReadString(reader, "ContactTitle"),
                Address = ReadString(reader, "Address"),
                City = ReadString(reader, "City"),
                Region = ReadString(reader, "Region"),
                PostalCode = ReadString(reader, "PostalCode"),
                Country = ReadString(reader, "Country"),
                Phone = ReadString(reader, "Phone"),
                Fax = ReadString(reader, "Fax")
            };

        private static Category ReadCategory(IDataReader reader)
            => new Category
            {
                Id = ReadInt(reader, "CategoryID"),
                CategoryName = ReadString(reader, "CategoryName"),
                Description = ReadString(reader, "Description")
            };

        private static string ReadString(IDataReader reader, string columnName)
            => reader[columnName].ToString();

        private static int ReadInt(IDataReader reader, string columnName)
            => Convert.ToInt32(reader[columnName], CultureInfo.InvariantCulture);

        private static byte ReadByte(IDataReader reader, string columnName)
            => Convert.ToByte(reader[columnName], CultureInfo.InvariantCulture);

        private static decimal ReadDecimal(IDataReader reader, string columnName)
            => Convert.ToDecimal(reader[columnName], CultureInfo.InvariantCulture);

        private static bool ReadBoolean(IDataReader reader, string columnName)
            => Convert.ToBoolean(reader[columnName], CultureInfo.InvariantCulture);

        private static DateTime ReadDateTime(IDataReader reader, string columnName)
            => Convert.ToDateTime(reader[columnName], CultureInfo.InvariantCulture);
    }
}