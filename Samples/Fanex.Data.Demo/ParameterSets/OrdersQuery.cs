namespace Fanex.Data.Demo.ParameterSets
{
    using System;

    public class OrdersQuery
    {
        public int? OrderId { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string CustomerId { get; set; }

        public int? EmployeeId { get; set; }

        public DateTime? ShippedDate { get; set; }

        public DateTime? RequiredDate { get; set; }

        public int? ShipperId { get; set; }

        public string ShipName { get; set; }

        public string ShipCity { get; set; }

        public int PageSize { get; set; }

        public int CurrentPage { get; set; }

        [SpParam(SqlParamName = "NumberOfRows")]
        public int? Count { get; set; }

        [SpParam(Ignored = true)]
        public int NumberOfPages { get; set; }
    }
}