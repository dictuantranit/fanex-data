namespace Fanex.Data.IntegrationTests.ParameterSets
{
    public class OrdersByCustomerIdQuery
    {
        public string CustomerId { get; set; }

        [SpParam(SqlParamName = "NumberOfRows")]
        public int? Count { get; set; }
    }
}