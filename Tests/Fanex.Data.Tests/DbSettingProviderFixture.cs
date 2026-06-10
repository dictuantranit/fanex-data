namespace Fanex.Data.Tests
{
    using System;

#if NET5_0_OR_GREATER
    using System.Linq;
    using Microsoft.Extensions.Configuration;

#endif

    public sealed class DbSettingProviderFixture : IDisposable
    {
        public DbSettingProviderFixture()
        {
#if NETFRAMEWORK
            DbSettingProviderManager
                .StartTestingSession(false)
                .UseDefaultDbSettingProvider("App_Data/SPNames.xml")
                .UseDefaultConnectionStringProvider()
                .Run();
#elif NET5_0_OR_GREATER
            var builder = new ConfigurationBuilder().AddJsonFile("appsettings.json", optional: false);
            var configuration = builder.Build();
            var connections = configuration.GetSection("ConnectionStrings")
                               .GetChildren()
                               .ToDictionary(
                                        x => x.GetSection("Name").Value,
                                        y => new ConnectionConfiguration(
                                            y.GetSection("Name").Value,
                                            y.GetSection("ConnectionString").Value,
                                            y.GetSection("ProviderName").Value));

            DbSettingProviderManager
              .StartTestingSession(false)
              .UseDefaultDbSettingProvider("App_Data/SPNames.xml")
              .Use(connections)
              .Run();
#endif
        }

        public void Dispose()
            => DbSettingProviderManager.ClearSession();
    }
}