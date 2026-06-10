namespace Fanex.Data.Demo.ParameterSets.Criteria
{
    using Fanex.Data.Repository;

    public class OrdersCountCriteria : CriteriaBase
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; }

        public override string GetSettingKey()
            => "OrdersCount";

        public override bool IsValid()
            => ProductId > 0;
    }
}