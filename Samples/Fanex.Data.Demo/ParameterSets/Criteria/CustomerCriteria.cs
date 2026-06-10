namespace Fanex.Data.Demo.ParameterSets.Criteria
{
    using Fanex.Data.Repository;

    public class CustomerCriteria : CriteriaBase
    {
        public string CustomerId { get; set; }

        public override string GetSettingKey()
            => "GetCustomer";

        public override bool IsValid()
            => !string.IsNullOrEmpty(CustomerId);
    }
}