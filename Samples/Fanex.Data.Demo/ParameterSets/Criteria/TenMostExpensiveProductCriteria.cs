namespace Fanex.Data.Demo.ParameterSets.Criteria
{
    using Fanex.Data.Repository;

    public class TenMostExpensiveProductCriteria : CriteriaBase
    {
        public override string GetSettingKey()
            => "TenMostExpensiveProducts";

        public override bool IsValid()
            => true;
    }
}