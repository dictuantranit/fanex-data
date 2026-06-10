namespace Fanex.Data.MySql
{
    using System;
#if NET5_0_OR_GREATER
    using System.Linq;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
#endif

    public static class MySqlDbSettingProviderManagerExtensions
    {
        public const string MySqlProviderName = "MySql.Data.MySqlClient";

        public static DbSettingProviderManager WithMySql(this DbSettingProviderManager currentSession)
            => currentSession.Register(MySqlProviderName, (settingKey, commandTimeout) => new MySqlObjectDb(settingKey, commandTimeout));

#if NETFRAMEWORK
        public static DbSettingProviderManager WithMySql(this DbSettingProviderManager currentSession, string resourcePath, bool ignoreRedundantParameters = false)
            => currentSession.Register(
                MySqlProviderName,
                (settingKey, commandTimeout) => new MySqlObjectDb(settingKey, commandTimeout),
                resourcePath,
                ignoreRedundantParameters);
#elif NET5_0_OR_GREATER

        public static DbSettingProviderManager WithMySql(
            this DbSettingProviderManager currentSession,
            IConfiguration configuration,
            bool ignoreRedundantParameters = false)
        {
            CreateObjectDbFunc ObjectDbFactoryFunc() => (settingKey, commandTimeout) => new MySqlObjectDb(settingKey, commandTimeout);

            try
            {
                var connections = configuration.GetSection("ConnectionStrings")
                    .GetChildren()
                    .AsEnumerable()
                    .ToDictionary(
                        x => x.GetValue<string>("Name"),
                        y => new ConnectionConfiguration(y.GetValue<string>("Name"), y.GetValue<string>("ConnectionString"), y.GetValue<string>("ProviderName"))
                    );

                var resourcePath = configuration.GetSection("StoredProcedurePath").Value;
                return currentSession
                        .Use(connections)
                        .Register(MySqlProviderName, ObjectDbFactoryFunc(), resourcePath, ignoreRedundantParameters);
            }
            catch (Exception exception)
            {
                const string message = "Invalid configuration in appsettings.json. "
                                       + "Please check ConnectionStrings and StoredProcedurePath";
                throw new ArgumentException(message, exception);
            }
        }

        public static IServiceCollection AddFanexMySql(this IServiceCollection services, IConfiguration configuration)
        {
            DbSettingProviderManager
                .StartNewSession()
                .WithMySql(configuration)
                .Run();

            return services;
        }
#endif
    }
}