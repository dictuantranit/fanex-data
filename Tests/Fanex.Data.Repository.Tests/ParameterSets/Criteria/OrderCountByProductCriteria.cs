namespace Fanex.Data.Repository.Tests.ParameterSets.Criteria
{
    public class OrderCountByProductCriteria : CriteriaBase
    {
        [SpParam(SqlParamName = "ProductId")]
        public int Id { get; set; }

        [SpParam(SqlParamName = "")]
        public string ProductName { get; set; }

        [SpParam(Ignored = true)]
        public string Description { get; set; }

        public override string GetSettingKey()
            => "OrderCountByProduct";

        public override bool IsValid()
            => Id > 0;
    }
}