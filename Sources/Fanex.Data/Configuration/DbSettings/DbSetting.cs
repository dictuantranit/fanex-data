namespace Fanex.Data
{
    using System.Collections.Generic;
    using System.Linq;

    public class DbSetting : IDbSetting
    {
        public DbSetting(
            string key,
            string dbName,
            string connectionString,
            string spName,
            int? commandTimeout,
            IDictionary<string, string> columnMaps,
            IDictionary<string, object> firmParameters)
        {
            Key = key;
            DbName = dbName;
            ConnectionString = connectionString;
            SpName = spName;
            CommandTimeout = commandTimeout;
            ColumnMaps = columnMaps;
            FirmParameters = firmParameters;
        }

        public string Key { get; }

        public string DbName { get; }

        public string Provider { get; set; }

        public string ConnectionString { get; }

        public string SpName { get; }

        public int? CommandTimeout { get; }

        public IDictionary<string, string> ColumnMaps { get; }

        public IDictionary<string, object> FirmParameters { get; }

        public bool IsValid()
            => IsValidSpNameConfiguration() && IsValidDbNameConfiguration() && IsValidColumnMaps();

        protected bool IsValidSpNameConfiguration()
            => !string.IsNullOrWhiteSpace(Key) && !string.IsNullOrWhiteSpace(SpName);

        protected bool IsValidDbNameConfiguration()
            => !string.IsNullOrWhiteSpace(DbName) && !string.IsNullOrWhiteSpace(ConnectionString);

        protected bool IsValidColumnMaps()
        {
            static bool IsMappedWithType(string mappedKey)
            {
                var typeNameSeparatorIndex = mappedKey.IndexOf(';');

                if (typeNameSeparatorIndex >= 0)
                {
                    var mappedTypeName = mappedKey.Substring(typeNameSeparatorIndex + 1);

                    return !string.IsNullOrEmpty(mappedTypeName);
                }

                return false;
            }

            var numberOfMappingsWithType = ColumnMaps.Keys.Count(IsMappedWithType);

            return numberOfMappingsWithType == 0 || numberOfMappingsWithType == ColumnMaps.Count;
        }
    }
}