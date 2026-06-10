namespace Fanex.Data
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.Serialization;

    [Serializable]
    public sealed class ObjectDbException : Exception
    {
        public ObjectDbException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        public ObjectDbException(
            Exception innerException,
            string settingKey,
            string spName,
            string dbName,
            string connectionString,
            int commandTimeout,
            IDictionary<string, string> columnMaps)
            : base(innerException?.Message, innerException)
        {
            SettingKey = settingKey;
            SpName = spName;
            DbName = dbName;
            ConnectionString = connectionString;
            CommandTimeout = commandTimeout;
            Parameters = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            ColumnMaps = columnMaps;
        }

        internal ObjectDbException(
            Exception innerException,
            string settingKey,
            DbCommandDefinition commandDefinition)
            : base(innerException?.Message, innerException)
        {
            SettingKey = settingKey;
            SpName = commandDefinition.StoredProcedureName;
            DbName = commandDefinition.ReferenceRunner.ConnectionAlias;
            ConnectionString = commandDefinition.ReferenceRunner.ConnectionString;
            CommandTimeout = commandDefinition.CommandTimeout;
            Parameters = commandDefinition
                .GetAddedParameters()
                .ToDictionary(parameter => parameter.ParameterName, parameter => parameter.Value, StringComparer.OrdinalIgnoreCase);
            ColumnMaps = commandDefinition.ColumnMaps;
        }

        private ObjectDbException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            SettingKey = info.GetString(nameof(SettingKey));
            SpName = info.GetString(nameof(SpName));
            DbName = info.GetString(nameof(DbName));
            ConnectionString = info.GetString(nameof(ConnectionString));
            CommandTimeout = info.GetInt32(nameof(CommandTimeout));
            Parameters = info.GetValue(nameof(Parameters), typeof(IDictionary<string, object>)) as IDictionary<string, object>;
            ColumnMaps = info.GetValue(nameof(ColumnMaps), typeof(IDictionary<string, string>)) as IDictionary<string, string>;
        }

        public string SettingKey { get; }

        public string SpName { get; }

        public string DbName { get; }

        public string ConnectionString { get; }

        public int CommandTimeout { get; }

        public IDictionary<string, object> Parameters { get; }

        public IDictionary<string, string> ColumnMaps { get; }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);

            info.AddValue(nameof(SettingKey), SettingKey);
            info.AddValue(nameof(SpName), SpName);
            info.AddValue(nameof(DbName), DbName);
            info.AddValue(nameof(ConnectionString), ConnectionString);
            info.AddValue(nameof(CommandTimeout), CommandTimeout);
            info.AddValue(nameof(Parameters), Parameters, typeof(IDictionary<string, object>));
            info.AddValue(nameof(ColumnMaps), ColumnMaps, typeof(IDictionary<string, string>));
        }
    }
}