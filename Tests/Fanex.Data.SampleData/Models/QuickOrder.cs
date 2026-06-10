namespace Fanex.Data.SampleData.Models
{
    public class QuickOrder : Order
    {
        public QuickOrder()
        {
        }

        public QuickOrder(Order order)
        {
            if (order != null)
            {
                Id = order.Id;
                OrderDate = order.OrderDate;
                RequiredDate = order.RequiredDate;
                ShippedDate = order.ShippedDate;
                Freight = order.Freight;
                ShipName = order.ShipName;
                ShipAddress = order.ShipAddress;
                ShipCity = order.ShipCity;
                ShipPostalCode = order.ShipPostalCode;
                ShipCountry = order.ShipCountry;
                Customer = order.Customer;
                Employee = order.Employee;
                Shipper = order.Shipper;
            }
        }

        public OrderedProduct OrderedProduct { get; set; }
    }
}