#if NETFRAMEWORK
namespace Fanex.Data.Tests.Configuration.DbSettings
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Xml.Schema;
    using Xunit;

    public class XmlDbSettingProviderTests
    {
        private readonly DbSettingProviderBase _provider;

        public XmlDbSettingProviderTests()
        {
            const string resourcePath = "App_Data/SPNames.xml";

            _provider = new XmlDbSettingProvider(resourcePath)
            {
                ConnectionStringProvider = new XmlBaseConnectionStringProvider()
            };
            _provider.Start();
        }

        [Fact]
        public void ReadDbSettingFromXmlFile()
        {
            // Arrange.
            const string settingKey = "EmptyMappingSettingKey";

            // Act.
            var setting = _provider.GetSetting(settingKey);

            // Assert.
            Assert.NotNull(setting);
        }

        [Fact]
        public void ReadColumnMaps()
        {
            // Arrange.
            const string settingKey = "SettingKeyWithColumnMapping";

            // Act.
            var setting = _provider.GetSetting(settingKey);

            // Assert.
            const string expectedKey = "ColumnName;ClassName";
            const string expectedMap = "PropertyName";

            var expectedColumnMaps = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [expectedKey] = expectedMap
            };

            Assert.Equal(expectedColumnMaps, setting.ColumnMaps);
        }

        [Fact]
        public void ReadFirmParameters()
        {
            // Arrange.
            const string settingKey = "SettingKeyWithFirmParameterMapping";

            // Act.
            var setting = _provider.GetSetting(settingKey);

            // Assert.
            const string expectedKey = "ParameterName";
            const string expectedMap = "Value";

            var expectedColumnMaps = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
            {
                [expectedKey] = expectedMap
            };

            Assert.Equal(expectedColumnMaps, setting.FirmParameters);
        }

        [Fact]
        public void ReadColumnMapsAndFirmParametersConfiguredFormally()
        {
            // Arrange.
            const string settingKey = "SettingKeyWithColumnAndFirmParameterMappingInFormalForm";

            // Act.
            var setting = _provider.GetSetting(settingKey);

            // Assert.
            Assert.NotEmpty(setting.ColumnMaps);
            Assert.NotEmpty(setting.FirmParameters);
        }

        [Fact]
        public void ReadColumnMapsAndFirmParametersConfiguredInformally()
        {
            // Arrange.
            const string settingKey = "SettingKeyWithColumnAndFirmParameterMappingInInormalForm";

            // Act.
            var setting = _provider.GetSetting(settingKey);

            // Assert.
            Assert.NotEmpty(setting.ColumnMaps);
            Assert.NotEmpty(setting.FirmParameters);
        }

        [Fact]
        public void ReadConfiguredCommandTimeout()
        {
            // Arrange.
            const string settingKey = "SettingKeyWithCommandTimeout";

            // Act.
            var setting = _provider.GetSetting(settingKey);

            // Assert.
            const int expectedCommandTimeout = 1;

            Assert.Equal(expectedCommandTimeout, setting.CommandTimeout);
        }

        [Fact]
        public void ReadInvalidConfigurationThrowsXmlSchemaValidationException()
        {
            // Arrange.
            const string invalidResourcePath = "App_Data/InvalidSPNames.xml";

            var provider = new XmlDbSettingProvider(invalidResourcePath)
            {
                ConnectionStringProvider = new XmlBaseConnectionStringProvider()
            };

            // Act.
            var expect = Record.Exception(provider.Start);

            // Assert.
            Assert.IsType<XmlSchemaValidationException>(expect);
        }

        [Fact]
        public void ReadSettingsFromDirectoryWithNoXmlFileThrowsFileNotFoundException()
        {
            // Arrange.
            const string invalidResourcePath = "App_Data/NoXmlFile";

            var provider = new XmlDbSettingProvider(invalidResourcePath)
            {
                ConnectionStringProvider = new XmlBaseConnectionStringProvider()
            };

            // Act.
            var expect = Record.Exception(provider.Start);

            // Assert.
            Assert.IsType<FileNotFoundException>(expect);
        }

        [Fact]
        public void DeleteSetting()
        {
            // Arrange.
            const string settingKey = "RedundantSettingKey";

            var redundantSettingKey = _provider.SettingDataSource[settingKey];

            // Act.
            _provider.DeleteSetting(redundantSettingKey);

            // Assert.
            Assert.DoesNotContain(settingKey, _provider.SettingDataSource);
        }

        [Fact]
        public void InsertSetting()
        {
            // Arrange.
            const string settingKey = "newSettingKey";

            var newSetting = Faker.FakeDbSetting(settingKey);

            // Act.
            _provider.InsertSetting(newSetting);

            // Assert.
            Assert.Contains(settingKey, _provider.SettingDataSource);
        }

        [Fact]
        public void UpdateSetting()
        {
            // Arrange.
            const string settingKey = "SettingKeyToBeUpdated";

            var newSetting = Faker.FakeDbSetting(settingKey);

            // Act.
            _provider.UpdateSetting(newSetting);

            // Assert.
            Assert.Same(newSetting, _provider.SettingDataSource[settingKey]);
        }
    }
}
#endif