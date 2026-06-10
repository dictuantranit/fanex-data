namespace Fanex.Data.IntegrationTests
{
    using System;
    using Fanex.Data;
    using Fanex.Data.MySql;
#if NET5_0_OR_GREATER
    using Microsoft.Extensions.Configuration;

#endif

    public sealed class IntegrationSetup : IDisposable
    {
        public IntegrationSetup()
        {
#if NETFRAMEWORK
            DbSettingProviderManager
                .StartNewSession()
                .WithMySql("~/App_Data")
                .Run();
#elif NET5_0_OR_GREATER
            var builder = new ConfigurationBuilder().AddJsonFile("appsettings.json", optional: false);
            var configuration = builder.Build();
            DbSettingProviderManager
              .StartNewSession()
              .WithMySql(configuration)
              .Run();
#endif
        }

        public void Dispose()
            => DbSettingProviderManager.ClearSession();
    }
}