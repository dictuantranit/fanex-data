namespace Fanex.Data.Demo
{
    using System.Collections.Generic;
    using Fanex.Data.SampleData.Models;

    public interface IDynamicRepositoryDemoService
    {
        int GetNumberOfOrdersByProduct(out string productName, int productId = 1);

        IEnumerable<MostExpensiveProduct> GetTopMostExpensiveProducts();

        Customer GetCustomer(string customerId = "ALFKI");

        void OverwriteEmployeeTerritory(int employeeId = 1, string territoryId = "98104");
    }
}