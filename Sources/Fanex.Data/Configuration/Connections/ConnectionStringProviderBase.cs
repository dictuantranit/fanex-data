namespace Fanex.Data
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;

    public class ConnectionStringProviderBase
    {
        private readonly ConcurrentDictionary<string, string> _connectionCache;

        private Dictionary<string, ConnectionConfiguration> _connectionMaps;

        public ConnectionStringProviderBase()
            => _connectionCache = new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        protected Func<string, string> PasswordDecryptor { get; set; }
            = Cryptography.DecryptConnectionString;

        protected Dictionary<string, ConnectionConfiguration> ConnectionMaps
        {
            get => _connectionMaps;

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(value));
                }

                if (value.Count == 0)
                {
                    throw new ArgumentException($"The passed {nameof(ConnectionMaps)} contains no connection configuration.", nameof(value));
                }

                _connectionMaps = value;
            }
        }

        internal void Initialize(Dictionary<string, ConnectionConfiguration> connectionMaps)
            => ConnectionMaps = connectionMaps;

        public virtual string GetConnectionString(string connectionAlias, bool isEncrypted = true)
        {
            string PickConnectionStringFromConnectionMaps(string alias)
            {
                var connectionString = GetConnectionConfiguration(alias).ConnectionString;

                if (isEncrypted)
                {
                    connectionString = PasswordDecryptor(connectionString);
                }

                return connectionString;
            }

            if (string.IsNullOrWhiteSpace(connectionAlias))
            {
                throw new ArgumentException(
                    $"{nameof(connectionAlias)} must not be null or empty or only contain whitespaces.",
                    nameof(connectionAlias));
            }

            return _connectionCache.GetOrAdd(connectionAlias, PickConnectionStringFromConnectionMaps);
        }

        public virtual string GetProviderName(string connectionAlias)
            => GetConnectionConfiguration(connectionAlias).ProviderName;

        protected ConnectionConfiguration GetConnectionConfiguration(string connectionAlias)
        {
            if (ConnectionMaps == null || ConnectionMaps.Count == 0)
            {
                throw new InvalidOperationException(
                    "The ConnectionStringProvider has not been initialized correctly or it did not return any connection string.");
            }

            if (!ConnectionMaps.TryGetValue(connectionAlias, out var connectionConfiguration))
            {
                throw new KeyNotFoundException($"There is no connection alias named '{connectionAlias}' in the list of configured connection strings.");
            }

            return connectionConfiguration;
        }
    }
}