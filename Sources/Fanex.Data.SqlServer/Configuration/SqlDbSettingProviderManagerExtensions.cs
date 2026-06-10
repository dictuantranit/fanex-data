namespace Fanex.Data.SqlServer
{
#if NET5_0_OR_GREATER
    using System;
    using System.Linq;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
#endif
    public static class SqlDbSettingProviderManagerExtensions
    {
#if NETFRAMEWORK || NETSTANDARD
        public const string SqlProviderName = "System.Data.SqlClient";
#elif NET5_0_OR_GREATER
        public const string SqlProviderName = "Microsoft.Data.SqlClient";
#endif

        public static DbSettingProviderManager WithSqlServer(this DbSettingProviderManager currentSession)
            => currentSession.Register(SqlProviderName, (settingKey, commandTimeout) => new SqlObjectDb(settingKey, commandTimeout));

#if NETFRAMEWORK
        public static DbSettingProviderManager WithSqlServer(this DbSettingProviderManager currentSession, string resourcePath, bool ignoreRedundantParameters = false)
            => currentSession
                .Register(SqlProviderName, (settingKey, commandTimeout) => new SqlObjectDb(settingKey, commandTimeout))
                .UseDefaultDbSettingProvider(resourcePath, ignoreRedundantParameters)
                .Use(new XmlBaseConnectionStringProvider());
#elif NET5_0_OR_GREATER

        public static DbSettingProviderManager WithSqlServer(
            this DbSettingProviderManager currentSession,
            IConfiguration configuration,
            bool ignoreRedundantParameters = false)
        {
            CreateObjectDbFunc ObjectDbFactoryFunc() => (settingKey, commandTimeout) => new SqlObjectDb(settingKey, commandTimeout);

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
                        .Register(SqlProviderName, ObjectDbFactoryFunc())
                        .UseDefaultDbSettingProvider(resourcePath, ignoreRedundantParameters);
            }
            catch (Exception exception)
            {
                const string message = "Invalid configuration in appsettings.json. "
                                       + "Please check ConnectionStrings and StoredProcedurePath";
                throw new ArgumentException(message, exception);
            }
        }

        public static IServiceCollection AddFanexSql(this IServiceCollection services, IConfiguration configuration)
        {
            DbSettingProviderManager
                .StartNewSession()
                .WithSqlServer(configuration)
                .Run();

            return services;
        }
#endif
    }
}