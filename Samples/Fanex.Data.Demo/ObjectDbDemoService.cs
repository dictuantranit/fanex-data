namespace Fanex.Data.Demo
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Globalization;
    using Fanex.Data.Demo.DataAccesses;
    using Fanex.Data.Demo.Enum;
    using Fanex.Data.Demo.ParameterSets;
    using Fanex.Data.SampleData.Models;

    public class ObjectDbDemoService : IObjectDbDemoService
    {
        private readonly IDemoDataAccess _repository;

        public ObjectDbDemoService()
            => _repository = new DemoDataAccess();

        public Order GetOrder(ParameterSetType type, int orderId = 10248)
            => type switch
            {
                ParameterSetType.AnonymousObject => _repository.GetOrder(new
                {
                    OrderId = orderId
                }),
                ParameterSetType.Hashtable => _repository.GetOrder(new Hashtable(StringComparer.OrdinalIgnoreCase)
                {
                    ["orderId"] = orderId
                }),
                ParameterSetType.StronglyTypedObject => _repository.GetOrder(new OrderQuery
                {
                    OrderId = orderId
                }),
                _ => throw new InvalidOperationException("Unsupported parameter set type.")
            };

        public IEnumerable<Order> FilterOrders(
            ParameterSetType type,
            out int count,
            string customerId = "VINET",
            int? pageSize = null,
            int? currentPage = null)
        {
            IEnumerable<Order> result;

            switch (type)
            {
                case ParameterSetType.AnonymousObject:
                    var anonymousParameterSet = new
                    {
                        CustomerId = customerId,
                        PageSize = pageSize,
                        CurrentPage = currentPage,
                        NumberOfRows = 0
                    };
                    result = _repository.FilterOrders(anonymousParameterSet);
                    count = anonymousParameterSet.NumberOfRows;

                    return result;

                case ParameterSetType.Hashtable:
                    var hashTableParameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
                    {
                        ["customerId"] = customerId,
                        ["pageSize"] = pageSize,
                        ["currentPage"] = currentPage
                    };
                    result = _repository.FilterOrders(hashTableParameterSet);
                    count = Convert.ToInt32(hashTableParameterSet["numberOfRows"], CultureInfo.InvariantCulture);

                    return result;

                case ParameterSetType.StronglyTypedObject:
                    var stronglyTypedParameterSet = new OrdersQuery
                    {
                        CustomerId = customerId,
                        PageSize = pageSize ?? 3,
                        CurrentPage = currentPage ?? 1,
                        Count = 0
                    };
                    result = _repository.FilterOrders(stronglyTypedParameterSet);
                    count = stronglyTypedParameterSet.Count ?? 0;

                    return result;

                default:
                    throw new InvalidOperationException("Unsupported parameter set type.");
            }
        }

        public OrderDetails GetOrderDetails(ParameterSetType type, int orderId = 10248)
            => type switch
            {
                ParameterSetType.AnonymousObject => _repository.GetOrderDetails(new
                {
                    OrderId = orderId
                }),
                ParameterSetType.Hashtable => _repository.GetOrderDetails(new Hashtable(StringComparer.OrdinalIgnoreCase)
                {
                    ["orderId"] = orderId
                }),
                ParameterSetType.StronglyTypedObject => _repository.GetOrderDetails(new OrderQuery
                {
                    OrderId = orderId
                }),
                _ => throw new InvalidOperationException("Unsupported parameter set type.")
            };

        public int GetNumberOfOrdersByProduct(ParameterSetType type, out string productName, int productId = 1)
        {
            int result;

            switch (type)
            {
                case ParameterSetType.AnonymousObject:
                    var anonymousParameterSet = new
                    {
                        ProductId = productId,
                        ProductName = string.Empty
                    };
                    result = _repository.GetNumberOfOrdersByProducts(anonymousParameterSet);
                    productName = anonymousParameterSet.ProductName;

                    return result;

                case ParameterSetType.Hashtable:
                    var hashTableParameterSet = new Hashtable(StringComparer.OrdinalIgnoreCase)
                    {
                        ["productId"] = productId
                    };
                    result = _repository.GetNumberOfOrdersByProducts(hashTableParameterSet);
                    productName = hashTableParameterSet["ProductName"]?.ToString();

                    return result;

                case ParameterSetType.StronglyTypedObject:
                    var stronglyTypedParameterSet = new OrdersCount
                    {
                        ProductId = productId
                    };
                    result = _repository.GetNumberOfOrdersByProducts(stronglyTypedParameterSet);
                    productName = stronglyTypedParameterSet.ProductName;

                    return result;

                default:
                    throw new InvalidOperationException("Unsupported parameter set type.");
            }
        }

        public void OverwriteEmployeeTerritory(ParameterSetType type, int employeeId = 1, string territoryId = "98104")
        {
            switch (type)
            {
                case ParameterSetType.AnonymousObject:
                    _repository.DeleteAndInsertEmployeeTerritory(new
                    {
                        EmployeeId = employeeId,
                        TerritoryId = territoryId
                    });
                    break;

                case ParameterSetType.Hashtable:
                    _repository.DeleteAndInsertEmployeeTerritory(new Hashtable(StringComparer.OrdinalIgnoreCase)
                    {
                        ["employeeId"] = employeeId,
                        ["territoryId"] = territoryId
                    });
                    break;

                case ParameterSetType.StronglyTypedObject:
                    _repository.DeleteAndInsertEmployeeTerritory(new EmployeeTerritoryUpdate
                    {
                        TerritoryId = territoryId,
                        EmployeeId = employeeId
                    });
                    break;

                default:
                    throw new InvalidOperationException("Unsupported parameter set type.");
            }
        }
    }
}