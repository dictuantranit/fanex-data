namespace Fanex.Data.DemoConsole
{
    using System;
    using Fanex.Data.MySql;
    using Microsoft.Extensions.Configuration;

    internal static class Program
    {
        private static void Main()
        {
            try
            {
                var builder = new ConfigurationBuilder().AddJsonFile("appsettings.json", optional: false);
                var configuration = builder.Build();
                DbSettingProviderManager
                    .StartNewSession()
                    .WithMySql(configuration)
                    .Run();
                
                Menu.RunMainMenu();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Menu.RunMainMenu();
            }

            Console.ReadLine();
        }
    }
}