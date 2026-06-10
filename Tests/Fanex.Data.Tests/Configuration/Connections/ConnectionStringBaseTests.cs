namespace Fanex.Data.Tests.Configuration.Connections
{
    using System;
    using System.Collections.Generic;
    using AutoFixture;
    using Fanex.Data.Tests.Mocks;
    using NSubstitute;
    using Xunit;

    public class ConnectionStringBaseTests
    {
        private readonly Func<string, string> _passwordDecryptor;
        private readonly ConnectionStringProviderBase _connectionStringProvider;

        public ConnectionStringBaseTests()
        {
            _passwordDecryptor = Substitute.For<Func<string, string>>();
            _connectionStringProvider = new ConnectionStringProviderBaseMock(_passwordDecryptor);
        }

        [Fact]
        public void Initialize_PassedConnectionMapsIsNull_ThrowArgumentNullException()
        {
            // Arrange.
            Dictionary<string, ConnectionConfiguration> connectionMaps = null;

            // Act.
            var exception = Record.Exception(() => _connectionStringProvider.Initialize(connectionMaps));

            // Assert.
            Assert.IsType<ArgumentNullException>(exception);
        }

        [Fact]
        public void Initialize_PassedConnectionMapsIsEmpty_ThrowArgumentException()
        {
            // Arrange.
            var connectionMaps = new Dictionary<string, ConnectionConfiguration>();

            // Act.
            var exception = Record.Exception(() => _connectionStringProvider.Initialize(connectionMaps));

            // Assert.
            Assert.IsType<ArgumentException>(exception);
        }

        [Fact]
        public void GetConnectionString_ConnectionMapsIsNull_ThrowInvalidOperationException()
        {
            // Arrange.
            var connectionAlias = Faker.ThingsFaker.Create<string>();

            // Act.
            var exception = Record.Exception(() => _connectionStringProvider.GetConnectionString(connectionAlias));

            // Assert.
            Assert.IsType<InvalidOperationException>(exception);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void GetConnectionString_ConnectionAliasIsNullOrEmpty_ThrowArgumentException(string connectionAlias)
        {
            // Arrange.
            ArrangeConnectionMaps();

            // Act.
            var exception = Record.Exception(() => _connectionStringProvider.GetConnectionString(connectionAlias));

            // Assert.
            Assert.IsType<ArgumentException>(exception);
        }

        [Fact]
        public void GetConnectionString_ConnectionMapsDoesNotContainPassedConnectionAlias_ThrowKeyNotFoundException()
        {
            // Arrange.
            ArrangeConnectionMaps();

            // Act.
            var doesNotExistConnectionAlias = Faker.ThingsFaker.Create<string>();
            var exception = Record.Exception(() => _connectionStringProvider.GetConnectionString(doesNotExistConnectionAlias));

            // Assert.
            Assert.IsType<KeyNotFoundException>(exception);
        }

        [Fact]
        public void GetConnectionString_IsEncrypted_CallPasswordDecryptorToDecryptConnection()
        {
            // Arrange.
            var (existingConnectionAlias, existingConnectionString) = ArrangeConnectionMaps();

            // Act.
            _connectionStringProvider.GetConnectionString(existingConnectionAlias);

            // Assert.
            _passwordDecryptor.Received().Invoke(existingConnectionString);
        }

        private (string ConnectionAlias, string ConnectionString) ArrangeConnectionMaps()
        {
            var existingConnectionAlias = Faker.ThingsFaker.Create<string>();
            var existingConnectionString = Faker.ThingsFaker.Create<string>();

            var connectionMaps = new Dictionary<string, ConnectionConfiguration>(StringComparer.OrdinalIgnoreCase)
            {
                [existingConnectionAlias] = new ConnectionConfiguration(existingConnectionAlias, existingConnectionString)
            };

            _connectionStringProvider.Initialize(connectionMaps);

            return (existingConnectionAlias, existingConnectionString);
        }
    }
}