namespace Fanex.Data.Tests.Extensions.AdoNet
{
    using System.Data.Common;
    using AutoFixture;
    using Xunit;

    public class DbConnectionStringBuilderExtensionsTests
    {
        private readonly DbConnectionStringBuilder _connectionStringBuilder;

        public DbConnectionStringBuilderExtensionsTests()
            => _connectionStringBuilder = new DbConnectionStringBuilder();

        [Theory]
        [InlineData("data source=10.19.10.47")]
        [InlineData("server=10.19.10.47")]
        [InlineData("host=10.19.10.47")]
        [InlineData("datasource=10.19.10.47")]
        [InlineData("address=10.19.10.47")]
        [InlineData("addr=10.19.10.47")]
        [InlineData("network address=10.19.10.47")]
        public void GetServer_KeywordIsInDefinedServerAliases_ReturnConfiguredServer(string connectionString)
        {
            // Arrange.
            _connectionStringBuilder.ConnectionString = connectionString;

            // Act.
            var actualServerName = _connectionStringBuilder.GetServer();

            // Assert.
            const string expectedServerName = "10.19.10.47";

            Assert.Equal(expectedServerName, actualServerName);
        }

        [Theory]
        [InlineData("data source=10.19.10.47", "data source=localhost")]
        [InlineData("server=10.19.10.47", "server=localhost")]
        [InlineData("host=10.19.10.47", "host=localhost")]
        [InlineData("datasource=10.19.10.47", "datasource=localhost")]
        [InlineData("address=10.19.10.47", "address=localhost")]
        [InlineData("addr=10.19.10.47", "addr=localhost")]
        [InlineData("network address=10.19.10.47", "network address=localhost")]
        public void SetServer_ConnectionStringAlreadyContainedServerName_Overwrite(string connectionString, string expectedNewConnectionString)
        {
            // Arrange.
            const string newServerName = "localhost";

            _connectionStringBuilder.ConnectionString = connectionString;

            // Act.
            _connectionStringBuilder.SetServer(newServerName);

            // Assert.
            Assert.Equal(expectedNewConnectionString, _connectionStringBuilder.ToString());
        }

        [Fact]
        public void SetServer_ConnectionStringDoesNotContainServerName_AddServerByDefaultKeyword()
        {
            // Arrange.
            var oldConnectionString = string.Empty;
            var newServerName = Faker.ThingsFaker.Create<string>();

            _connectionStringBuilder.ConnectionString = oldConnectionString;

            // Act.
            _connectionStringBuilder.SetServer(newServerName);

            // Assert.
            var expectedConnectionString = $"{DbConnectionStringBuilderExtensions.DefaultServerKeyword}={newServerName}";

            Assert.Equal(expectedConnectionString, _connectionStringBuilder.ToString());
        }

        [Theory]
        [InlineData("initial catalog=test")]
        [InlineData("database=test")]
        public void GetDatabase_KeywordIsInDefinedDatabaseAliases_ReturnConfiguredDatabase(string connectionString)
        {
            // Arrange.
            _connectionStringBuilder.ConnectionString = connectionString;

            // Act.
            var actualDatabaseName = _connectionStringBuilder.GetDatabase();

            // Assert.
            const string expectedDatabaseName = "test";

            Assert.Equal(expectedDatabaseName, actualDatabaseName);
        }

        [Theory]
        [InlineData("initial catalog=test", "initial catalog=xtest")]
        [InlineData("database=test", "database=xtest")]
        public void SetDatabase_ConnectionStringAlreadyContainedDatabaseName_Overwrite(string connectionString, string expectedNewConnectionString)
        {
            // Arrange.
            const string newDatabaseName = "xtest";

            _connectionStringBuilder.ConnectionString = connectionString;

            // Act.
            _connectionStringBuilder.SetDatabase(newDatabaseName);

            // Assert.
            Assert.Equal(expectedNewConnectionString, _connectionStringBuilder.ToString());
        }

