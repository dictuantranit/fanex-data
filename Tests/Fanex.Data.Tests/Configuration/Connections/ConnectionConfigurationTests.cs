namespace Fanex.Data.Tests.Configuration.Connections
{
    using System;
    using AutoFixture;
    using Xunit;

    public class ConnectionConfigurationTests
    {
        private static readonly string FakeProviderName = Faker.ThingsFaker.Create<string>();

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void NewConnectionConfiguration_ConnectionAliasIsNullOrEmpty_ThrowArgumentException(string connectionAlias)
        {
            // Act.
            var exception = Record.Exception(() => new ConnectionConfiguration(connectionAlias, Faker.FakeConnectionString));

            // Assert.
            Assert.IsType<ArgumentException>(exception);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void NewConnectionConfiguration_ConnectionStringIsNullOrEmpty_ThrowArgumentException(string connectionString)
        {
            // Act.
            var exception = Record.Exception(() => new ConnectionConfiguration(Faker.FakeConnectionAlias, connectionString));

            // Assert.
            Assert.IsType<ArgumentException>(exception);
        }

        [Fact]
        public void NewConnectionConfiguration_NotNullOrEmptyParameters_ConnectionAliasGotPassedValue()
        {
            // Act.
            var connectionConfiguration = new ConnectionConfiguration(Faker.FakeConnectionAlias, Faker.FakeConnectionString, FakeProviderName);

            // Assert.
            Assert.Equal(Faker.FakeConnectionAlias, connectionConfiguration.ConnectionAlias);
        }

        [Fact]
        public void NewConnectionConfiguration_NotNullOrEmptyParameters_ConnectionStringGotPassedValue()
        {
            // Act.
            var connectionConfiguration = new ConnectionConfiguration(Faker.FakeConnectionAlias, Faker.FakeConnectionString, FakeProviderName);

            // Assert.
            Assert.Equal(Faker.FakeConnectionString, connectionConfiguration.ConnectionString);
        }

        [Fact]
        public void NewConnectionConfiguration_NotNullOrEmptyParameters_ProviderNameGotPassedValue()
        {
            // Act.
            var connectionConfiguration = new ConnectionConfiguration(Faker.FakeConnectionAlias, Faker.FakeConnectionString, FakeProviderName);

            // Assert.
            Assert.Equal(FakeProviderName, connectionConfiguration.ProviderName);
        }
    }
}