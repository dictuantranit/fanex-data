namespace Fanex.Data.Tests
{
    using AutoFixture;
    using Newtonsoft.Json;
    using Xunit;

    public class ObjectDbExceptionTests
    {
        [Fact]
        public void SerializeExceptionWithoutCustomProperties_Always_DoNotThrowException()
        {
            // Arrange.
            var exception = Faker.FakeObjectDbException();

            // Act.
            var unexpectedException = Record.Exception(() => SerializeException(exception));

            // Assert.
            Assert.Null(unexpectedException);
        }

        [Fact]
        public void SerializeExceptionWithoutCustomProperties_Always_BeSuccessful()
        {
            // Arrange.
            var exception = Faker.FakeObjectDbException();

            // Act.
            var actualResult = SerializeException(exception);

            // Assert.
            Assert.NotEmpty(actualResult);
        }

        [Fact]
        public void SerializeExceptionWithoutCustomProperties_Always_DeserializingReturnsOriginalException()
        {
            // Arrange.
            var exception = Faker.FakeObjectDbException();
            var stackTrace = exception.ToString();

            // Act.
            var serializedException = SerializeException(exception);

            // Assert.
            var deserializedException = DeserializeException(serializedException);

            Assert.Equal(stackTrace, deserializedException.ToString());
        }

        [Fact]
        public void SerializeExceptionWithCustomProperties_Always_DoNotThrowException()
        {
            // Arrange.
            var exception = Faker.FakeObjectDbExceptionWithCustomInfo();

            // Act.
            var unexpectedException = Record.Exception(() => SerializeException(exception));

            // Assert.
            Assert.Null(unexpectedException);
        }

        [Fact]
        public void SerializeExceptionWithCustomProperties_Always_BeSuccessful()
        {
            // Arrange.
            var exception = Faker.FakeObjectDbExceptionWithCustomInfo();

            // Act.
            var actualResult = SerializeException(exception);

            // Assert.
            Assert.NotEmpty(actualResult);
        }

        [Fact]
        public void SerializeExceptionWithCustomProperties_Always_DeserializingReturnsOriginalException()
        {
            // Arrange.
            var connectionAlias = Faker.ThingsFaker.Create<string>();
            var connectionString = Faker.ThingsFaker.Create<string>();
            var settingKey = Faker.ThingsFaker.Create<string>();
            var storedProcedureName = Faker.ThingsFaker.Create<string>();
            var commandTimeout = Faker.ThingsFaker.Create<int>();
            var commandDefinition = Faker.FakeDbCommandDefinition(
                connectionAlias,
                connectionString,
                storedProcedureName,
                commandTimeout);
            var exception = Faker.FakeObjectDbException(settingKey, commandDefinition);

            // Act.
            var serializedException = SerializeException(exception);

            // Assert.
            var deserializedException = DeserializeException(serializedException);

            Assert.Equal(connectionAlias, deserializedException.DbName);
            Assert.Equal(connectionString, deserializedException.ConnectionString);
            Assert.Equal(settingKey, deserializedException.SettingKey);
            Assert.Equal(storedProcedureName, deserializedException.SpName);
            Assert.Equal(commandTimeout, deserializedException.CommandTimeout);
            Assert.NotEmpty(deserializedException.Parameters);
            Assert.NotEmpty(deserializedException.ColumnMaps);
        }

        private static string SerializeException(ObjectDbException ex)
        {
            return JsonConvert.SerializeObject(ex);
        }

        private static ObjectDbException DeserializeException(string json)
        {
            return JsonConvert.DeserializeObject<ObjectDbException>(json);
        }
    }
}