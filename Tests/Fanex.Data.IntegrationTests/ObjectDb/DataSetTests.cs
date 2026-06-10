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
    public partial class DataSetTests
    {
        private const string QueryingOrdersByCustomerIdSettingKey = "OrdersByCustomerId";
        private const string InputParameterName = "CustomerId";
        private const string OutputParameterName = "NumberOfRows";
        private const string TestedCustomerId = "VINET";
        private const int ExpectedNumberOfOrders = 5;

        private const string GettingOrderDetailsSettingKey = "OrderDetailsByOrderId";
        private const int TestedOrderId = 10248;

        [Fact]
        public void ReadDataSetWithParameterSetBeingAnAnonymousObject()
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
        public void ReadDataSetWithParameterSetBeingAHashtable()
        {
            // Arrange.
            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [InputParameterName] = TestedCustomerId
            };

            // Act.
            var actualResult = GetOrdersByCustomerId(parameterSet);

            // Assert.
            Assert.Equal(ExpectedData.ExpectedOrders, actualResult);
        }

        [Fact]
        public void ReadDataSetWithParameterSetBeingAStronglyTypedObject()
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
                [InputParameterName] = TestedCustomerId
            };

            // Act.
            GetOrdersByCustomerId(parameterSet);

            // Assert.
            var actualNumberOfOrders = Convert.ToInt32(parameterSet[OutputParameterName], CultureInfo.InvariantCulture);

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

            using var dataSet = objectDb.ExecuteDataSet(parameterSet);

            var dataTable = dataSet.Tables[0];

            return (from DataRow dataRow in dataTable.Rows select ReadOrder(dataRow)).ToList();
        }

        [Fact]
        public void ReadSingleDataSetWithParametersBeingAddedManually()
        {
            // Act.
            var actualResult = GetOrdersByCustomerId(TestedCustomerId, out _);

            // Assert.
            Assert.Equal(ExpectedData.ExpectedOrders, actualResult);
        }

        [Fact]
        public void ObserveOutputsWhenAddingParametersManually()
        {
            // Act.
            GetOrdersByCustomerId(TestedCustomerId, out var count);

            // Assert.
            Assert.Equal(ExpectedNumberOfOrders, count);
        }

        private static IEnumerable<Order> GetOrdersByCustomerId(string customerId, out int count)
        {
            var objectDb = ObjectDbFactory.CreateInstance(QueryingOrdersByCustomerIdSettingKey);
            var orders = new List<Order>();

            objectDb.SetParameterValue(InputParameterName, customerId);

            using (var dataSet = objectDb.ExecuteDataSet())
            {
                var dataTable = dataSet.Tables[0];

                orders.AddRange(from DataRow dataRow in dataTable.Rows select ReadOrder(dataRow));
            }

            count = Convert.ToInt32(objectDb.GetParameterValue(OutputParameterName), CultureInfo.InvariantCulture);

            return orders;
        }

        [Fact]
        public void ReadMultipleDataSetsWithParameterSetBeingAnAnonymousObject()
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
        public void ReadMultipleDataSetsWithParameterSetBeingAHashtable()
        {
            // Arrange.
            const string inputParameterName = "orderId";

            var parameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
            {
                [inputParameterName] = TestedOrderId
            };

            // Act.
            var actualResult = GetOrderDetails(parameterSet);

            // Assert.
            Assert.Equal(ExpectedData.ExpectedOrderDetails, actualResult);
        }

        [Fact]
        public void ReadMultipleDataSetsWithParameterSetBeingAStronglyTypedObject()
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
            var objectDb = ObjectDbFactory.CreateInstance(GettingOrderDetailsSettingKey);

            using var dataSet = objectDb.ExecuteDataSet(parameterSet);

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

        private static Order ReadOrder(DataRow dataRow)
            => new Order
            {
                Id = ReadInt(dataRow, "OrderId"),
                OrderDate = ReadDateTime(dataRow, "OrderDate"),
                RequiredDate = ReadDateTime(dataRow, "RequiredDate"),
                ShippedDate = ReadDateTime(dataRow, "ShippedDate"),
                Freight = ReadDecimal(dataRow, "Freight"),
                ShipName = ReadString(dataRow, "ShipName"),
                ShipAddress = ReadString(dataRow, "ShipAddress"),
                ShipCity = ReadString(dataRow, "ShipCity"),
                ShipRegion = ReadString(dataRow, "ShipRegion"),
                ShipPostalCode = ReadString(dataRow, "ShipPostalCode"),
                ShipCountry = ReadString(dataRow, "ShipCountry"),
                Customer = ReadCustomer(dataRow),
                Employee = ReadEmployee(dataRow),
                Shipper = ReadShipper(dataRow)
            };

        private static Customer ReadCustomer(DataRow dataRow)
            => new Customer
            {
                Id = ReadString(dataRow, "CustomerID"),
                CompanyName = ReadString(dataRow, "CompanyName"),
                ContactName = ReadString(dataRow, "ContactName"),
                ContactTitle = ReadString(dataRow, "ContactTitle"),
                Address = ReadString(dataRow, "CustomerAddress"),
                City = ReadString(dataRow, "CustomerCity"),
                Region = ReadString(dataRow, "CustomerRegion"),
                PostalCode = ReadString(dataRow, "CustomerPostalCode"),
                Country = ReadString(dataRow, "CustomerCountry"),
                Phone = ReadString(dataRow, "CustomerPhone"),
                Fax = ReadString(dataRow, "CustomerFax")
            };

        private static Employee ReadEmployee(DataRow dataRow)
            => new Employee
            {
                Id = ReadInt(dataRow, "EmployeeId"),
                LastName = ReadString(dataRow, "LastName"),
                FirstName = ReadString(dataRow, "FirstName"),
                Title = ReadString(dataRow, "Title"),
                TitleOfCourtesy = ReadString(dataRow, "TitleOfCourtesy"),
                BirthDate = ReadDateTime(dataRow, "BirthDate"),
                HireDate = ReadDateTime(dataRow, "HireDate"),
                Address = ReadString(dataRow, "EmployeeAddress"),
                City = ReadString(dataRow, "EmployeeCity"),
                Region = ReadString(dataRow, "EmployeeRegion"),
                PostalCode = ReadString(dataRow, "EmployeePostalCode"),
                Country = ReadString(dataRow, "EmployeeCountry"),
                HomePhone = ReadString(dataRow, "EmployeePhone"),
                Extension = ReadString(dataRow, "Extension"),
                Notes = ReadString(dataRow, "Notes"),
                PhotoPath = ReadString(dataRow, "PhotoPath")
            };

        private static Shipper ReadShipper(DataRow dataRow)
            => new Shipper
            {
                Id = ReadInt(dataRow, "ShipperID"),
                CompanyName = ReadString(dataRow, "ShipperCompany"),
                Phone = ReadString(dataRow, "ShipperPhone")
            };

        private static OrderedProduct ReadOrderedProduct(DataRow dataRow)
            => new OrderedProduct
            {
                UnitPrice = ReadDecimal(dataRow, "UnitPrice"),
                Quantity = ReadByte(dataRow, "Quantity"),
                Discount = ReadDecimal(dataRow, "Discount"),
                Product = ReadProduct(dataRow)
            };

        private static Product ReadProduct(DataRow dataRow)
            => new Product
            {
                Id = ReadInt(dataRow, "ProductID"),
                ProductName = ReadString(dataRow, "ProductName"),
                QuantityPerUnit = ReadString(dataRow, "QuantityPerUnit"),
                UnitPrice = ReadDecimal(dataRow, "OriginalUnitPrice"),
                UnitsInStock = ReadByte(dataRow, "UnitsInStock"),
                UnitsOnOrder = ReadByte(dataRow, "UnitsOnOrder"),
                ReorderLevel = ReadByte(dataRow, "ReorderLevel"),
                Discontinued = ReadBoolean(dataRow, "Discontinued"),
                Supplier = ReadSupplier(dataRow),
                Category = ReadCategory(dataRow)
            };

        private static Supplier ReadSupplier(DataRow dataRow)
            => new Supplier
            {
                Id = ReadInt(dataRow, "SupplierID"),
                CompanyName = ReadString(dataRow, "CompanyName"),
                ContactName = ReadString(dataRow, "ContactName"),
                ContactTitle = ReadString(dataRow, "ContactTitle"),
                Address = ReadString(dataRow, "Address"),
                City = ReadString(dataRow, "City"),
                Region = ReadString(dataRow, "Region"),
                PostalCode = ReadString(dataRow, "PostalCode"),
                Country = ReadString(dataRow, "Country"),
                Phone = ReadString(dataRow, "Phone"),
                Fax = ReadString(dataRow, "Fax")
            };

        private static Category ReadCategory(DataRow dataRow)
            => new Category
            {
                Id = ReadInt(dataRow, "CategoryID"),
                CategoryName = ReadString(dataRow, "CategoryName"),
                Description = ReadString(dataRow, "Description")
            };

        private static string ReadString(DataRow dataRow, string columnName)
            => dataRow[columnName].ToString();

        private static int ReadInt(DataRow dataRow, string columnName)
            => Convert.ToInt32(dataRow[columnName], CultureInfo.InvariantCulture);

        private static byte ReadByte(DataRow dataRow, string columnName)
            => Convert.ToByte(dataRow[columnName], CultureInfo.InvariantCulture);

        private static decimal ReadDecimal(DataRow dataRow, string columnName)
            => Convert.ToDecimal(dataRow[columnName], CultureInfo.InvariantCulture);

        private static bool ReadBoolean(DataRow dataRow, string columnName)
            => Convert.ToBoolean(dataRow[columnName], CultureInfo.InvariantCulture);

        private static DateTime ReadDateTime(DataRow dataRow, string columnName)
            => Convert.ToDateTime(dataRow[columnName], CultureInfo.InvariantCulture);
    }
}