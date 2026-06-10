namespace Fanex.Data.Demo.DataAccesses
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using Fanex.Data.SampleData.Models;

    internal class DemoDataAccess : IDemoDataAccess
    {
        public Order GetOrder(object parameterSet)
        {
            using var objectDb = ObjectDbFactory.CreateInstance("GetOrder");

            return objectDb.QueryEntity<Order, Customer, Employee, Shipper, Order>(
                (order, customer, employee, shipper) =>
                {
                    order.Customer = customer;
                    order.Employee = employee;
                    order.Shipper = shipper;

                    return order;
                },
                "CustomerId,EmployeeId,ShipperId",
                parameterSet);
        }

        public IEnumerable<Order> FilterOrders(object parameterSet)
        {
            using var objectDb = ObjectDbFactory.CreateInstance("FilterOrder");

            return objectDb.Query<Order, Customer, Employee, Shipper, Order>(
                (order, customer, employee, shipper) =>
                {
                    order.Customer = customer;
                    order.Employee = employee;
                    order.Shipper = shipper;

                    return order;
                },
                "CustomerId,EmployeeId,ShipperId",
                parameterSet);
        }

        public OrderDetails GetOrderDetails(object parameterSet)
        {
            using var objectDb = ObjectDbFactory.CreateInstance("GetOrderDetails");
            using var multiReader = objectDb.QueryMultiple(parameterSet);
            var orderDetail = new OrderDetails
            {
                Order = multiReader.Read<Order, Customer, Employee, Shipper, Order>(
                    (order, customer, employee, shipper) =>
                    {
                        order.Customer = customer;
                        order.Employee = employee;
                        order.Shipper = shipper;

                        return order;
                    },
                    "CustomerId, EmployeeId, ShipperId").FirstOrDefault(),
                OrderedProducts = multiReader.Read<OrderedProduct, Product, Supplier, Category, OrderedProduct>(
                    (orderProduct, product, supplier, category) =>
                    {
                        product.Supplier = supplier;
                        product.Category = category;
                        orderProduct.Product = product;

                        return orderProduct;
                    },
                    "ProductID, SupplierID, CategoryID").ToList()
            };

            return orderDetail;
        }

        public int GetNumberOfOrdersByProducts(object parameterSet)
        {
            using var objectDb = ObjectDbFactory.CreateInstance("OrdersCount");

            return Convert.ToInt32(objectDb.ExecuteScalar(parameterSet), CultureInfo.InvariantCulture);
        }

        public void DeleteAndInsertEmployeeTerritory(object parameterSet)
        {
            var insertObjectDb = ObjectDbFactory.CreateInstance("InsertEmployeeTerritory");
            var deleteObjectDb = ObjectDbFactory.CreateInstance("DeleteEmployeeTerritory");
            var connection = insertObjectDb.CreateDbConnection();

            connection.Open();
            var transaction = connection.BeginTransaction();

            try
            {
                deleteObjectDb.ExecuteNonQuery(parameterSet, transaction);
                insertObjectDb.ExecuteNonQuery(parameterSet, transaction);
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
            }
            finally
            {
                transaction.Dispose();
                insertObjectDb.Dispose();
                deleteObjectDb.Dispose();
                connection.Dispose();
            }
        }
    }
}