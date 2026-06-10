namespace Fanex.Data.Demo
{
    using System.Collections.Generic;
    using Fanex.Data.Demo.ParameterSets.Command;
    using Fanex.Data.Demo.ParameterSets.Criteria;
    using Fanex.Data.Repository;
    using Fanex.Data.SampleData.Models;

    public class DynamicRepositoryDemoService : IDynamicRepositoryDemoService
    {
        private readonly IDynamicRepository _repository;

        public DynamicRepositoryDemoService()
            => _repository = new DynamicRepository();

        public int GetNumberOfOrdersByProduct(out string productName, int productId = 1)
        {
            var criteria = new OrdersCountCriteria
            {
                ProductId = productId
            };
            var result = _repository.Get<int>(criteria);

            productName = criteria.ProductName;

            return result;
        }

        public IEnumerable<MostExpensiveProduct> GetTopMostExpensiveProducts()
            => _repository.Fetch<MostExpensiveProduct>(new TenMostExpensiveProductCriteria());

        public Customer GetCustomer(string customerId = "ALFKI")
            => _repository.Get<Customer>(new CustomerCriteria { CustomerId = customerId });

        public void OverwriteEmployeeTerritory(int employeeId = 1, string territoryId = "98104")
        {
            _repository.Execute(new DeleteEmployeeTerritoryCommand
            {
                TerritoryId = territoryId,
                EmployeeId = employeeId
            });
            _repository.Execute(new InsertEmployeeTerritoryCommand
            {
                TerritoryId = territoryId,
                EmployeeId = employeeId
            });
        }
    }
}