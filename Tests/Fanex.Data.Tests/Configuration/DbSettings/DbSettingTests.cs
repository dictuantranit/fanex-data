namespace Fanex.Data.Tests.Configuration.DbSettings
{
    using System;
    using System.Collections.Generic;
    using AutoFixture;
    using Xunit;

    public class DbSettingTests
    {
        private static readonly Dictionary<string, string> AnyColumnMaps = new Dictionary<string, string>();
        private static readonly Dictionary<string, object> AnyFirmParameters = new Dictionary<string, object>();

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void IsValid_KeyIsNullOrWhitespace_ReturnFalse(string key)
        {
            // Arrange.
            var dbSetting = new DbSetting(
                key,
                Faker.FakeConnectionAlias,
                Faker.FakeConnectionString,
                Faker.FakeStoredProcedureName,
                Faker.FakeCommandTimeout,
                AnyColumnMaps,
                AnyFirmParameters);

            // Assert.
            var actualIsValidValue = dbSetting.IsValid();

            // Assert.
            Assert.False(actualIsValidValue);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void IsValid_DbNameIsNullOrWhitespace_ReturnFalse(string dbName)
        {
            // Arrange.
            var dbSetting = new DbSetting(
                Faker.FakeSettingKey,
                dbName,
                Faker.FakeConnectionString,
                Faker.FakeStoredProcedureName,
                Faker.FakeCommandTimeout,
                AnyColumnMaps,
                AnyFirmParameters);

            // Assert.
            var actualIsValidValue = dbSetting.IsValid();

            // Assert.
            Assert.False(actualIsValidValue);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void IsValid_ConnectionStringIsNullOrWhitespace_ReturnFalse(string connectionString)
        {
            // Arrange.
            var dbSetting = new DbSetting(
                Faker.FakeSettingKey,
                Faker.FakeConnectionAlias,
                connectionString,
                Faker.FakeStoredProcedureName,
                Faker.FakeCommandTimeout,
                AnyColumnMaps,
                AnyFirmParameters);

            // Assert.
            var actualIsValidValue = dbSetting.IsValid();

            // Assert.
            Assert.False(actualIsValidValue);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void IsValid_SpNameIsNullOrWhitespace_ReturnFalse(string spName)
        {
            // Arrange.
            var dbSetting = new DbSetting(
                Faker.FakeSettingKey,
                Faker.FakeConnectionAlias,
                Faker.FakeConnectionString,
                spName,
                Faker.FakeCommandTimeout,
                AnyColumnMaps,
                AnyFirmParameters);

            // Assert.
            var actualIsValidValue = dbSetting.IsValid();

            // Assert.
            Assert.False(actualIsValidValue);
        }

        [Fact]
        public void IsValid_ColumnMapsIsInconsistent_ReturnFalse()
        {
            // Arrange.
            var firstMapClassName = Faker.ThingsFaker.Create<string>();
            var firstMapPropertyName = Faker.ThingsFaker.Create<string>();
            var firstMapColumnName = Faker.ThingsFaker.Create<string>();
            var secondMapPropertyName = Faker.ThingsFaker.Create<string>();
            var secondMapColumnName = Faker.ThingsFaker.Create<string>();
            var inconsistentColumnMaps = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [$"{firstMapColumnName};{firstMapClassName}"] = firstMapPropertyName,
                [secondMapColumnName] = secondMapPropertyName
            };
            var dbSetting = new DbSetting(
                Faker.FakeSettingKey,
                Faker.FakeConnectionAlias,
                Faker.FakeConnectionString,
                Faker.FakeStoredProcedureName,
                Faker.FakeCommandTimeout,
                inconsistentColumnMaps,
                AnyFirmParameters);

            // Assert.
            var actualIsValidValue = dbSetting.IsValid();

            // Assert.
            Assert.False(actualIsValidValue);
        }
    }
}