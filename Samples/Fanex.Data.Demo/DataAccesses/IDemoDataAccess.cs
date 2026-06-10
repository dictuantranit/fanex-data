namespace Fanex.Data.Demo.DataAccesses
{
    using System.Collections.Generic;
    using Fanex.Data.SampleData.Models;

    internal interface IDemoDataAccess
    {
        Order GetOrder(object parameterSet);

        IEnumerable<Order> FilterOrders(object parameterSet);

        OrderDetails GetOrderDetails(object parameterSet);

        int GetNumberOfOrdersByProducts(object parameterSet);

        void DeleteAndInsertEmployeeTerritory(object parameterSet);
    }
}