        [Fact]
        public void SetDatabase_ConnectionStringDoesNotContainSetDatabaseName_AddDatabaseByDefaultKeyword()
        {
            // Arrange.
            var oldConnectionString = string.Empty;
            var newDatabaseName = Faker.ThingsFaker.Create<string>();

            _connectionStringBuilder.ConnectionString = oldConnectionString;

            // Act.
            _connectionStringBuilder.SetDatabase(newDatabaseName);

            // Assert.
            var expectedConnectionString = $"{DbConnectionStringBuilderExtensions.DefaultDatabaseKeyword}={newDatabaseName}";

            Assert.Equal(expectedConnectionString, _connectionStringBuilder.ToString());
        }

        [Theory]
        [InlineData("user id=sa")]
        [InlineData("uid=sa")]
        [InlineData("username=sa")]
        [InlineData("user name=sa")]
        [InlineData("user=sa")]
        [InlineData("userid=sa")]
        public void GetUserId_KeywordIsInDefinedUserIdAliases_ReturnConfiguredUserId(string connectionString)
        {
            // Arrange.
            _connectionStringBuilder.ConnectionString = connectionString;

            // Act.
            var actualUserId = _connectionStringBuilder.GetUserId();

            // Assert.
            const string expectedUserId = "sa";

            Assert.Equal(expectedUserId, actualUserId);
        }

        [Theory]
        [InlineData("user id=js", "user id=nhl")]
        [InlineData("uid=js", "uid=nhl")]
        [InlineData("username=js", "username=nhl")]
        [InlineData("user name=js", "user name=nhl")]
        [InlineData("user=js", "user=nhl")]
        [InlineData("userid=js", "userid=nhl")]
        public void SetUserId_ConnectionStringAlreadyContainedUserId_Overwrite(string connectionString, string expectedNewConnectionString)
        {
            // Arrange.
            const string newUserId = "nhl";

            _connectionStringBuilder.ConnectionString = connectionString;

            // Act.
            _connectionStringBuilder.SetUserId(newUserId);

            // Assert.
            Assert.Equal(expectedNewConnectionString, _connectionStringBuilder.ToString());
        }

        [Fact]
        public void SetUserId_ConnectionStringDoesNotContainUserId_AddUserIdByDefaultKeyword()
        {
            // Arrange.
            var oldConnectionString = string.Empty;
            var newUserId = Faker.ThingsFaker.Create<string>();

            _connectionStringBuilder.ConnectionString = oldConnectionString;

            // Act.
            _connectionStringBuilder.SetUserId(newUserId);

            // Assert.
            var expectedConnectionString = $"{DbConnectionStringBuilderExtensions.DefaultUserIdKeyword}={newUserId}";

            Assert.Equal(expectedConnectionString, _connectionStringBuilder.ToString());
        }

        [Theory]
        [InlineData("password=1234aa")]
        [InlineData("pwd=1234aa")]
        public void GetPassword_KeywordIsInDefinedPasswordAliases_ReturnConfiguredPassword(string connectionString)
        {
            // Arrange.
            _connectionStringBuilder.ConnectionString = connectionString;

            // Act.
            var actualPassword = _connectionStringBuilder.GetPassword();

            // Assert.
            const string expectedPassword = "1234aa";

            Assert.Equal(expectedPassword, actualPassword);
        }

        [Theory]
        [InlineData("password=jjss", "password=nhl")]
        [InlineData("pwd=jjss", "pwd=nhl")]
        public void SetPassword_ConnectionStringAlreadyContainedPassword_Overwrite(string connectionString, string expectedNewConnectionString)
        {
            // Arrange.
            const string newPassword = "nhl";

            _connectionStringBuilder.ConnectionString = connectionString;

            // Act.
            _connectionStringBuilder.SetPassword(newPassword);

            // Assert.
            Assert.Equal(expectedNewConnectionString, _connectionStringBuilder.ToString());
        }

        [Fact]
        public void SetPassword_ConnectionStringDoesNotContainPassword_AddPasswordByDefaultKeyword()
        {
            // Arrange.
            var oldConnectionString = string.Empty;
            var newPassword = Faker.ThingsFaker.Create<string>();

            _connectionStringBuilder.ConnectionString = oldConnectionString;

            // Act.
            _connectionStringBuilder.SetPassword(newPassword);

            // Assert.
            var expectedConnectionString = $"{DbConnectionStringBuilderExtensions.DefaultPasswordKeyword}={newPassword}";

            Assert.Equal(expectedConnectionString, _connectionStringBuilder.ToString());
        }
    }
}