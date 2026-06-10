namespace Fanex.Data
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;

    public class DbSettingProviderManager
    {
        private static readonly Dictionary<string, CreateObjectDbFunc> RegisteredProviders
            = new Dictionary<string, CreateObjectDbFunc>(StringComparer.OrdinalIgnoreCase);

        private static readonly ConcurrentDictionary<string, CreateObjectDbFunc> ObjectDbFactoryCache
            = new ConcurrentDictionary<string, CreateObjectDbFunc>(StringComparer.OrdinalIgnoreCase);

        private static DbSettingProviderManager currentSession;
        private static CreateObjectDbFunc defaultObjectDbFactory;

        private DbSettingProviderBase _settingProvider;
        private ConnectionStringProviderBase _connectionStringProvider;
        private bool _inTestingMode;

        public static DbSettingProviderManager StartNewSession()
        {
            currentSession = new DbSettingProviderManager();

            return currentSession;
        }

        public static DbSettingProviderManager StartTestingSession()
            => StartTestingSession(true);

        internal static DbSettingProviderManager StartTestingSession(bool initializingObjectDbFactory)
        {
            currentSession = new DbSettingProviderManager
            {
                _inTestingMode = true
            };

            if (initializingObjectDbFactory)
            {
                ObjectDbFactory.InitializeInTestingMode();
            }

            return currentSession;
        }

        public static void ClearSession()
        {
            ObjectDbFactory.Reset();
            currentSession = null;
        }

        public static DbSettingProviderBase GetCurrentDbSettingProvider()
        {
            if (currentSession?._settingProvider == null)
            {
                throw new InvalidOperationException(
                    $"No {nameof(DbSettingProviderBase)} was configured. Maybe the {nameof(Run)} has not been called.");
            }

            return currentSession._settingProvider;
        }

        public static ConnectionStringProviderBase GetCurrentConnectionStringProvider()
        {
            if (currentSession?._connectionStringProvider == null)
            {
                throw new InvalidOperationException(
                    $"No {nameof(ConnectionStringProviderBase)} was configured. Maybe the {nameof(Run)} has not been called.");
            }

            return currentSession._connectionStringProvider;
        }

        private static void SetDefaultObjectDbFactory(CreateObjectDbFunc objectDbFactory)
        {
            defaultObjectDbFactory ??= objectDbFactory;
        }

        private static IObjectDb SwitchObjectDbFactory(string settingKey, int? commandTimeout)
        {
            static CreateObjectDbFunc GetCreateObjectDbFunc(string key)
            {
                var dbSettingProvider = GetCurrentDbSettingProvider();
                var connectionStringProvider = dbSettingProvider.ConnectionStringProvider;
                var dbSetting = dbSettingProvider.GetSetting(key);
                var connectionAlias = dbSetting.DbName;
                var providerName = connectionStringProvider.GetProviderName(connectionAlias);

                if (string.IsNullOrEmpty(providerName) || !RegisteredProviders.ContainsKey(providerName))
                {
                    return defaultObjectDbFactory;
                }

                return RegisteredProviders[providerName];
            }

            var objectDbFactory = ObjectDbFactoryCache.GetOrAdd(settingKey, GetCreateObjectDbFunc(settingKey));

            return objectDbFactory(settingKey, commandTimeout);
        }

        public DbSettingProviderManager Register(string providerName, CreateObjectDbFunc objectDbFactory)
        {
            if (string.IsNullOrEmpty(providerName))
            {
                throw new ArgumentException($"{nameof(providerName)} is required when configuring datasource provider.", nameof(providerName));
            }

            if (objectDbFactory == null)
            {
                throw new ArgumentNullException(nameof(objectDbFactory));
            }
            if (_connectionStringProvider == null)
            {
                UseDefaultConnectionStringProvider();
            }

            SetDefaultObjectDbFactory(objectDbFactory);
            RegisteredProviders[providerName] = objectDbFactory;

            return this;
        }

        public DbSettingProviderManager Register(
            string providerName,
            CreateObjectDbFunc objectDbFactory,
            string resourcePath,
            bool ignoreRedundantParameters)
        {
            Register(providerName, objectDbFactory);

            if (_settingProvider == null)
            {
                UseDefaultDbSettingProvider(resourcePath, ignoreRedundantParameters);
            }

            if (_connectionStringProvider == null)
            {
                UseDefaultConnectionStringProvider();
            }
            return this;
        }

        public DbSettingProviderManager UseDefaultDbSettingProvider(string resourcePath, bool ignoreRedundantParameters = false)
        {
            if (string.IsNullOrWhiteSpace(resourcePath))
            {
                throw new ArgumentException("Resource path is null or empty.", nameof(resourcePath));
            }

            _settingProvider = new XmlDbSettingProvider(resourcePath)
            {
                IgnoreRedundantParameters = ignoreRedundantParameters
            };

            return this;
        }

        public DbSettingProviderManager UseDefaultConnectionStringProvider()
        {
            _connectionStringProvider = new XmlBaseConnectionStringProvider();

            return this;
        }

        public DbSettingProviderManager Use(Dictionary<string, ConnectionConfiguration> connectionConfiguration)
        {
            if (connectionConfiguration == null)
            {
                throw new ArgumentNullException(nameof(connectionConfiguration));
            }

            _connectionStringProvider = new ConnectionStringProviderBase();
            _connectionStringProvider.Initialize(connectionConfiguration);

            return this;
        }

        public DbSettingProviderManager Use(ConnectionStringProviderBase provider)
        {
            _connectionStringProvider = provider ?? throw new ArgumentNullException(nameof(provider));

            return this;
        }

        public DbSettingProviderManager Use(DbSettingProviderBase provider)
        {
            _settingProvider = provider ?? throw new ArgumentNullException(nameof(provider));

            return this;
        }

        public DbSettingProviderManager Use(CreateObjectDbFunc concern)
        {
            if (concern == null)
            {
                throw new ArgumentNullException(nameof(concern));
            }

            ObjectDbFactory.InitializeFactory(concern);

            return this;
        }

        public void Run()
        {
            if (!_inTestingMode)
            {
                if (_settingProvider == null)
                {
                    throw new InvalidOperationException($"No {nameof(DbSettingProviderBase)} was configured.");
                }

                if (_connectionStringProvider == null)
                {
                    throw new InvalidOperationException($"No {nameof(ConnectionStringProviderBase)} was configured.");
                }

                if (defaultObjectDbFactory == null)
                {
                    throw new InvalidOperationException("No database provider was configured.");
                }
            }

            ObjectDbFactory.InitializeFactory(RegisteredProviders.Count == 1
                ? defaultObjectDbFactory
                : SwitchObjectDbFactory);

            if (_settingProvider != null && _connectionStringProvider != null)
            {
                _settingProvider.ConnectionStringProvider = _connectionStringProvider;
                _settingProvider.Start();
            }
        }
    }
}