namespace Fanex.Data
{
    using System;
    using System.Collections.Generic;
#if NETFRAMEWORK
    using System.Configuration;
#endif
    using System.Linq;
    public class XmlBaseConnectionStringProvider : ConnectionStringProviderBase
    {
        public XmlBaseConnectionStringProvider()
            => ConnectionMaps = ReadConnectionStrings();

        public XmlBaseConnectionStringProvider(Dictionary<string, ConnectionConfiguration> connectionMaps)
        {
            ConnectionMaps = connectionMaps;
        }

#if NETFRAMEWORK

        private static Dictionary<string, ConnectionConfiguration> ReadConnectionStrings()
        {
            if (ConfigurationManager.ConnectionStrings == null)
            {
                throw new ConfigurationErrorsException("Could not read the connection strings from your web.config or app.config.");
            }

            var connectionStringSettings = ConfigurationManager.ConnectionStrings.Cast<ConnectionStringSettings>();

            return connectionStringSettings
                .Where(connectionStringSetting => !string.IsNullOrEmpty(connectionStringSetting.ConnectionString))
                .ToDictionary(
                    connectionStringSetting => connectionStringSetting.Name,
                    connectionStringSetting => new ConnectionConfiguration(
                        connectionStringSetting.Name,
                        connectionStringSetting.ConnectionString,
                        connectionStringSetting.ProviderName),
                    StringComparer.OrdinalIgnoreCase);
        }
#else
        private static Dictionary<string, ConnectionConfiguration> ReadConnectionStrings()
        {
            return new Dictionary<string, ConnectionConfiguration>();
        }
#endif
    }
}