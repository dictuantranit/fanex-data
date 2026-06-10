namespace Fanex.Data.DemoConsole
{
    using System;
    using System.Globalization;
    using Fanex.Data.Demo;
    using Fanex.Data.Demo.Enum;
    using Newtonsoft.Json;

    public static class Menu
    {
        public static void RunMainMenu()
        {
            Console.WriteLine("                     Fanex.Data Demonstration");
            Console.WriteLine("====================================================================");
            Console.WriteLine("Input a number associates with one of two below options:");
            Console.WriteLine("[1] ObjectDb Demonstration");
            Console.WriteLine("[2] DynamicRepository Demonstration");
            Console.Write("Your selection is: ");

            var selectedOption = Convert.ToInt32(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Clear();

            if (selectedOption == 1)
            {
                RunObjectDbDemonstration();
            }
            else
            {
                RunDynamicRepositoryDemonstration();
            }
        }

        private static void RunObjectDbDemonstration()
        {
            while (true)
            {
                Console.WriteLine("                     ObjectDb Demonstration");
                Console.WriteLine("--------------------------------------------------------------------");
                Console.WriteLine("Input a number associates with one of below options:");
                Console.WriteLine("[1] Get order (IObjectDb.QueryEntity)");
                Console.WriteLine("[2] Filter orders (IObjectDb.Query)");
                Console.WriteLine("[3] Get order details (IObjectDb.QueryMultiple)");
                Console.WriteLine("[4] Get number of order by product (IObjectDb.ExecuteScalar)");
                Console.WriteLine("[5] Overwrite employee territory (IObjectDb.ExecuteNonQuery)");
                Console.Write("Your selection is: ");

                var selectedOption = Convert.ToInt32(Console.ReadLine(), CultureInfo.InvariantCulture);
                var service = new ObjectDbDemoService();
                var parameterSetType = ReadParameterSetType();

                switch (selectedOption)
                {
                    case 1:
                        Console.WriteLine(JsonConvert.SerializeObject(service.GetOrder(parameterSetType), Formatting.Indented));
                        break;

                    case 2:
                        Console.WriteLine(JsonConvert.SerializeObject(service.FilterOrders(parameterSetType, out var count), Formatting.Indented));
                        Console.WriteLine($"Output parameter: {count}");
                        break;

                    case 3:
                        Console.WriteLine(JsonConvert.SerializeObject(service.GetOrderDetails(parameterSetType)));
                        break;

                    case 4:
                        Console.WriteLine(JsonConvert.SerializeObject(service.GetNumberOfOrdersByProduct(parameterSetType, out var productName), Formatting.Indented));
                        Console.WriteLine($"Output product name: {productName}");
                        break;

                    case 5:
                        service.OverwriteEmployeeTerritory(parameterSetType);
                        Console.Write("Overwrotr employee territory successfully.");
                        break;

                    default:
                        throw new InvalidOperationException("Unsupported option.");
                }

                Console.WriteLine();
                Console.Write("Do you want to continue? (y/n): ");

                var confirmation = Console.ReadLine().ToUpperInvariant();

                Console.Clear();

                if (confirmation == "Y")
                {
                    continue;
                }

                RunMainMenu();

                break;
            }
        }

        private static void RunDynamicRepositoryDemonstration()
        {
            while (true)
            {
                Console.WriteLine("                  DynamicRepository Demonstration");
                Console.WriteLine("--------------------------------------------------------------------");
                Console.WriteLine("Input a number associates with one of below options:");
                Console.WriteLine("[1] Get number of orders by product (DynamicRepository.QueryEntity)");
                Console.WriteLine("[2] Get top most expensive products (DynamicRepository.Fetch)");
                Console.WriteLine("[3] Get customer (DynamicRepository.Get)");
                Console.WriteLine("[4] Overwrite employee territory (DynamicRepository.ExecuteNonQuery)");
                Console.Write("Your selection is: ");

                var selectedOption = Convert.ToInt32(Console.ReadLine(), CultureInfo.InvariantCulture);
                var service = new DynamicRepositoryDemoService();

                switch (selectedOption)
                {
                    case 1:
                        Console.WriteLine(JsonConvert.SerializeObject(service.GetNumberOfOrdersByProduct(out var productName), Formatting.Indented));
                        Console.WriteLine($"Output product name: {productName}");
                        break;

                    case 2:
                        Console.WriteLine(JsonConvert.SerializeObject(service.GetTopMostExpensiveProducts(), Formatting.Indented));
                        break;

                    case 3:
                        Console.WriteLine(JsonConvert.SerializeObject(service.GetCustomer(), Formatting.Indented));
                        break;

                    case 4:
                        service.OverwriteEmployeeTerritory();
                        Console.Write("Overwrite employee territory successfully.");
                        break;

                    default:
                        throw new InvalidOperationException("Unsupported option.");
                }

                Console.WriteLine();
                Console.Write("Do you want to continue? (y/n): ");

                var confirmation = Console.ReadLine().ToUpperInvariant();

                Console.Clear();

                if (confirmation == "Y")
                {
                    continue;
                }

                RunMainMenu();

                break;
            }
        }

        private static ParameterSetType ReadParameterSetType()
        {
            Console.WriteLine();
            Console.WriteLine("Input a number associates with one of below options:");
            Console.WriteLine("[1] Anonymous object");
            Console.WriteLine("[2] HashTable");
            Console.WriteLine("[3] Strongly typed object");
            Console.Write("Your selection is: ");

            var selectedOption = Convert.ToInt32(Console.ReadLine(), CultureInfo.InvariantCulture);

            return selectedOption switch
            {
                1 => ParameterSetType.AnonymousObject,
                2 => ParameterSetType.Hashtable,
                3 => ParameterSetType.StronglyTypedObject,
                _ => throw new InvalidOperationException("Unsupported option.")
            };
        }
    }
}