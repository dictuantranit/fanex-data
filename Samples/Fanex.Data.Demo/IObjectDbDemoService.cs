namespace Fanex.Data.Demo
{
    using System.Collections.Generic;
    using Fanex.Data.Demo.Enum;
    using Fanex.Data.SampleData.Models;

    public interface IObjectDbDemoService
    {
        Order GetOrder(ParameterSetType type, int orderId = 10248);

        IEnumerable<Order> FilterOrders(
            ParameterSetType type,
            out int count,
            string customerId = "VINET",
            int? pageSize = null,
            int? currentPage = null);

        OrderDetails GetOrderDetails(ParameterSetType type, int orderId = 10248);

        int GetNumberOfOrdersByProduct(ParameterSetType type, out string productName, int productId = 1);

        void OverwriteEmployeeTerritory(ParameterSetType type, int employeeId = 1, string territoryId = "98104");
    }
}