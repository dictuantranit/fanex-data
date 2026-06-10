namespace Fanex.Data
{
    using System.Collections.Generic;

    public interface IDbSetting
    {
        string Key { get; }

        string DbName { get; }

        string Provider { get; set; }

        string ConnectionString { get; }

        string SpName { get; }

        int? CommandTimeout { get; }

        IDictionary<string, string> ColumnMaps { get; }

        IDictionary<string, object> FirmParameters { get; }

        bool IsValid();
    }
}