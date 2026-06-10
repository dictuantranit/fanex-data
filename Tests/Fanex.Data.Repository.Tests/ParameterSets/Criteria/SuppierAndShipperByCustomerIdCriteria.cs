namespace Fanex.Data.Repository.Tests.ParameterSets.Criteria
{
    public class SuppierAndShipperByCustomerIdCriteria : CriteriaBase
    {
        public string CustomerId { get; set; }

        public int NumberOfOrders { get; set; }

        public override string GetSettingKey()
            => "SuppierAndShipperByCustomerID";

        public override bool IsValid()
            => !string.IsNullOrWhiteSpace(CustomerId);
    }
}