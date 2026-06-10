namespace Fanex.Data
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.Schema;

    public class XmlDbSettingProvider : DbSettingProviderBase
    {
        private readonly ConcurrentDictionary<string, IDbSetting> _settingDataSource
            = new ConcurrentDictionary<string, IDbSetting>(StringComparer.OrdinalIgnoreCase);

        public XmlDbSettingProvider(string resourcePath)
            : base(resourcePath)
        {
        }

        public XmlDbSettingProvider(string resourcePath, Dictionary<string, ConnectionConfiguration> connectionMaps)
            : base(resourcePath)
        {
            ConnectionStringProvider = new XmlBaseConnectionStringProvider(connectionMaps);
        }

        public override IDictionary<string, IDbSetting> SettingDataSource => _settingDataSource;

        public override DbSettingProviderBase DeleteSetting(IDbSetting setting)
        {
            _settingDataSource.TryRemove(setting.Key, out _);

            return this;
        }

        public override DbSettingProviderBase InsertSetting(IDbSetting setting)
        {
            _settingDataSource.TryAdd(setting.Key, setting);

            return this;
        }

        public override DbSettingProviderBase UpdateSetting(IDbSetting setting)
        {
            if (_settingDataSource.TryGetValue(setting.Key, out var oldSetting))
            {
                _settingDataSource.TryUpdate(setting.Key, setting, oldSetting);
            }

            return this;
        }

        public override void Start()
            => LoadSettingDataSource(ResourcePath);

        protected static bool IsEncryptedConnection(XElement element)
        {
            var attr = GetXmlAttributeValue(element.Attribute("Plain"));

            return !string.Equals(attr, "1", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(attr, "true", StringComparison.OrdinalIgnoreCase);
        }

        protected static bool IsXmlFile(string path)
            => string.Equals(Path.GetExtension(path), ".xml", StringComparison.OrdinalIgnoreCase);

        protected static string[] GetResourceFilePaths(string resourcePath)
        {
            string[] resourceFiles = null;

            if (IsFolder(resourcePath))
            {
                resourceFiles = Directory.GetFiles(resourcePath).Where(IsXmlFile).ToArray();
            }
            else if (IsXmlFile(resourcePath))
            {
                resourceFiles = new[] { resourcePath };
            }

            if (resourceFiles == null || resourceFiles.Length == 0)
            {
                throw new FileNotFoundException($"No XML file was found at the given path: '{resourcePath}'.");
            }

            return resourceFiles;
        }

        protected static void ThrowInvalidXmlFormatException(XElement setting)
        {
            const string exceptionMessage = "The Stored Procedure configuration is incorrect.";

            IXmlLineInfo line = (setting as IXmlLineInfo).HasLineInfo() ? setting : null;
            var innerException = new XmlSchemaException(
                "Key, DbName, and SpName are all required. If any Mapping element defines Class attribute, then it is required for the rest.");

            if (line != null)
            {
                throw new XmlSchemaValidationException(exceptionMessage, innerException, line.LineNumber, line.LinePosition);
            }

            throw new XmlSchemaValidationException(exceptionMessage, innerException);
        }

        protected static string GetXmlAttributeValue(XAttribute attribute)
            => attribute?.Value.Trim();

        protected virtual void LoadSettingDataSource(string resourcePath, bool overwrite = false)
        {
            var resourceFiles = GetResourceFilePaths(resourcePath);

            foreach (var filePath in resourceFiles)
            {
                using var streamReader = new StreamReader(new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));

                var xmlContent = streamReader.ReadToEnd();
                var document = XDocument.Parse(xmlContent, LoadOptions.SetLineInfo);
                var settings = document.Descendants("Setting");

                foreach (var setting in settings)
                {
                    var dbSetting = ParseDbSetting(setting);

                    if (!dbSetting.IsValid())
                    {
                        ThrowInvalidXmlFormatException(setting);
                    }

                    if (!_settingDataSource.ContainsKey(dbSetting.Key) || overwrite)
                    {
                        _settingDataSource.AddOrUpdate(
                            dbSetting.Key,
                            dbSetting,
                            (_, _) => dbSetting);
                    }
                }
            }
        }

        protected virtual IDbSetting ParseDbSetting(XElement setting)
        {
            var isEncryptedConnection = IsEncryptedConnection(setting);
            var key = GetXmlAttributeValue(setting.Attribute("Key"));
            var dbName = GetXmlAttributeValue(setting.Attribute("DbName"));
            var connectionString = ConnectionStringProvider.GetConnectionString(dbName, isEncryptedConnection);
            var spName = GetXmlAttributeValue(setting.Attribute("SpName"));
            var timeout = GetXmlAttributeValue(setting.Attribute("Timeout") ?? setting.Attribute("TimeOut"));
            var columnMaps = ParseColumnMaps(setting.Descendants("Mapping"));
            var parameters = ParseFirmParameters(setting.Descendants("Parameter"));

            return int.TryParse(timeout, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out var timeoutInSeconds)
                ? new DbSetting(key, dbName, connectionString, spName, timeoutInSeconds, columnMaps, parameters)
                : new DbSetting(key, dbName, connectionString, spName, null, columnMaps, parameters);
        }

        protected virtual IDictionary<string, string> ParseColumnMaps(IEnumerable<XElement> columnMaps)
        {
            var customMapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var columnMap in columnMaps)
            {
                var dataField = GetXmlAttributeValue(columnMap.Attribute("DataField"));
                var objectProperty = GetXmlAttributeValue(columnMap.Attribute("ObjectProperty"));
                var typeName = GetXmlAttributeValue(columnMap.Attribute("Class"));
                var mappingKey = string.IsNullOrEmpty(typeName) ? dataField : $"{dataField};{typeName}";

                if (!string.IsNullOrEmpty(mappingKey) && !string.IsNullOrEmpty(objectProperty))
                {
                    customMapping[mappingKey] = objectProperty;
                }
            }

            return customMapping;
        }

        protected virtual IDictionary<string, object> ParseFirmParameters(IEnumerable<XElement> parameters)
        {
            var firmParameters = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

            foreach (var parameter in parameters)
            {
                var name = GetXmlAttributeValue(parameter.Attribute("Name"));
                var value = GetXmlAttributeValue(parameter.Attribute("Value"));

                if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(value))
                {
                    firmParameters[name] = value;
                }
            }

            return firmParameters;
        }
    }
}