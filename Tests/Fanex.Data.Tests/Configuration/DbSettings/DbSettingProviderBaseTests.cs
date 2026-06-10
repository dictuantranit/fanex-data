namespace Fanex.Data.Tests.Configuration.DbSettings
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using AutoFixture;
    using Fanex.Data.Tests.Mocks;
    using NSubstitute;
    using Xunit;

    public class DbSettingProviderBaseTests
    {
        private DbSettingProviderBase _provider;
        private string _resourcePath;

        public DbSettingProviderBaseTests()
        {
            const string resourcePath = "App_Data";

            _provider = Substitute.ForPartsOf<DbSettingProviderBaseMock>(resourcePath);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void NewDbSettingProvider_ResourcePathIsNullOrWhitespace_ThrowArgumentException(string resourcePath)
        {
            // Act.
            var exception = Record.Exception(() => _provider = new DbSettingProviderBaseMock(resourcePath));

            // Assert.
            Assert.IsType<ArgumentException>(exception);
        }

        [Fact]
        public void GetFullResourcePath_ResourcePathIsNotRoot_ReturnRootedPath()
        {
            // Arrange.
            const string relatedResourcePath = "~/App_Data";

            Assert.False(Path.IsPathRooted(relatedResourcePath));

            // Act.
            _provider = new DbSettingProviderBaseMock(relatedResourcePath);

            // Assert.
            Assert.True(Path.IsPathRooted(_provider.ResourcePath));
        }

        [Fact]
        public void GetFullResourcePath_ResourcePathPointsDoesNotExistDirectory_ThrowFileNotFoundException()
        {
            // Arrange.
            _resourcePath = "~/UnexistingDirectory";

            // Act.
            var exception = Record.Exception(() => _provider = new DbSettingProviderBaseMock(_resourcePath));

            // Assert.
            Assert.IsType<FileNotFoundException>(exception);
        }

        [Fact]
        public void GetFullResourcePath_ResourcePathPointsDoesNotExistFile_ThrowFileNotFoundException()
        {
            // Arrange.
            _resourcePath = "~/App_Data/UnexistingFile.xml";

            // Act.
            var exception = Record.Exception(() => _provider = new DbSettingProviderBaseMock(_resourcePath));

            // Assert.
            Assert.IsType<FileNotFoundException>(exception);
        }

        [Fact]
        public void GetFullResourcePath_ResourcePathPointsExistingFile_DoNotThrowException()
        {
            // Arrange.
            _resourcePath = "~/App_Data/SPNames.xml";

            // Act.
            var exception = Record.Exception(() => _provider = new DbSettingProviderBaseMock(_resourcePath));

            // Assert.
            Assert.Null(exception);
        }

        [Fact]
        public void Restart_Always_CallStart()
        {
            // Act.
            _provider.Restart();

            // Assert.
            _provider.Received().Start();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void GetSetting_KeyIsNullOrWhitespace_ThrowArgumentException(string key)
        {
            // Act.
            var exception = Record.Exception(() => _provider.GetSetting(key));

            // Assert.
            Assert.IsType<ArgumentException>(exception);
        }

        [Fact]
        public void GetSetting_SettingDataSourceIsNull_ThrowInvalidOperationException()
        {
            // Arrange.
            var key = Faker.ThingsFaker.Create<string>();

            // Act.
            var exception = Record.Exception(() => _provider.GetSetting(key));

            // Assert.
            Assert.IsType<InvalidOperationException>(exception);
        }

        [Fact]
        public void GetSetting_SettingDataSourceDoesNotContainKey_ThrowKeyNotFoundException()
        {
            // Arrange.
            var doesNotExistKey = Faker.ThingsFaker.Create<string>();
            var settingDataSource = new Dictionary<string, IDbSetting>(StringComparer.OrdinalIgnoreCase);

            InitializeSettingDataSource(settingDataSource);

            // Act.
            var exception = Record.Exception(() => _provider.GetSetting(doesNotExistKey));

            // Assert.
            Assert.IsType<KeyNotFoundException>(exception);
        }

        [Fact]
        public void GetSetting_ExistingKeyPointsToNull_ThrowInvalidOperationException()
        {
            // Arrange.
            var existingKey = Faker.ThingsFaker.Create<string>();
            var settingDataSource = new Dictionary<string, IDbSetting>(StringComparer.OrdinalIgnoreCase)
            {
                [existingKey] = null
            };

            InitializeSettingDataSource(settingDataSource);

            // Act.
            var exception = Record.Exception(() => _provider.GetSetting(existingKey));

            // Assert.
            Assert.IsType<InvalidOperationException>(exception);
        }

        private void InitializeSettingDataSource(IDictionary<string, IDbSetting> settingDataSource)
            => (_provider as DbSettingProviderBaseMock).InternalSettingDataSource = settingDataSource;
    }
}